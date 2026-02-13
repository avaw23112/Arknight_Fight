using System.Collections.Generic;
using Arch.Core;

namespace Core.Core.Attack
{
    /// <summary>
    /// 连续索引的句柄表：NetEntityToken -> Entity。支持池化归还并用版本号防止陈旧句柄。
    /// </summary>
    public sealed class EntityHandleTable
    {
        private struct Slot
        {
            public Arch.Core.Entity Entity;
            public uint Version;
            public bool Occupied;
        }

        private readonly List<Slot> slots = new List<Slot>(256);
        private readonly Stack<int> free = new Stack<int>(256);
        private readonly Dictionary<Arch.Core.Entity, NetEntityToken> reverse = new Dictionary<Arch.Core.Entity, NetEntityToken>(256);

        public EntityHandleTable()
        {
            slots.Add(default); // 0 号不用，避免默认值冲突
        }

        public NetEntityToken Allocate(Arch.Core.Entity entity)
        {
            if (reverse.TryGetValue(entity, out var existing))
            {
                return existing;
            }

            int index = free.Count > 0 ? free.Pop() : slots.Count;
            Slot slot = slots.Count > index ? slots[index] : default;

            // 每次分配递增版本，避免旧 token 误用
            var version = slot.Version + 1;
            if (version == 0) version = 1; // 防止溢出到 0

            slot.Entity = entity;
            slot.Version = version;
            slot.Occupied = true;

            if (index == slots.Count)
                slots.Add(slot);
            else
                slots[index] = slot;

            var token = new NetEntityToken(index, version);
            reverse[entity] = token;
            return token;
        }

        public bool TryGetEntity(NetEntityToken token, out Arch.Core.Entity entity)
        {
            entity = Arch.Core.Entity.Null;
            if (!token.TryDecode(out var index, out var version)) return false;
            if (index <= 0 || index >= slots.Count) return false;

            var slot = slots[index];
            if (!slot.Occupied || slot.Version != version) return false;

            entity = slot.Entity;
            return true;
        }

        public bool TryGetToken(Arch.Core.Entity entity, out NetEntityToken token)
        {
            return reverse.TryGetValue(entity, out token);
        }

        public void Release(Arch.Core.Entity entity)
        {
            if (!reverse.TryGetValue(entity, out var token)) return;
            Release(token);
        }

        public void Release(NetEntityToken token)
        {
            if (!token.TryDecode(out var index, out var version)) return;
            if (index <= 0 || index >= slots.Count) return;

            var slot = slots[index];
            if (!slot.Occupied || slot.Version != version) return;

            slot.Occupied = false;
            var releasedEntity = slot.Entity;
            slot.Entity = Arch.Core.Entity.Null;
            slots[index] = slot;
            reverse.Remove(releasedEntity);
            free.Push(index);
        }
    }
}
