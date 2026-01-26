using System;
using System.Collections.Generic;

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
        private readonly ulong Id;                    // Id：64位无符号整数（ulong），空间大，碰撞概率更低

        internal StateMachineToken(ulong id)          // id：注册器内部生成的稳定标识（外部不能随意构造）
        {
            Id = id;                                  // 保存稳定标识
        }

        public bool Equals(StateMachineToken other)   // other：用于比较的另一个 Token
        {
            return Id == other.Id;                    // Id 相同即认为是同一个 Token
        }

        public override bool Equals(object obj)       // obj：object 级别的比较入口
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

        public bool IsValid => Id != 0;               // IsValid：约定 Id=0 代表无效 Token

        public static StateMachineToken Invalid => default; // default：结构体默认值，Id=0
    }

    public static class StateMachineRegistrar
    {
        private static bool _built = false;

        private static readonly SortedList<string, Type> _pending =
            new SortedList<string, Type>(StringComparer.Ordinal);
        // _pending：待注册类型列表（Build 前阶段）
        // key：string = FullNameKey（用于排序）
        // value：Type = 外界注册的 StateMachine 类型
        // StringComparer.Ordinal：按字节序排序，跨平台/跨语言区域稳定

        private static Dictionary<StateMachineToken, StateMachinePool> _byToken;
        // _byToken：Build 后生成的 Token -> 对象池（用于 TryGetInstance 快速查询）

        private static Dictionary<string, StateMachineToken> _tokenByFullName;
        // _tokenByFullName：Build 后生成的 FullName -> Token 字典（用于反向查询）

        /// <summary>
        /// Register：注册一个 StateMachine 类型。
        ///
        /// 规则：
        /// - 用 Type.FullName 作为唯一 Key
        /// - 同一个 FullName 只能绑定一个 Type（否则破坏“一 Token 对应一个对象池”）
        /// </summary>
        public static void Register(Type stateMachineType)
        // stateMachineType：外界传入的 StateMachine 类型
        {
            if (stateMachineType == null) throw new ArgumentNullException(nameof(stateMachineType));
            if (!typeof(StateMachine).IsAssignableFrom(stateMachineType))
                throw new ArgumentException($"Type '{stateMachineType.FullName}' 必须继承 StateMachine。", nameof(stateMachineType));
            if (stateMachineType.IsAbstract)
                throw new ArgumentException($"Type '{stateMachineType.FullName}' 不能是抽象类。", nameof(stateMachineType));

            var key = GetStableFullNameKey(stateMachineType); // key：稳定 FullNameKey（排序依据）

                if (_built)
                {
                    // 因为 Build 后我们已经清空 _pending，并冻结映射
                    throw new InvalidOperationException("已经 Build 完成，不能再 Register 新对象。");
                }

                if (_pending.TryGetValue(key, out var existed))
                {
                    // TryGetValue：如果这个 FullNameKey 已经注册过，检查是否是同一个 Type
                    if (existed != stateMachineType)
                    {
                        // 同 FullName 出现两个不同类型，会导致 Token 指向不唯一
                        throw new InvalidOperationException(
                            $"重复注册：FullNameKey='{key}' 已经绑定了另一个 StateMachine 类型，违背唯一对应关系。");
                    }

                    // 重复注册同一个 Type：幂等（不做任何事）
                    return;
                }

                _pending.Add(key, stateMachineType);          // Add：插入 SortedList（按 key 自动排序）
        }

        /// <summary>
        /// TryGetInstance：通过 Token 查询 StateMachine 实例（首次调用时才 Build），并提供回池方法。
        /// </summary>
        public static bool TryGetInstance(StateMachineToken token, out StateMachine instance)
        // token：要查询的 Token
        // out StateMachine instance：输出找到的实例对象；失败输出 null
        // out Action returnToPool：将实例归还对象池的方法；失败输出 null
        {
            EnsureBuilt();                                    // EnsureBuilt：按需 Build（延迟构建）
      
            if (_byToken.TryGetValue(token, out var pool)) // TryGetValue：哈希表查找，平均 O(1)
            {
                var rented = pool.Rent();                 // 从池中取出实例（若池空则创建）
                instance = rented;
                return true;
            }

            instance = null;
            return false;
        }

        public static bool TryReturnInstance(StateMachine instance)
        {
            EnsureBuilt();
            if (_byToken.TryGetValue(StateMachineRegistrar.GetTokenByInstance(instance), out var pool))
            {
                pool.Return(instance);
                return true;
            }
            return false;
        }

        /// <summary>
        /// GetTokenByInstance：通过 object 得到它的 Token（首次调用时才 Build）。
        /// </summary>
        public static StateMachineToken GetTokenByInstance(StateMachine instance)
        // instance：要查询 Token 的对象实例
        {
            if (instance == null) throw new ArgumentNullException(nameof(instance));

            var key = GetStableFullNameKey(instance.GetType()); // 用 FullNameKey 定位 Token
            EnsureBuilt();                                      // 确保字典已生成

       
                return _tokenByFullName.TryGetValue(key, out var token)
                    ? token
                    : StateMachineToken.Invalid;
        }

        public static StateMachineToken GetToken<T>() where T : StateMachine
        {
            var key = GetStableFullNameKey(typeof(T)); // 用 FullNameKey 定位 Token
            EnsureBuilt();
            return _tokenByFullName.TryGetValue(key, out var token)
                ? token
                : StateMachineToken.Invalid;
        }

        /// <summary>
        /// EnsureBuilt：仅在首次查询时 Build 映射。
        ///
        /// Build 行为：
        /// - 遍历 SortedList（已按 FullName 排好序）
        /// - 对每个 FullNameKey 计算稳定哈希 Token
        /// - 把 Token->object 和 FullName->Token 放进静态字典
        /// - 做碰撞检测：如果 Token 相同但 FullNameKey 不同，直接报错
        /// </summary>
        private static void EnsureBuilt()
        {
       
                if (_built) return; // 已 Build：直接返回

                _byToken = new Dictionary<StateMachineToken, StateMachinePool>(_pending.Count);
                // 容量预分配：减少扩容（扩容会分配新数组+搬运数据）

                _tokenByFullName = new Dictionary<string, StateMachineToken>(_pending.Count, StringComparer.Ordinal);
                // StringComparer.Ordinal：保证 key 查找规则稳定一致

                // 碰撞检测用：记录“Token -> FullNameKey”
                var fullNameByToken = new Dictionary<StateMachineToken, string>(_pending.Count);
                // fullNameByToken：用于检查哈希碰撞（同 Token 不允许对应不同 FullNameKey）

                foreach (var kv in _pending)
                // kv：KeyValuePair<string, object>
                // kv.Key：FullNameKey（已经按 FullName 排好序）
                // kv.Value：object 实例
                {
                    var fullNameKey = kv.Key;                 // fullNameKey：排序 key，也是唯一识别 key
                    var stateMachineType = kv.Value;           // stateMachineType：注册的类型

                    var token = new StateMachineToken(HashFullName64(fullNameKey));
                    // HashFullName64：对 FullNameKey 做稳定哈希，生成 64位 Token.Id
                    // “稳定哈希”意思是：不同机器/不同进程/不同时间，输入一样输出就一样

                    // --- 碰撞检测（非常重要） ---
                    if (fullNameByToken.TryGetValue(token, out var existedName) &&
                        !string.Equals(existedName, fullNameKey, StringComparison.Ordinal))
                    {
                        // 如果 token 相同但 FullNameKey 不同 => 哈希碰撞
                        // 理论上概率很低，但一旦出现必须拒绝，否则会破坏唯一对应
                        throw new InvalidOperationException(
                            $"Token 哈希碰撞：'{existedName}' 与 '{fullNameKey}' 得到了同一个 Token。");
                    }

                    fullNameByToken[token] = fullNameKey;     // 记录 Token -> FullNameKey

                    _byToken[token] = new StateMachinePool(stateMachineType); // 写入 Token -> 对象池
                    _tokenByFullName[fullNameKey] = token;    // 写入 FullNameKey -> Token
                }

                _built = true;                                // 标记完成
                _pending.Clear();                             // 释放 pending（Build 后不再需要）
        }

        /// <summary>
        /// GetStableFullNameKey：生成用于排序/标识的稳定字符串。
        /// 你指定 “用 FullName 排序”，所以优先用 Type.FullName。
        /// </summary>
        private static string GetStableFullNameKey(Type type)
        // type：反射类型对象（描述“这是哪个类”）
        {
            // FullName：
            // - 通常为 "命名空间.类型名"
            // - 嵌套类型可能含 '+'
            // - 泛型类型可能含 `1、`2 等标记
            if (!string.IsNullOrEmpty(type.FullName))
                return type.FullName;

            // 极少数情况下 FullName 可能为空（例如动态生成类型）
            // 兜底用 AssemblyQualifiedName（更长但更唯一）
            if (!string.IsNullOrEmpty(type.AssemblyQualifiedName))
                return type.AssemblyQualifiedName;

            // 最后兜底：Name（不一定唯一，但至少不为空）
            return type.Name;
        }

        /// <summary>
        /// HashFullName64：对 FullNameKey 做 64 位稳定哈希（FNV-1a）。
        ///
        /// FNV-1a 是什么？
        /// - 一种简单且常用的非加密哈希算法（non-cryptographic hash）
        /// - 特点：实现短、速度快、跨平台输出稳定
        /// - 适用于：键索引、稳定 ID（不是用于安全加密）
        /// </summary>
        private static ulong HashFullName64(string fullNameKey)
        // fullNameKey：输入字符串（FullNameKey）
        {
            // FNV-1a 64-bit 的两个固定常量：
            // offset_basis：初始哈希值（算法规定的常量）
            // prime：乘法因子（算法规定的常量）
            const ulong offsetBasis = 14695981039346656037UL;
            const ulong prime = 1099511628211UL;

            ulong hash = offsetBasis;                         // hash：哈希累积值，从 offsetBasis 开始

            for (int i = 0; i < fullNameKey.Length; i++)
            // i：字符索引，从 0 遍历到 Length-1
            {
                hash ^= fullNameKey[i];                       // XOR：把当前字符混入哈希
                hash *= prime;                                // 乘 prime：扩散影响，让变化传播到更多位
            }

            // 约定 0 为 Invalid，因此避免返回 0
            // 如果 hash 恰好为 0（极小概率），就给它变成一个非零值
            return hash == 0 ? 1UL : hash;
        }

        /// <summary>
        /// StateMachine 对象池：按需创建并复用实例。
        /// </summary>
        private sealed class StateMachinePool
        {
            private readonly Stack<StateMachine> _pool = new Stack<StateMachine>();
            private readonly Func<StateMachine> _factory;

            public StateMachinePool(Type type)
            {
                if (type == null) throw new ArgumentNullException(nameof(type));
                if (!typeof(StateMachine).IsAssignableFrom(type))
                    throw new ArgumentException($"Type '{type.FullName}' 必须继承 StateMachine。", nameof(type));
                if (type.IsAbstract)
                    throw new ArgumentException($"Type '{type.FullName}' 不能是抽象类。", nameof(type));

                _factory = () => (StateMachine)Activator.CreateInstance(type);
            }

            public StateMachine Rent()
            {
                return _pool.Count > 0 ? _pool.Pop() : _factory();
            }

            public void Return(StateMachine instance)
            {
                if (instance == null) return;
                _pool.Push(instance);
            }
        }
    }
}
