using System;

namespace Core.Core.StateMachine.Collector
{
    /// <summary>
    /// StateMachineToken：用于在系统内稳定引用某个“已注册对象”。
    ///
    /// 核心设计：
    /// - Token 的 Id 不再是“排序名次”，而是 FullName 的稳定哈希值。
    /// - 只要 FullName 不变，Token 永远不变。
    /// - 新增类型不会影响旧 Token。
    /// </summary>
    public readonly struct StateMachineToken : IEquatable<StateMachineToken>
    {
        private readonly ulong Id; // Id：64位无符号整数（ulong），空间大，碰撞概率更低

        internal StateMachineToken(ulong id) // id：注册器内部生成的稳定标识（外部不能随意构造）
        {
            Id = id; // 保存稳定标识
        }

        public bool Equals(StateMachineToken other) // other：用于比较的另一个 Token
        {
            return Id == other.Id; // Id 相同即认为是同一个 Token
        }

        public override bool Equals(object obj) // obj：object 级别的比较入口
        {
            return obj is StateMachineToken other && Equals(other);
            // obj is StateMachineToken other：如果 obj 是 Token，则取出为 other
            // Equals(other)：调用强类型 Equals，避免重复逻辑
        }

        public override int GetHashCode()
        {
            // Dictionary 的哈希码是 int，所以这里把 ulong 压缩成 int
            // XOR 混合高低 32 位：减少低位信息不足导致的冲突
            return (int)(Id ^ (Id >> 32));
        }

        public override string ToString()
        {
            return $"StateMachineToken(0x{Id:X16})";
            // X16：十六进制输出，16 位宽，方便日志里对比
        }

        public static bool operator ==(StateMachineToken a, StateMachineToken b) => a.Id == b.Id;
        public static bool operator !=(StateMachineToken a, StateMachineToken b) => a.Id != b.Id;

        public bool IsValid => Id != 0; // IsValid：约定 Id=0 代表无效 Token

        public static StateMachineToken Invalid => default; // default：结构体默认值，Id=0
    }
}