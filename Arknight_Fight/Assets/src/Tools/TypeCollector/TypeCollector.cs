using System;
using System.Collections.Generic;
using Arch.Tools;

namespace Core.Core.Collector
{
    /// <summary>
    /// 通用类型收集器：注册类型、按稳定哈希生成 Token，并提供对象池租还。
    /// Token 类型由外部提供（需具备稳定等值与哈希），实例化时传入 tokenFactory。
    /// </summary>
    /// <typeparam name="TToken">Token 类型（结构体，需实现 IEquatable，并可由 ulong 构造）</typeparam>
    /// <typeparam name="TBase">被收集的基类或接口</typeparam>
    public sealed class TypeCollector<TToken, TBase>
        where TToken : struct, IEquatable<TToken>
        where TBase : class
    {
        private readonly Func<ulong, TToken> tokenFactory;

        private bool _built;
        private readonly SortedList<string, Type> _pending =
            new SortedList<string, Type>(StringComparer.Ordinal);

        private Dictionary<TToken, ObjectPool> _byToken;
        private Dictionary<string, TToken> _tokenByFullName;

        public TypeCollector(Func<ulong, TToken> tokenFactory)
        {
            this.tokenFactory = tokenFactory ?? throw new ArgumentNullException(nameof(tokenFactory));
        }

        public void Register(Type type)
        {
            if (type == null) throw new ArgumentNullException(nameof(type));
            if (!typeof(TBase).IsAssignableFrom(type))
                throw new ArgumentException($"Type '{type.FullName}' 必须继承/实现 {typeof(TBase).FullName}。", nameof(type));
            if (type.IsAbstract)
                throw new ArgumentException($"Type '{type.FullName}' 不能是抽象类。", nameof(type));

            var key = GetStableFullNameKey(type);
            if (_built) throw new InvalidOperationException("已 Build，不能再注册新类型。");
            if (_pending.TryGetValue(key, out var existed))
            {
                if (existed != type)
                    throw new InvalidOperationException($"重复注册：FullNameKey '{key}' 已绑定其他类型。");
                return;
            }

            _pending.Add(key, type);
        }

        public TToken GetToken<T>() where T : TBase
        {
            var key = GetStableFullNameKey(typeof(T));
            EnsureBuilt();
            return _tokenByFullName.TryGetValue(key, out var token) ? token : default;
        }

        public TToken GetToken(Type type)
        {
            if (type == null) throw new ArgumentNullException(nameof(type));
            var key = GetStableFullNameKey(type);
            EnsureBuilt();
            return _tokenByFullName.TryGetValue(key, out var token) ? token : default;
        }

        public bool TryGetInstance(TToken token, out TBase instance)
        {
            try
            {
                EnsureBuilt();
                if (_byToken.TryGetValue(token, out var pool))
                {
                    instance = pool.Rent();
                    return true;
                }

                instance = null;
                return false;
            }
            catch (Exception e)
            {
                ArchLog.LogError(e);
                throw;
            }
        }

        public bool TryReturnInstance(TBase instance)
        {
            try
            {
                if (instance == null) return false;
                EnsureBuilt();
                var token = GetToken(instance.GetType());
                if (_byToken.TryGetValue(token, out var pool))
                {
                    pool.Return(instance);
                    if (instance is IDisposable disposable)
                    {
                        disposable.Dispose();
                    }

                    return true;
                }
                return false;
            }
            catch (Exception e)
            {
                ArchLog.LogError(e);
                throw;
            }
        }

        private void EnsureBuilt()
        {
            if (_built) return;

            _byToken = new Dictionary<TToken, ObjectPool>(_pending.Count);
            _tokenByFullName = new Dictionary<string, TToken>(_pending.Count, StringComparer.Ordinal);
            var fullNameByToken = new Dictionary<TToken, string>(_pending.Count);

            foreach (var kv in _pending)
            {
                var fullNameKey = kv.Key;
                var type = kv.Value;
                var token = tokenFactory(HashFullName64(fullNameKey));

                if (fullNameByToken.TryGetValue(token, out var existed) &&
                    !string.Equals(existed, fullNameKey, StringComparison.Ordinal))
                {
                    throw new InvalidOperationException($"Token 哈希碰撞：'{existed}' 与 '{fullNameKey}'。");
                }

                fullNameByToken[token] = fullNameKey;
                _byToken[token] = new ObjectPool(type);
                _tokenByFullName[fullNameKey] = token;
            }

            _built = true;
            _pending.Clear();
        }

        private static string GetStableFullNameKey(Type type)
        {
            if (!string.IsNullOrEmpty(type.FullName))
                return type.FullName;
            if (!string.IsNullOrEmpty(type.AssemblyQualifiedName))
                return type.AssemblyQualifiedName;
            return type.Name;
        }

        private static ulong HashFullName64(string fullNameKey)
        {
            const ulong offsetBasis = 14695981039346656037UL;
            const ulong prime = 1099511628211UL;
            ulong hash = offsetBasis;
            for (int i = 0; i < fullNameKey.Length; i++)
            {
                hash ^= fullNameKey[i];
                hash *= prime;
            }
            return hash == 0 ? 1UL : hash;
        }

        private sealed class ObjectPool
        {
            private readonly Stack<TBase> _pool = new Stack<TBase>();
            private readonly Func<TBase> _factory;

            public ObjectPool(Type type)
            {
                _factory = () => (TBase)Activator.CreateInstance(type);
            }

            public TBase Rent()
            {
                return _pool.Count > 0 ? _pool.Pop() : _factory();
            }

            public void Return(TBase instance)
            {
                if (instance == null) return;
                _pool.Push(instance);
            }
        }
    }
}
