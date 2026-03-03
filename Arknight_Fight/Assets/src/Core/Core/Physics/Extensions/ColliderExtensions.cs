using System.Collections.Concurrent;
using UnityEngine;

namespace Core.Graph.PhysicsWrapper.Extensions
{
    public static class ColliderExtensions
    {
        private static ConcurrentDictionary<Collider,Arch.Core.Entity> _entities = new ConcurrentDictionary<Collider,Arch.Core.Entity>();

        public static Arch.Core.Entity GetEntity(this Collider collider)
        {
            if (_entities.TryGetValue(collider, out var entity))
            {
                return entity;
            }
            return Arch.Core.Entity.Null;
        }

        public static bool AddEntity(this Collider collider, Arch.Core.Entity entity)
        {
            return _entities.TryAdd(collider, entity);
        }

        public static bool RemoveEntity(this Collider collider,out Arch.Core.Entity entity)
        {
            return _entities.TryRemove(collider,out entity);
        }
    }
}