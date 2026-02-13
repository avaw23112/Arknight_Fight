using System;
using System.Collections.Generic;
using Arch;
using Arch.Core.Extensions;
using Arch.Tools;
using Arch.Tools.Pool;
using Core.Core.Attack.Common;
using Core.Core.Attack.Component;
using Core.Core.Attack.Event;
using Core.Core.Entity;
using Core.Core.Event;
using Core.Entity;
using Core.Net.Event.LocalEvent.Server;
using Core.Net.Event.NetEvent.ClientMessage;
using Core.Net.NetEvent.ClientEvent;
using Core.Net.NetEvent.ServerMessage;
using Core.Net.NetEventBus;
using LayerBase.Core.Event;
using LayerBase.DI;
using Mirror;
using UnityEngine;

namespace Core.Core.Attack.Attack
{
    /// <summary>
    /// 攻击管理器：负责对动态数值进行读写、通知视觉接口调用、对网络进行广播。
    /// 不负责命中判定。
    /// </summary>
    public class AttackManager
    {
        private readonly IService layerContainer;
        private readonly AttackCommandBuffer buffer = new AttackCommandBuffer();
        private readonly HashSet<AttackCommandId> processedCommands = new HashSet<AttackCommandId>();
        private readonly Queue<(AttackCommandId id, double arrivalTime)> processedOrder = new Queue<(AttackCommandId, double)>();
        private const double DedupWindowSeconds = 5.0; // 滑动时间窗口，防止集合无限增长
    
        public AttackManager(IService layerContainer)
        {
            this.layerContainer = layerContainer;
            layerContainer.Subscribe<LocalCommend_AttackHit>(OnCommendAttackHit);
            layerContainer.Subscribe<LocalCommend_AttackHitBatch>(OnCommendAttackBatch);

            layerContainer.Subscribe<LocalSRC_AttackHitEvent>(OnServerReceivedHit);
            layerContainer.Subscribe<LocalSRC_AttackHitBatchEvent>(OnServerReceivedHitBatch);

            layerContainer.Subscribe<LocalCRS_AttackHitEvent>(OnServerBroadcastHit);
            layerContainer.Subscribe<LocalCRS_AttackHitBatchEvent>(OnServerBroadcastHitBatch);
        }

        private EventHandledState OnCommendAttackHit(in LocalCommend_AttackHit value)
        {
            buffer.Enqueue(value.Command); // 默认先入缓存，统一由 Flush 发送/处理
            return EventHandledState.Handled;
        }

        private EventHandledState OnCommendAttackBatch(in LocalCommend_AttackHitBatch value)
        {
            if (value.Batch.Commands == null) return EventHandledState.HandledAndContinue;

            if (NET_EVENTBUS.IsServer)
            {
                HandleServerHitBatch(value.Batch.Commands);
            }
            else
            {
                NET_EVENTBUS.SendToServer(new CTS_AttackHitBatchMessage { batch = value.Batch });
            }
            return EventHandledState.Handled;
        }

        private EventHandledState OnServerReceivedHit(in LocalSRC_AttackHitEvent value)
        {
            HandleServerHit(value.command);
            return EventHandledState.Handled;
        }

        private EventHandledState OnServerReceivedHitBatch(in LocalSRC_AttackHitBatchEvent value)
        {
            if (value.batch.Commands != null)
            {
                HandleServerHitBatch(value.batch.Commands);
            }
            return EventHandledState.Handled;
        }

        private EventHandledState OnServerBroadcastHit(in LocalCRS_AttackHitEvent value)
        {
            ApplyHitEffect(value.command);
            return EventHandledState.Handled;
        }

        private EventHandledState OnServerBroadcastHitBatch(in LocalCRS_AttackHitBatchEvent value)
        {
            if (value.batch.Commands != null)
            {
                foreach (var cmd in value.batch.Commands)
                {
                    ApplyHitEffect(cmd);
                }
            }
            return EventHandledState.Handled;
        }

        private void HandleServerHit(in AttackHitCommand cmd)
        {
            if (!ApplyHitEffect(cmd)) return; // 重复命令直接丢弃，不再广播
            NET_EVENTBUS.Broadcast(new STC_AttackHitMessage { command = cmd });
        }

        private void HandleServerHitBatch(IReadOnlyList<AttackHitCommand> commands)
        {
            var processed = new List<AttackHitCommand>(commands.Count);
            foreach (var cmd in commands)
            {
                if (ApplyHitEffect(cmd))
                {
                    processed.Add(cmd);
                }
            }
            if (processed.Count > 0)
            {
                NET_EVENTBUS.Broadcast(new STC_AttackHitBatchMessage
                {
                    batch = new AttackHitBatchCommand { Commands = processed }
                });
            }
        }

        /// <summary>实际攻击效果：数值、生效、视效等（留空由业务实现）。</summary>
        private bool ApplyHitEffect(in AttackHitCommand cmd)
        {
            if (!TryRegisterCommand(cmd.CommandId)) return false; // 去重：同一命令只处理一次
            
            var entityManager = layerContainer.GetService<EntityManager>();
            
            if (entityManager==null)
            {
                ArchLog.LogError($"致命错误!实体系统未注册!");
                return false;
            }
            if (!entityManager.TryGetEntity(cmd.HitInfo.Source, out var target))
            {
                ArchLog.LogError($"[AttackManager] 攻击目标不存在：{cmd.HitInfo.Target}");
                return false;
            }
            if (!entityManager.TryGetEntity(cmd.HitInfo.Target, out var source))
            {
                ArchLog.LogError($"[AttackManager] 攻击源不存在：{cmd.HitInfo.Source}");
                return false;
            }
            
            var damage = cmd.HitInfo.Damage;
            if (damage > 0)
            {
                var targetHealth = target.Get<HealthComponent>().HP;
                targetHealth -= damage;
                if (targetHealth <= 0)
                {
                    target.Set(new ValidTag(){IsAlive = false});
                    layerContainer.PostDrop(new LocalCommend_DestroyEntity()
                    {
                        entity = target
                    });
                }
                target.Set(new HealthComponent { HP = targetHealth });
            }
            
            var targetViewer = target.Get<ViewComponent>().gameObject;
            if (targetViewer)
            {
                targetViewer.GetComponent<IAttackReceiver>()?.OnAttackReceived(cmd.HitInfo);
            }
            
            return true;
        }

        /// <summary>兼容旧接口，仍可使用缓冲。</summary>
        public void FlushBatch()
        {
            using  (AttackCommandBufferHandle batch = buffer.Flush())
            {
                if (batch.Commands == null || batch.Commands.Count == 0)
                {
                    return;
                }
                if (NET_EVENTBUS.IsServer)
                {
                    HandleServerHitBatch(batch.Commands);
                }
                else
                {
                    NET_EVENTBUS.SendToServer(new CTS_AttackHitBatchMessage { batch = batch.batch });
                }
            }
        }

        public bool HasPending => !buffer.IsEmpty;

        private bool TryRegisterCommand(in AttackCommandId id)
        {
            PruneOld();

            if (processedCommands.Contains(id))
            {
                return false;
            }

            var now = (double)Time.realtimeSinceStartup;
            processedCommands.Add(id);
            processedOrder.Enqueue((id, now));
            return true;
        }

        private void PruneOld()
        {
            var now = (double)Time.realtimeSinceStartup;

            while (processedOrder.Count > 0)
            {
                var front = processedOrder.Peek();
                if (now - front.arrivalTime <= DedupWindowSeconds)
                {
                    break;
                }

                processedOrder.Dequeue();
                processedCommands.Remove(front.id);
            }
        }
    }
}
