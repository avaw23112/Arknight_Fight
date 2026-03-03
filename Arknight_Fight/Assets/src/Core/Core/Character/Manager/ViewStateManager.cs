using Arch.Core.Extensions;
using Arch.Tools;
using Core.Core.Manager;
using Core.Entity;
using Core.Entity.State;
using Core.InputSystem.CharacterControlEvent;
using LayerBase.Core.Event;
using LayerBase.DI;
using LayerBase.DI.Options;
using Layers;
using Core.Graph.Camera;
using LayerBase.LayerHub;
using UnityEngine;
using Core.Net.NetEventBus;
using Core.Net.Event.NetEvent.ClientMessage;
using LayerBase.Event.Delay;

namespace Core.Core.Entity.Control
{
    /// <summary>
    /// 读取本地输入事件，维护 ViewState（yaw/pitch/FOV/pivot），并将更新广播出去，由 ViewManager 负责实际摄像机驱动。
    /// </summary>
    public class ViewStateManager : IUpdate
    {
        private IService layerContainer;
        private CharacterManager characterManager;
        private Character localCharacter;
        private CameraGroupManager cameraGroupManager;

        private Vector2 pendingLookDelta;
        private int pendingYawDir;
        private int pendingPitchDir;
        private ViewState sharedViewState = new ViewState();
        private float netSyncInterval = 1f / 15f;
        private float netSyncTimer;

        private float mouseSensitivity = 0.12f;
        private float pitchUpLimit = 55f;
        private float pitchDownLimit = 65f;
        private const float ViewPivotHeight = 0.2f;
        
        private  IDelayPublisher<LocalPlayerLookEvent> onPlayerLookAction;

        public ViewStateManager(IService layerContainer)
        {       
            this.layerContainer = layerContainer;

            onPlayerLookAction = layerContainer.SubscribeDelay<LocalPlayerLookEvent>();
            
            layerContainer.Subscribe<LocalPlayerSetSensitivityEvent>(OnSetSensitivity);
            layerContainer.Subscribe<LocalCommend_ViewStateUpdatedEvent>(OnViewStateUpdated);
            layerContainer.Subscribe<LocalCommend_SetViewPitchLimitEvent>(OnSetPitchLimit);
            TryCacheLocalCharacter();
            netSyncTimer = 0f;
        }

        public void Update()
        {
            if (!EnsureLocalCharacter())
            {
                return;
            }
            ApplyLocalCharacterLook();
            TickNetSync();
        }

        private bool EnsureLocalCharacter()
        {
            if (localCharacter != null)
            {
                return true;
            }
            characterManager ??= layerContainer.GetService<CharacterManager>();
            cameraGroupManager ??= LayerHub.ResolveInstance<GraphLayer>()?.GetService<CameraGroupManager>();
            return TryCacheLocalCharacter();
        }

        private bool TryCacheLocalCharacter()
        {
            if (characterManager == null || !characterManager.IsMarkedLocalCharacter)
            {
                return false;
            }

            localCharacter = characterManager.LocalCharacter;
            ref var pos = ref localCharacter.Entity.Get<PositionComponent>();
            var t = localCharacter.gameObject.transform;

            var view = localCharacter.ViewState;
            view.yaw = t.eulerAngles.y;
            view.pitch = 0f;
            view.fov = GetCurrentFov();
            view.viewPivotWorld = pos.Value + Vector3.up * ViewPivotHeight;
            localCharacter.ViewState = view;

            return true;
        }

        private void OnLook(in LocalPlayerLookEvent evt)
        {
            pendingLookDelta += evt.LookDelta;
            if (!Mathf.Approximately(evt.LookDelta.x, 0f))
            {
                pendingYawDir = evt.LookDelta.x > 0f ? 1 : -1;
            }

            if (!Mathf.Approximately(evt.LookDelta.y, 0f))
            {
                pendingPitchDir = evt.LookDelta.y > 0f ? 1 : -1;
            }
        }
        
        /// <summary>
        /// 强制改变ViewState,不经ViewStateManager管理
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private EventHandledState OnViewStateUpdated(in LocalCommend_ViewStateUpdatedEvent value)
        {
            if (value.IsLocalPlayer)
            {
                sharedViewState = ClampPitch(value.ViewState);
                localCharacter.ViewState = sharedViewState;
                pendingLookDelta = Vector2.zero;
                pendingYawDir = 0;
                pendingPitchDir = 0;
                PublishLocalManagerViewStateEvent(sharedViewState,localCharacter.CameraGroupToken,true);
                return EventHandledState.Handled;
            }

            if (!value.CharacterToken.IsValid)
            {
                ArchLog.LogError("Invalid character token");
                return EventHandledState.Handled;
            }
            var otherCharacter = characterManager.GetOtherCharacter(value.CharacterToken);
            if (otherCharacter == null)
            {
                ArchLog.LogError("Character not found");
                return EventHandledState.Handled;
            }

            var clamped = ClampPitch(value.ViewState);
            otherCharacter.ViewState = clamped;
            PublishLocalManagerViewStateEvent(clamped, otherCharacter.CameraGroupToken);  
            return EventHandledState.Handled;
        }
        
        private void ApplyLocalCharacterLook()
        {
            if (!onPlayerLookAction.TryGet(out var value))
            {
                return;
            }
       
            OnLook(value);
            
            if (pendingLookDelta == Vector2.zero)
            {
                return;
            }

            ref var pos = ref localCharacter.Entity.Get<PositionComponent>();
            sharedViewState.yaw = NormalizeAngle(sharedViewState.yaw + pendingLookDelta.x * mouseSensitivity);
            sharedViewState.pitch = ClampPitchValue(sharedViewState.pitch - pendingLookDelta.y * mouseSensitivity);
            sharedViewState.yawDir = pendingYawDir;
            sharedViewState.pitchDir = pendingPitchDir;
            sharedViewState.viewPivotWorld = pos.Value + Vector3.up * ViewPivotHeight;
            sharedViewState.fov = GetCurrentFov();
            localCharacter.ViewState = sharedViewState;

            PublishLocalManagerViewStateEvent(sharedViewState,localCharacter.CameraGroupToken,true);
            
            pendingLookDelta = Vector2.zero;
            pendingYawDir = 0;
            pendingPitchDir = 0;
        }

        private void TickNetSync()
        {
            if (localCharacter == null || !localCharacter.IsLocalCharacter)
            {
                return;
            }

            netSyncTimer -= Time.deltaTime;
            if (netSyncTimer > 0f)
            {
                return;
            }

            netSyncTimer = netSyncInterval;
            NET_EVENTBUS.SendToServer(new CTS_CharacterViewStateSyncMessage
            {
                viewState = sharedViewState
            });
        }

        private EventHandledState OnSetSensitivity(in LocalPlayerSetSensitivityEvent evt)
        {
            mouseSensitivity = Mathf.Clamp(evt.Sensitivity, 0.01f, 5f);
            return EventHandledState.Handled;
        }
        
        /// <summary>动态调整仰俯角限制（度），有效输入范围 0~180。</summary>
        private EventHandledState OnSetPitchLimit(in LocalCommend_SetViewPitchLimitEvent evt)
        {
            pitchUpLimit = Mathf.Clamp(evt.PitchUpLimit, 0f, 180f);
            pitchDownLimit = Mathf.Clamp(evt.PitchDownLimit, 0f, 180f);

            // 立即对当前视角生效并广播，避免旧值残留。
            sharedViewState = ClampPitch(sharedViewState);
            if (localCharacter != null)
            {
                localCharacter.ViewState = sharedViewState;
                PublishLocalManagerViewStateEvent(sharedViewState, localCharacter.CameraGroupToken, true);
            }
            
            return EventHandledState.Handled;
        }

        private float GetCurrentFov()
        {
            if (cameraGroupManager != null && cameraGroupManager.TryGetActiveFov(out var fov))
            {
                return fov;
            }

            if (Camera.main != null)
            {
                return Camera.main.fieldOfView;
            }
            return 60f;
        }

        private ViewState ClampPitch(ViewState view)
        {
            view.pitch = ClampPitchValue(view.pitch);
            return view;
        }

        private float ClampPitchValue(float pitch)
        {
            return Mathf.Clamp(pitch, -pitchDownLimit, pitchUpLimit);
        }

        private static float NormalizeAngle(float angle)
        {
            while (angle > 180f) angle -= 360f;
            while (angle < -180f) angle += 360f;
            return angle;
        }

        private void PublishLocalManagerViewStateEvent(ViewState viewState, CameraGroupToken targetToken,bool isLocalPlayer = false)
        {
            if (!EnsureLocalCharacter())
            {
                return;
            }
            layerContainer.Bubble(new LocalManager_ViewStateUpdatedEvent
            {
                Token = targetToken,
                IsLocalPlayer = isLocalPlayer,
                ViewState = viewState
            });
        }
    }
}
