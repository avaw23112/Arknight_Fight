using System.Collections.Generic;
using Arch;
using Arch.Core;
using Attributes;
using Core.Core.Entity.Enemy.Buff;
using Core.Core.Entity.Enemy.Collector;
using Core.Core.Entity.Enemy.Component;
using Core.Core.StatModifier.Buff.Collector;
using UnityEngine;
using UnityEngine.Scripting;

namespace Core.Core.Entity.Enemy.System
{
    [System]
    
    [Preserve]
    public class EnemyBuffApplySystem : UpdateSystem<EnemyBuffRequestComponent, EnemyBuffContainerComponent, BuffResistTagComponent, EnemyDirtyFlagsComponent>
    {
        protected override void Run(Arch.Core.Entity entity, ref EnemyBuffRequestComponent request, ref EnemyBuffContainerComponent container, ref BuffResistTagComponent resist, ref EnemyDirtyFlagsComponent dirty)
        {
            if (!request.HasRequest)
            {
                return;
            }

            CmdBuff cmd = request.Command;
            request.HasRequest = false;
            if (!cmd.BuffToken.IsValid || cmd.Type == EnemyBuffCommandType.None)
            {
                return;
            }

            float now = Time.time;
            int slotIndex = EnemyBuffRuntimeUtil.FindSlotByToken(ref container, cmd.BuffToken);
            if (cmd.Type == EnemyBuffCommandType.Remove)
            {
                if (slotIndex >= 0)
                {
                    ref EnemyBuffContainerComponent.RuntimeSlot slot = ref EnemyBuffRuntimeUtil.GetSlot(ref container, slotIndex);
                    EnemyBuffRuntimeUtil.PushEvent(ref container, EnemyBuffContainerComponent.RuntimeEventType.Removed, slot.Token, slot.Stack, (byte)slotIndex, slot.Source);
                    slot = default;
                    dirty.Flags |= EnemyDirtyFlags.Buff;
                }

                EnemyBuffRuntimeUtil.SyncLegacyFields(ref container, now);
                return;
            }

            EnemyStatBuffDefinition definition = EnemyStatBuffDefinitionCache.Get(cmd.BuffToken);
            if (slotIndex < 0)
            {
                slotIndex = EnemyBuffRuntimeUtil.FindFreeSlot(ref container);
                if (slotIndex < 0)
                {
                    return;
                }

                ref EnemyBuffContainerComponent.RuntimeSlot slot = ref EnemyBuffRuntimeUtil.GetSlot(ref container, slotIndex);
                float duration = EnemyBuffRuntimeUtil.ResolveDuration(cmd.Duration, definition.Duration, resist.ResistPct);
                short stack = EnemyBuffRuntimeUtil.ResolveStackOnCreate(cmd.StackDelta, definition.MaxStack);
                float frequence = EnemyBuffRuntimeUtil.ResolveFrequence(cmd.FrequenceIntervalOverride, definition.FrequenceInterval);

                slot.Active = true;
                slot.Token = cmd.BuffToken;
                slot.Stack = stack;
                slot.EndTime = now + duration;
                slot.FrequenceInterval = frequence;
                slot.FrequenceAccumulator = 0f;
                slot.Source = cmd.Source;

                EnemyBuffRuntimeUtil.PushEvent(ref container, EnemyBuffContainerComponent.RuntimeEventType.Added, slot.Token, slot.Stack, (byte)slotIndex, slot.Source);
                dirty.Flags |= EnemyDirtyFlags.Buff;
                EnemyBuffRuntimeUtil.SyncLegacyFields(ref container, now);
                return;
            }

            ref EnemyBuffContainerComponent.RuntimeSlot existing = ref EnemyBuffRuntimeUtil.GetSlot(ref container, slotIndex);
            existing.Stack = EnemyBuffRuntimeUtil.ResolveStack(definition.StackPolicy, existing.Stack, cmd.StackDelta, definition.MaxStack);
            float nextDuration = EnemyBuffRuntimeUtil.ResolveDuration(cmd.Duration, definition.Duration, resist.ResistPct);
            existing.EndTime = EnemyBuffRuntimeUtil.ResolveEndTime(definition.DurationPolicy, existing.EndTime, now, nextDuration);

            if (cmd.FrequenceIntervalOverride > 0f)
            {
                existing.FrequenceInterval = cmd.FrequenceIntervalOverride;
                existing.FrequenceAccumulator = 0f;
            }
            else if (existing.FrequenceInterval <= 0f && definition.FrequenceInterval > 0f)
            {
                existing.FrequenceInterval = definition.FrequenceInterval;
            }

            existing.Source = cmd.Source != Arch.Core.Entity.Null ? cmd.Source : existing.Source;
            EnemyBuffRuntimeUtil.PushEvent(ref container, EnemyBuffContainerComponent.RuntimeEventType.Refreshed, existing.Token, existing.Stack, (byte)slotIndex, existing.Source);
            dirty.Flags |= EnemyDirtyFlags.Buff;
            EnemyBuffRuntimeUtil.SyncLegacyFields(ref container, now);
        }
    }

    [System]
    
    [Preserve]
    public class EnemyBuffTickFrequenceSystem : UpdateSystem<EnemyBuffContainerComponent, EnemyLodComponent>
    {
        protected override void Run(Arch.Core.Entity entity, ref EnemyBuffContainerComponent container, ref EnemyLodComponent lod)
        {
            if (lod.LodLevel == EnemyLodLevel.Far && Time.frameCount % 4 != 0)
            {
                return;
            }

            float now = Time.time;
            float dt = Time.deltaTime;
            for (int i = 0; i < EnemyBuffRuntimeUtil.MaxSlots; i++)
            {
                ref EnemyBuffContainerComponent.RuntimeSlot slot = ref EnemyBuffRuntimeUtil.GetSlot(ref container, i);
                if (!slot.Active || slot.EndTime <= now || slot.FrequenceInterval <= 0f)
                {
                    continue;
                }

                slot.FrequenceAccumulator += dt;
                while (slot.FrequenceAccumulator >= slot.FrequenceInterval)
                {
                    slot.FrequenceAccumulator -= slot.FrequenceInterval;
                    EnemyBuffRuntimeUtil.PushEvent(ref container, EnemyBuffContainerComponent.RuntimeEventType.Frequence, slot.Token, slot.Stack, (byte)i, slot.Source);
                }
            }

            EnemyBuffRuntimeUtil.SyncLegacyFields(ref container, now);
        }
    }

    [System]
    
    [Preserve]
    public class EnemyBuffExpireSystem : UpdateSystem<EnemyBuffContainerComponent, EnemyDirtyFlagsComponent>
    {
        protected override void Run(Arch.Core.Entity entity, ref EnemyBuffContainerComponent container, ref EnemyDirtyFlagsComponent dirty)
        {
            float now = Time.time;
            bool hasExpired = false;
            for (int i = 0; i < EnemyBuffRuntimeUtil.MaxSlots; i++)
            {
                ref EnemyBuffContainerComponent.RuntimeSlot slot = ref EnemyBuffRuntimeUtil.GetSlot(ref container, i);
                if (!slot.Active || slot.EndTime > now)
                {
                    continue;
                }

                EnemyBuffRuntimeUtil.PushEvent(ref container, EnemyBuffContainerComponent.RuntimeEventType.Expired, slot.Token, slot.Stack, (byte)i, slot.Source);
                slot = default;
                hasExpired = true;
            }

            if (hasExpired)
            {
                dirty.Flags |= EnemyDirtyFlags.Buff;
            }

            EnemyBuffRuntimeUtil.SyncLegacyFields(ref container, now);
        }
    }

    [System]
    
    [Preserve]
    public class EnemyBuffEffectDispatchSystem : UpdateSystem<EnemyBuffContainerComponent, EnemyStatModifierAggregateComponent, EnemyDirtyFlagsComponent, EnemyBlackboardComponent>
    {
        protected override void Run(Arch.Core.Entity entity, ref EnemyBuffContainerComponent container, ref EnemyStatModifierAggregateComponent ledger, ref EnemyDirtyFlagsComponent dirty, ref EnemyBlackboardComponent board)
        {
            for (int i = 0; i < container.EventCount; i++)
            {
                EnemyBuffContainerComponent.RuntimeEvent ev = EnemyBuffRuntimeUtil.GetEvent(in container, i);
                if (!ev.Token.IsValid || !StatBuffEffectCollector.TryGet(ev.Token, out IStatBuffEffect effect))
                {
                    continue;
                }

                try
                {
                    if (ev.Type == EnemyBuffContainerComponent.RuntimeEventType.Added)
                    {
                        StatBuffBuiltinContext context = new StatBuffBuiltinContext { Patch = StatBuffBuiltinPatch.Empty };
                        effect.OnAdded(entity, in ev, ref context);
                        EnemyBuffRuntimeUtil.ApplyBuiltinPatch(ref ledger, ref dirty, ref board, in context.Patch);
                    }
                    else if (ev.Type == EnemyBuffContainerComponent.RuntimeEventType.Removed ||
                             ev.Type == EnemyBuffContainerComponent.RuntimeEventType.Expired)
                    {
                        StatBuffBuiltinContext context = new StatBuffBuiltinContext { Patch = StatBuffBuiltinPatch.Empty };
                        effect.OnRemoved(entity, in ev, ref context);
                        EnemyBuffRuntimeUtil.ApplyBuiltinPatch(ref ledger, ref dirty, ref board, in context.Patch);
                    }
                    else if (ev.Type == EnemyBuffContainerComponent.RuntimeEventType.Frequence &&
                             effect is IStatBuffFrequenceEffect frequenceEffect)
                    {
                        frequenceEffect.OnFrequence(entity, ev, world);
                    }
                }
                finally
                {
                    StatBuffEffectCollector.TryReturn(effect);
                }
            }
        }
    }

    [System]
    
    [Preserve]
    public class EnemyBuffEventClearSystem : UpdateSystem<EnemyBuffContainerComponent>
    {
        protected override void Run(Arch.Core.Entity entity, ref EnemyBuffContainerComponent container)
        {
            container.EventCount = 0;
        }
    }

    internal static class EnemyStatBuffDefinitionCache
    {
        private static readonly Dictionary<BuffToken, EnemyStatBuffDefinition> cache = new Dictionary<BuffToken, EnemyStatBuffDefinition>();

        public static EnemyStatBuffDefinition Get(BuffToken token)
        {
            if (cache.TryGetValue(token, out EnemyStatBuffDefinition definition))
            {
                return definition;
            }

            definition = new EnemyStatBuffDefinition
            {
                Token = token,
                MaxStack = short.MaxValue,
                Duration = 3f,
                FrequenceInterval = 0f,
                DurationPolicy = BuffDurationPolicy.Refresh,
                StackPolicy = BuffStackPolicy.Additive
            };

            if (StatBuffEffectCollector.TryGet(token, out IStatBuffEffect effect))
            {
                try
                {
                    if (effect is IStatBuffDefinitionProvider provider)
                    {
                        EnemyStatBuffDefinition provided = provider.GetDefinition(token);
                        provided.Token = token;
                        definition = provided;
                    }
                }
                finally
                {
                    StatBuffEffectCollector.TryReturn(effect);
                }
            }

            cache[token] = definition;
            return definition;
        }
    }

    internal static class EnemyBuffRuntimeUtil
    {
        internal const int MaxSlots = 8;
        private const int MaxEvents = 8;

        internal static ref EnemyBuffContainerComponent.RuntimeSlot GetSlot(ref EnemyBuffContainerComponent container, int index)
        {
            switch (index)
            {
                case 0: return ref container.Slot0;
                case 1: return ref container.Slot1;
                case 2: return ref container.Slot2;
                case 3: return ref container.Slot3;
                case 4: return ref container.Slot4;
                case 5: return ref container.Slot5;
                case 6: return ref container.Slot6;
                default: return ref container.Slot7;
            }
        }

        internal static EnemyBuffContainerComponent.RuntimeEvent GetEvent(in EnemyBuffContainerComponent container, int index)
        {
            switch (index)
            {
                case 0: return container.Event0;
                case 1: return container.Event1;
                case 2: return container.Event2;
                case 3: return container.Event3;
                case 4: return container.Event4;
                case 5: return container.Event5;
                case 6: return container.Event6;
                default: return container.Event7;
            }
        }

        internal static void SetEvent(ref EnemyBuffContainerComponent container, int index, in EnemyBuffContainerComponent.RuntimeEvent ev)
        {
            switch (index)
            {
                case 0:
                    container.Event0 = ev;
                    return;
                case 1:
                    container.Event1 = ev;
                    return;
                case 2:
                    container.Event2 = ev;
                    return;
                case 3:
                    container.Event3 = ev;
                    return;
                case 4:
                    container.Event4 = ev;
                    return;
                case 5:
                    container.Event5 = ev;
                    return;
                case 6:
                    container.Event6 = ev;
                    return;
                default:
                    container.Event7 = ev;
                    return;
            }
        }

        internal static void PushEvent(ref EnemyBuffContainerComponent container, EnemyBuffContainerComponent.RuntimeEventType type, BuffToken token, short stack, byte slot, Arch.Core.Entity source)
        {
            if (container.EventCount >= MaxEvents)
            {
                return;
            }

            EnemyBuffContainerComponent.RuntimeEvent ev = new EnemyBuffContainerComponent.RuntimeEvent
            {
                Type = type,
                Token = token,
                Stack = stack,
                Slot = slot,
                Source = source
            };

            SetEvent(ref container, container.EventCount, in ev);
            container.EventCount++;
        }

        internal static int FindSlotByToken(ref EnemyBuffContainerComponent container, BuffToken token)
        {
            for (int i = 0; i < MaxSlots; i++)
            {
                ref EnemyBuffContainerComponent.RuntimeSlot slot = ref GetSlot(ref container, i);
                if (slot.Active && slot.Token == token)
                {
                    return i;
                }
            }

            return -1;
        }

        internal static int FindFreeSlot(ref EnemyBuffContainerComponent container)
        {
            for (int i = 0; i < MaxSlots; i++)
            {
                ref EnemyBuffContainerComponent.RuntimeSlot slot = ref GetSlot(ref container, i);
                if (!slot.Active)
                {
                    return i;
                }
            }

            return -1;
        }

        internal static float ResolveDuration(float overrideDuration, float definitionDuration, float resistPct)
        {
            float baseDuration = overrideDuration > 0f ? overrideDuration : definitionDuration;
            return Mathf.Max(0.01f, baseDuration * Mathf.Max(0f, 1f - resistPct));
        }

        internal static float ResolveFrequence(float overrideFrequence, float definitionFrequence)
        {
            return overrideFrequence > 0f ? overrideFrequence : Mathf.Max(0f, definitionFrequence);
        }

        internal static short ResolveStackOnCreate(short stackDelta, short maxStack)
        {
            int initial = Mathf.Max(1, stackDelta);
            return (short)Mathf.Clamp(initial, 1, Mathf.Max(1, maxStack));
        }

        internal static short ResolveStack(BuffStackPolicy policy, short currentStack, short stackDelta, short maxStack)
        {
            int max = Mathf.Max(1, maxStack);
            int current = Mathf.Max(1, currentStack);
            switch (policy)
            {
                case BuffStackPolicy.Override:
                    return (short)Mathf.Clamp(Mathf.Max(1, stackDelta), 1, max);
                case BuffStackPolicy.Clamp:
                    return (short)Mathf.Clamp(current, 1, max);
                default:
                    return (short)Mathf.Clamp(current + stackDelta, 1, max);
            }
        }

        internal static float ResolveEndTime(BuffDurationPolicy policy, float currentEndTime, float now, float nextDuration)
        {
            float currentRemain = Mathf.Max(0f, currentEndTime - now);
            switch (policy)
            {
                case BuffDurationPolicy.Extend:
                    return now + currentRemain + nextDuration;
                case BuffDurationPolicy.KeepMax:
                    return now + Mathf.Max(currentRemain, nextDuration);
                default:
                    return now + nextDuration;
            }
        }

        internal static void ApplyBuiltinPatch(ref EnemyStatModifierAggregateComponent ledger, ref EnemyDirtyFlagsComponent dirty, ref EnemyBlackboardComponent board, in StatBuffBuiltinPatch patch)
        {
            if (patch.HasMoveSpeedMulMin)
            {
                ledger.MoveSpeedMul = Mathf.Min(ledger.MoveSpeedMul, patch.MoveSpeedMulMin);
            }

            if (patch.HasDamageInMulMul)
            {
                ledger.DamageInMul *= patch.DamageInMulMul;
            }

            if (patch.HasInterruptResistAdd)
            {
                ledger.InterruptResistAdd += patch.InterruptResistAdd;
            }

            if (patch.HasBehaviorStateOverride)
            {
                board.BehaviorState = patch.BehaviorStateOverride;
            }

            EnemyDirtyFlags flags = patch.DirtyFlagsOr;
            if (patch.MarkBuffDirty)
            {
                flags |= EnemyDirtyFlags.Buff;
            }

            if (flags != EnemyDirtyFlags.None)
            {
                dirty.Flags |= flags;
            }
        }

        internal static void SyncLegacyFields(ref EnemyBuffContainerComponent container, float now)
        {
            container.Active = false;
            container.BuffToken = BuffToken.Invalid;
            container.RemainTime = 0f;
            container.Stack = 0;
            container.Source = Arch.Core.Entity.Null;

            for (int i = 0; i < MaxSlots; i++)
            {
                ref EnemyBuffContainerComponent.RuntimeSlot slot = ref GetSlot(ref container, i);
                if (!slot.Active)
                {
                    continue;
                }

                container.Active = true;
                container.BuffToken = slot.Token;
                container.RemainTime = Mathf.Max(0f, slot.EndTime - now);
                container.Stack = slot.Stack;
                container.Source = slot.Source;
                return;
            }
        }
    }
}
