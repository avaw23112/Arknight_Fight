using System;
using System.Collections.Generic;
using Arch.Tools;
using Cinemachine;
using Core.Entity;
using Core.Graph.Camera.Mono;
using Core.InputSystem.CharacterControlEvent;
using LayerBase.Core.Event;
using LayerBase.DI;
using LayerBase.DI.Options;
using LayerBase.Layers;
using Layers;
using UnityEngine;

namespace Core.Graph.Camera
{
    public class CameraGroupManager : IDisposable, IUpdate
    {
        private const int ActivePriority = 20;
        private const int InactivePriority = 0;

        private readonly Dictionary<int, CameraGroup> groups = new();
        private CinemachineBrain brain;
        private CameraGroupToken activeToken = CameraGroupToken.Invalid;
        private int nextTokenId = 1;
        private float defaultBlendTime = 0.25f;
        private float targetFov = -1f;
        private float fovLerpSpeed = 0f; // degrees per second
        public CameraGroupToken ActiveToken => activeToken;

        public bool TryGetActiveGroup(out CameraGroup group)
        {
            if (activeToken.IsValid && groups.TryGetValue(activeToken.Id, out group))
            {
                return true;
            }
            group = null;
            return false;
        }

        public bool TryGetGroup(CameraGroupToken token, out CameraGroup group)
        {
            if (token.IsValid && groups.TryGetValue(token.Id, out group))
            {
                return true;
            }
            group = null;
            return false;
        }

        public  CameraGroupManager()
        {
        }

        public void Initialize(IService layerContainer)
        {
            brain = UnityEngine.Object.FindObjectOfType<CinemachineBrain>();
            if (brain == null)
            {
                ArchLog.LogError("[CameraGroupManager] CinemachineBrain not found in scene.");
            }
            else
            {
                defaultBlendTime = brain.m_DefaultBlend.m_Time;
            }

            layerContainer.Subscribe<CameraGroupSwitchRequest>(OnSwitchRequest);
            layerContainer.Subscribe<LocalPlayerSetFovEvent>(OnSetFovRequest);
        }

        public CameraGroupToken RegisterCharacter(Character character)
        {
            if (character == null)
            {
                throw new ArgumentNullException(nameof(character));
            }

            if (character.gameObject == null)
            {
                Debug.LogError("[CameraGroupManager] Character has no GameObject; cannot register cameras.");
                character.CameraGroupToken = CameraGroupToken.Invalid;
                return CameraGroupToken.Invalid;
            }

            var group = character.gameObject.GetComponent<CameraGroup>();
            if (group == null)
            {
                Debug.LogError($"[CameraGroupManager] CameraGroup not found on {character.gameObject.name}.");
                character.CameraGroupToken = CameraGroupToken.Invalid;
                return CameraGroupToken.Invalid;
            }

            var token = new CameraGroupToken(nextTokenId++);
            groups[token.Id] = group;
            character.CameraGroupToken = token;

            SetInactive(group);
            return token;
        }

        public void Switch(CameraGroupToken token, CameraViewMode mode, float blendTime = 0.25f)
        {
            if (!token.IsValid || !groups.TryGetValue(token.Id, out var group))
            {
                Debug.LogError("[CameraGroupManager] Invalid CameraGroupToken; cannot switch camera.");
                return;
            }
            
            //已经是当前摄像机组即无需切换
            if (!activeToken.IsValid && activeToken == token)
            {
                return;
            }
            
            if (activeToken.IsValid && activeToken != token && groups.TryGetValue(activeToken.Id, out var prevGroup))
            {
                SetInactive(prevGroup);
            }

            activeToken = token;
            ApplyMode(group, mode);
            ApplyBlend(blendTime);
        }

        public void Dispose()
        {
            groups.Clear();
        }

        public void Update()
        {
            if (targetFov < 0f)
            {
                return;
            }

            if (!TryGetActiveCamera(out var cam))
            {
                return;
            }

            var lens = cam.m_Lens;
            var current = lens.FieldOfView;
            var next = Mathf.MoveTowards(current, targetFov, fovLerpSpeed * Time.deltaTime);
            lens.FieldOfView = next;
            cam.m_Lens = lens;

            if (Mathf.Approximately(next, targetFov))
            {
                targetFov = -1f;
                fovLerpSpeed = 0f;
            }
        }

        public void SetFov(float fov, float blendSeconds)
        {
            if (!TryGetActiveCamera(out var cam))
            {
                return;
            }

            fov = Mathf.Clamp(fov, 30f, 120f);
            if (blendSeconds <= 0f)
            {
                var lens = cam.m_Lens;
                lens.FieldOfView = fov;
                cam.m_Lens = lens;
                targetFov = -1f;
                fovLerpSpeed = 0f;
                return;
            }

            targetFov = fov;
            fovLerpSpeed = Mathf.Abs(cam.m_Lens.FieldOfView - fov) / blendSeconds;
        }

        public bool TryGetActiveFov(out float fov)
        {
            if (TryGetActiveCamera(out var cam))
            {
                fov = cam.m_Lens.FieldOfView;
                return true;
            }

            fov = 0f;
            return false;
        }

        public bool TryGetActiveCamera(out CinemachineVirtualCamera cam)
        {
            cam = null;
            if (!activeToken.IsValid || !groups.TryGetValue(activeToken.Id, out var group))
            {
                return false;
            }

            var fp = group.FirstPersonCam;
            var tp = group.ThirdPersonCam;
            if (fp != null && tp != null)
            {
                cam = fp.Priority >= tp.Priority ? fp : tp;
            }
            else
            {
                cam = fp ?? tp;
            }

            return cam != null;
        }

        private EventHandledState OnSwitchRequest(in CameraGroupSwitchRequest request)
        {
            Switch(request.Token, request.Mode, request.BlendTime);
            return EventHandledState.Handled;
        }

        private EventHandledState OnSetFovRequest(in LocalPlayerSetFovEvent evt)
        {
            SetFov(evt.Fov, Mathf.Max(0f, evt.BlendSeconds));
            return EventHandledState.Handled;
        }

        private void ApplyMode(CameraGroup group, CameraViewMode mode)
        {
            if (group.FirstPersonCam == null && group.ThirdPersonCam == null)
            {
                Debug.LogError("[CameraGroupManager] CameraGroup has no cameras assigned.");
                return;
            }

            if (group.FirstPersonCam != null)
            {
                group.FirstPersonCam.Priority = mode == CameraViewMode.FirstPerson ? ActivePriority : InactivePriority;
            }

            if (group.ThirdPersonCam != null)
            {
                group.ThirdPersonCam.Priority = mode == CameraViewMode.ThirdPerson ? ActivePriority : InactivePriority;
            }

            group.CameraViewMode = mode;
        }

        private void ApplyBlend(float blendTime)
        {
            if (brain == null)
            {
                return;
            }

            var targetBlend = blendTime > 0f ? blendTime : defaultBlendTime;
            var blend = brain.m_DefaultBlend;
            blend.m_Time = targetBlend;
            brain.m_DefaultBlend = blend;
        }

        private static void SetInactive(CameraGroup group)
        {
            if (group.FirstPersonCam != null)
            {
                group.FirstPersonCam.Priority = InactivePriority;
            }

            if (group.ThirdPersonCam != null)
            {
                group.ThirdPersonCam.Priority = InactivePriority;
            }
        }
    }
}


