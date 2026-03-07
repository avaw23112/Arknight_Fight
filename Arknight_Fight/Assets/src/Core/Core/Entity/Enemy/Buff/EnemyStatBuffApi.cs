using Arch.Core;
using Core.Core.Entity.Enemy.Collector;
using Core.Core.Entity.Enemy.Component;
using Core.Core.StatModifier.Buff.Collector;

namespace Core.Core.Entity.Enemy.Buff
{
    public static class EnemyStatBuffApi
    {
        public static bool TryApply<TStatEffect>(
            ref EnemyCommandMailboxComponent mailbox,
            Arch.Core.Entity                 source,
            float                            durationOverride          = -1f,
            float                            frequenceIntervalOverride = -1f,
            short                            stackDelta                = 1)
            where TStatEffect : IStatBuffEffect, new()
        {
            BuffToken token = StatBuffEffectCollector.GetToken(typeof(TStatEffect));
            if (!token.IsValid)
            {
                return false;
            }

            mailbox.HasBuffCmd = true;
            mailbox.BuffCmd = new CmdBuff
            {
                Type = EnemyBuffCommandType.Add,
                BuffToken = token,
                Duration = durationOverride,
                FrequenceIntervalOverride = frequenceIntervalOverride,
                StackDelta = stackDelta,
                Source = source
            };
            return true;
        }

        public static bool TryRemove<TStatEffect>(
            ref EnemyCommandMailboxComponent mailbox,
            Arch.Core.Entity source)
            where TStatEffect : IStatBuffEffect, new()
        {
            BuffToken token = StatBuffEffectCollector.GetToken(typeof(TStatEffect));
            if (!token.IsValid)
            {
                return false;
            }

            mailbox.HasBuffCmd = true;
            mailbox.BuffCmd = new CmdBuff
            {
                Type = EnemyBuffCommandType.Remove,
                BuffToken = token,
                Duration = 0f,
                FrequenceIntervalOverride = 0f,
                StackDelta = 0,
                Source = source
            };
            return true;
        }
    }
}
