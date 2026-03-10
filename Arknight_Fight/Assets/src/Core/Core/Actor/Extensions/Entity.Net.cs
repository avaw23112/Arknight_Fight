using Arch.Core;
using Arch.Core.Extensions;
using Core.Core.Attack;
using Core.Net.Component;

namespace Core.Core.Actor.Extensions
{
    public static class Entity_Net
    {
        /// <summary>
        /// 尝试直接从实体组件读取网络 token。
        /// </summary>
        public static bool TryGetNetToken(this Arch.Core.Entity entity, out NetEntityToken token)
        {
            token = NetEntityToken.None;
            if (entity == Arch.Core.Entity.Null || !entity.IsAlive())
            {
                return false;
            }

            if (!entity.Has<NetEntityTokenComponent>())
            {
                return false;
            }

            token = entity.Get<NetEntityTokenComponent>().Token;
            return token.IsValid;
        }

        /// <summary>
        /// 直接读取实体网络 token，读取失败时返回 NetEntityToken.None。
        /// </summary>
        public static NetEntityToken GetNetToken(this Arch.Core.Entity entity)
        {
            return entity.TryGetNetToken(out NetEntityToken token) ? token : NetEntityToken.None;
        }
    }
}
