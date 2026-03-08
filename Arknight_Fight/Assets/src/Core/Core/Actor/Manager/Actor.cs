using System;
using System.Collections.Generic;
using Core.Core.Actor.InteractiveInterface;
using Core.Core.Actor.Manager.Cache;
using LayerBase.DI.Options;

namespace Core.Core.Actor
{
    /// <summary>
    /// 负责Cache目标类型的消息，同时在统一的周期批量消费
    /// </summary>
    public class Actor : IUpdate
    {
        public object ArcheType { get; set; } = null;

        public Queue<AttackCommend> AttackCommendQueue = new Queue<AttackCommend>();

        public Actor(object ArcheType)
        {
            this.ArcheType = ArcheType;
        }

        public void Receive(AttackCommend commend)
        {
            AttackCommendQueue.Enqueue(commend);
        }

        public void Update()
        {
            if (ArcheType == null)
            {
                return;
            }

            const int limitSize = 200; 
            int count = 0;
            while (AttackCommendQueue.Count != 0 && count++ < limitSize)
            {
                var commend = AttackCommendQueue.Dequeue();
                if (ArcheType is  IDamageable damageable)
                {
                    damageable.OnDamage(commend.Target,commend.HitInfo);
                }

                if (ArcheType is IImpactable impactable)
                {
                    impactable.OnImpact(commend.Target,commend.HitInfo);
                }
            }
        }
    }
}