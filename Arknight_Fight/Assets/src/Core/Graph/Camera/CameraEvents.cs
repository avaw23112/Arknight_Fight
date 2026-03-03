using Core.Entity.State;
using Core.Net;

namespace Core.Graph.Camera
{
    /// <summary>视角模式：第一人称 / 第三人称。</summary>
    public enum CameraViewMode
    {
        FirstPerson,
        ThirdPerson,
        None
    }

    /// <summary>请求在指定角色的摄像机组之间切换。</summary>
    public struct CameraGroupSwitchRequest
    {
        public CameraGroupToken Token;
        public CameraViewMode Mode;
        public float BlendTime;
    }

    /// <summary>转身驱动事件，携带角色与其最新的 ViewState（远端/本地通用）。</summary>
    public struct LocalCommend_TurnInPlaceEvent
    {
        public NetworkIdentifyToken CharacterToken;
        public ViewState ViewState;
        public bool isIdle;
    }

    /// <summary>视角目标切换请求：指定摄像机组、模式，以及是否为本地玩家。</summary>
    public struct LocalCommend_SwitchViewTarget
    {
        public CameraGroupToken Token;
        public CameraViewMode Mode;
        public bool IsLocalPlayer;
    }

    /// <summary>ViewState 更新广播，供展示层消费。</summary>
    public struct LocalManager_ViewStateUpdatedEvent
    {
        public CameraGroupToken Token;
        public bool IsLocalPlayer;
        public ViewState ViewState;
    }

    public struct LocalCommend_ViewStateUpdatedEvent
    {
        public NetworkIdentifyToken CharacterToken;
        public ViewState ViewState;
        public bool IsLocalPlayer;
    }

    /// <summary>设置视角仰俯上下限（度），有效范围 0~180；内部会转换为 -DownLimit ~ UpLimit。</summary>
    public struct LocalCommend_SetViewPitchLimitEvent
    {
        /// <summary>仰角上限（0~180）。</summary>
        public float PitchUpLimit;
        /// <summary>俯角下限（0~180）。</summary>
        public float PitchDownLimit;
    }
}
