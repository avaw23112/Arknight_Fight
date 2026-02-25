using UnityEngine;

namespace Core.Entity.State
{
    public struct ViewState
    {
        public float yaw;    //水平视角角度（统一坐标系：世界 or 角色局部，必须一致）
        public float pitch;  //俯仰角（需要 clamp 上下限）
        public int yawDir; //水平移动方向
        public int pitchDir;
        
        public float fov;//视野角（冲刺/瞄准/技能可改）
        public Vector3 viewPivotWorld;//相机参考点（头部附近，但不直接绑头骨）
        public Impulse recoilImpulse;//受击/爆炸/落地抖动（表现用，幅度小）
        public Shake cameraShake;//网络/回放对齐用序号或时间戳
    }
    
    public struct Impulse
    {
        public Vector3 force;
        public Vector3 torque;
    }
    
    public struct Shake
    {
        public float time;
        public float magnitude;
    }
}