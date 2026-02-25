using Arch.Tools;
using Cinemachine;
using Core.Entity.State;
using Core.Graph.Camera.Mono;
using LayerBase.Core.Event;
using LayerBase.DI;
using UnityEngine;

namespace Core.Graph.Camera
{
    /// <summary>
    /// 负责根据 ViewState 和摄像机组，驱动具体的 1P/3P 视觉表现。
    /// 订阅：LocalCommend_SwitchViewTarget、LocalViewStateUpdated。
    /// </summary>
    public class ViewManager
    {
        private readonly CameraGroupManager cameraGroupManager;
        public ViewManager(IService layerContainer, CameraGroupManager groupManager)
        {
            cameraGroupManager = groupManager;
            layerContainer.Subscribe<LocalCommend_SwitchViewTarget>(OnSwitch);
            layerContainer.Subscribe<LocalManager_ViewStateUpdatedEvent>(OnLocalViewStateUpdated);
        }

        private EventHandledState OnSwitch(in LocalCommend_SwitchViewTarget evt)
        {
            var mode = evt.IsLocalPlayer ? evt.Mode : CameraViewMode.ThirdPerson;
            cameraGroupManager.Switch(evt.Token, mode);
            return EventHandledState.Handled;
        }
        
        private EventHandledState OnLocalViewStateUpdated(in LocalManager_ViewStateUpdatedEvent evt)
        {
            // 若缺少 token，跳过
            if (!cameraGroupManager.TryGetGroup(evt.Token, out var group))
            {
                return EventHandledState.HandledAndContinue;
            }

            var viewState = evt.ViewState;
            
            //确保本地玩家的摄像机显示正确。
            if (evt.IsLocalPlayer)
            {
                if (group.CameraViewMode == CameraViewMode.FirstPerson)
                {
                    ApplyRig(viewState, group);
                }
                else if (group.ThirdPersonCam != null)
                {
                    ApplyOrbit(viewState, group);
                }
            }
            //非本地玩家只控制摄像机扭矩，不负责显示。
            else
            {
                 ApplyRig(viewState, group);
            }
            
  
            return EventHandledState.Handled;
        }

        private void ApplyRig(ViewState view, CameraGroup group)
        {
            var rig = group.gameObject.GetComponent<ViewRigDriver>();
            if (rig == null)
            {
                return;
            }

            if (rig.yawRoot != null)
            {
                var euler = rig.yawRoot.localEulerAngles;
                euler.y = view.yaw;
                rig.yawRoot.localRotation = Quaternion.Euler(euler);
            }

            if (rig.pitchRoot != null)
            {
                var euler = rig.pitchRoot.localEulerAngles;
                euler.x = view.pitch;
                rig.pitchRoot.localRotation = Quaternion.Euler(euler);
            }

            if (rig.pivot != null)
            {
                rig.pivot.position = view.viewPivotWorld;
            }
        }

        private void ApplyOrbit(ViewState view, CameraGroup group)
        {
            var tpCam = group.ThirdPersonCam;
            if (tpCam == null)
            {
                return;
            }

            // 仅当当前激活相机就是该 3P 虚机时处理
            if (!cameraGroupManager.TryGetActiveCamera(out var activeCam) || activeCam != tpCam)
            {
                return;
            }

            var orbit = group.gameObject.GetComponent<ThirdPersonOrbitDriver>();
            var lookAt = tpCam.LookAt;
            if (orbit != null && orbit.pivot != null)
            {
                tpCam.Follow = orbit.pivot;
            }

            var pivot = orbit != null ? orbit.pivot : null;

            // 必须有 orbit 且配置了 pivot，才更新相机位置
            if (pivot == null)
            {
                ArchLog.LogError("pivot not found");
                return;
            }

            if (lookAt == null)
            {
                ArchLog.LogError("LookAt not set for third person camera.");
                return;
            }

            float radius = orbit != null ? orbit.radius : 3.5f;
            float heightOffset = orbit != null ? orbit.heightOffset : 0f;

            var followComp = tpCam.GetCinemachineComponent<Cinemachine3rdPersonFollow>();
            if (followComp != null)
            {
                radius = followComp.CameraDistance;
                heightOffset = followComp.ShoulderOffset.y;
            }

            // 球心为 view.viewPivotWorld，沿 yaw/pitch 方向在球面上取点，距离不超过半径
            Vector3 center = view.viewPivotWorld;
            Vector3 offset = Quaternion.Euler(view.pitch, view.yaw, 0f) * Vector3.back;
            offset = offset.normalized * radius;
            offset.y += heightOffset;
            offset = Vector3.ClampMagnitude(offset, radius);
            Vector3 targetPivotPos = center + offset;

            float lerp = orbit != null ? orbit.positionLerpSpeed : 0f;
            if (lerp > 0f)
            {
                pivot.position = Vector3.Lerp(pivot.position, targetPivotPos, 1f - Mathf.Exp(-lerp * Time.deltaTime));
            }
            else
            {
                pivot.position = targetPivotPos;
            }

            pivot.rotation = Quaternion.LookRotation((lookAt.position - pivot.position).normalized, Vector3.up);
        }
    }
}
