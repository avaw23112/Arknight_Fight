using System;
using UnityEngine;

namespace Core.Graph.PhysicsWrapper
{
    /// <summary>
    /// 由物理采样得到的接触状态，供 ECS 逻辑层消费。
    /// </summary>
    [Serializable]
    public struct PhysicsContactState
    {
        public bool IsGrounded;
        public Vector3 GroundNormal;
        public float GroundDistance;
        public float GroundSlope;

        public bool HasCeiling;
        public Vector3 CeilingNormal;
        public float CeilingDistance;

        public bool HasWall;
        public Vector3 WallNormal;
        public float WallDistance;
        public float WallAngle; // 与移动方向的夹角

        public bool HasStep;
        public float StepHeight;

        public Vector3 LastSamplePosition;
        public Quaternion LastSampleRotation;

        public void Clear()
        {
            IsGrounded = false;
            GroundNormal = Vector3.up;
            GroundDistance = 0f;
            GroundSlope = 0f;

            HasCeiling = false;
            CeilingNormal = Vector3.down;
            CeilingDistance = 0f;

            HasWall = false;
            WallNormal = Vector3.zero;
            WallDistance = 0f;
            WallAngle = 0f;

            HasStep = false;
            StepHeight = 0f;

            LastSamplePosition = Vector3.zero;
            LastSampleRotation = Quaternion.identity;
        }
    }
}
