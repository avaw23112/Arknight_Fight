using System.Collections.Generic;
using Arch.Resource;
using Arch.Tools;
using Assets.HotFix.Test.CharacterTest.Character;
using Core.Core.Domain;
using Core.Core.Equip;
using Core.Core.Equip.Context;
using Core.Core.StatModifier.Context;
using Core.Core.Tool;
using Core.Net.NetEvent.NetEvent.CharacterStateEvent;
using UnityEngine;

namespace Assets.HotFix.Test.CharacterTest.Equip
{
    [Equip]
    public class TestEquip : BaseEquip
    {
        protected override void OnInit()
        {
            BaseEquipState = new Context<BaseEquipState>(new BaseEquipState
            {
                Prepare1InputWindowStartNormalized = 0.08f,
                Prepare1InputWindowEndNormalized = 0.9f,
                Prepare1AnimationEndNormalized = 0.98f,

                Prepare2InputWindowStartNormalized = 0.08f,
                Prepare2InputWindowEndNormalized = 0.9f,
                Prepare2AnimationEndNormalized = 0.98f,

                Prepare3InputWindowStartNormalized = 0.08f,
                Prepare3InputWindowEndNormalized = 0.9f,
                Prepare3AnimationEndNormalized = 0.98f,

                Prepare4InputWindowStartNormalized = 0.08f,
                Prepare4InputWindowEndNormalized = 0.9f,
                Prepare4AnimationEndNormalized = 0.98f,

                GuardPrepare1InputWindowStartNormalized = 0.05f,
                GuardPrepare1InputWindowEndNormalized = 0.85f,
                GuardPrepare1AnimationEndNormalized = 0.95f,

                LightAttack1StartupInputWindowStartNormalized = 0.35f,
                LightAttack1StartupInputWindowEndNormalized = 0.9f,
                LightAttack1RecoveryInputWindowStartNormalized = 0.35f,
                LightAttack1RecoveryInputWindowEndNormalized = 0.9f,
                LightAttack1HitActiveWindowStartNormalized = 0.22f,
                LightAttack1HitActiveWindowEndNormalized = 0.45f,
                LightAttack1AnimationEndNormalized = 0.98f,

                LightAttack2StartupInputWindowStartNormalized = 0.35f,
                LightAttack2StartupInputWindowEndNormalized = 0.9f,
                LightAttack2RecoveryInputWindowStartNormalized = 0.35f,
                LightAttack2RecoveryInputWindowEndNormalized = 0.9f,
                LightAttack2HitActiveWindowStartNormalized = 0.25f,
                LightAttack2HitActiveWindowEndNormalized = 0.5f,
                LightAttack2AnimationEndNormalized = 0.98f,

                LightAttack3StartupInputWindowStartNormalized = 0.35f,
                LightAttack3StartupInputWindowEndNormalized = 0.9f,
                LightAttack3RecoveryInputWindowStartNormalized = 0.35f,
                LightAttack3RecoveryInputWindowEndNormalized = 0.9f,
                LightAttack3HitActiveWindowStartNormalized = 0.3f,
                LightAttack3HitActiveWindowEndNormalized = 0.56f,
                LightAttack3AnimationEndNormalized = 0.98f,

                HeavyAttack1StartupInputWindowStartNormalized = 0.4f,
                HeavyAttack1StartupInputWindowEndNormalized = 0.92f,
                HeavyAttack1RecoveryInputWindowStartNormalized = 0.4f,
                HeavyAttack1RecoveryInputWindowEndNormalized = 0.92f,
                HeavyAttack1HitActiveWindowStartNormalized = 0.35f,
                HeavyAttack1HitActiveWindowEndNormalized = 0.67f,
                HeavyAttack1AnimationEndNormalized = 0.99f,

                HeavyAttack2StartupInputWindowStartNormalized = 0.4f,
                HeavyAttack2StartupInputWindowEndNormalized = 0.92f,
                HeavyAttack2RecoveryInputWindowStartNormalized = 0.4f,
                HeavyAttack2RecoveryInputWindowEndNormalized = 0.92f,
                HeavyAttack2HitActiveWindowStartNormalized = 0.38f,
                HeavyAttack2HitActiveWindowEndNormalized = 0.72f,
                HeavyAttack2AnimationEndNormalized = 0.99f,

                HeavyAttack3StartupInputWindowStartNormalized = 0.4f,
                HeavyAttack3StartupInputWindowEndNormalized = 0.92f,
                HeavyAttack3RecoveryInputWindowStartNormalized = 0.4f,
                HeavyAttack3RecoveryInputWindowEndNormalized = 0.92f,
                HeavyAttack3HitActiveWindowStartNormalized = 0.4f,
                HeavyAttack3HitActiveWindowEndNormalized = 0.75f,
                HeavyAttack3AnimationEndNormalized = 0.99f,

                HeavyAttack4StartupInputWindowStartNormalized = 0.4f,
                HeavyAttack4StartupInputWindowEndNormalized = 0.92f,
                HeavyAttack4RecoveryInputWindowStartNormalized = 0.4f,
                HeavyAttack4RecoveryInputWindowEndNormalized = 0.92f,
                HeavyAttack4HitActiveWindowStartNormalized = 0.42f,
                HeavyAttack4HitActiveWindowEndNormalized = 0.78f,
                HeavyAttack4AnimationEndNormalized = 0.99f,

                LightAttack4StartupInputWindowStartNormalized = 0.35f,
                LightAttack4StartupInputWindowEndNormalized = 0.9f,
                LightAttack4RecoveryInputWindowStartNormalized = 0.35f,
                LightAttack4RecoveryInputWindowEndNormalized = 0.9f,
                LightAttack4HitActiveWindowStartNormalized = 0.32f,
                LightAttack4HitActiveWindowEndNormalized = 0.58f,
                LightAttack4AnimationEndNormalized = 0.98f,

                CounterAttack1StartupInputWindowStartNormalized = 0.28f,
                CounterAttack1StartupInputWindowEndNormalized = 0.85f,
                CounterAttack1RecoveryInputWindowStartNormalized = 0.28f,
                CounterAttack1RecoveryInputWindowEndNormalized = 0.85f,
                CounterAttack1HitActiveWindowStartNormalized = 0.18f,
                CounterAttack1HitActiveWindowEndNormalized = 0.42f,
                CounterAttack1AnimationEndNormalized = 0.95f,

                CounterAttack2StartupInputWindowStartNormalized = 0.28f,
                CounterAttack2StartupInputWindowEndNormalized = 0.85f,
                CounterAttack2RecoveryInputWindowStartNormalized = 0.28f,
                CounterAttack2RecoveryInputWindowEndNormalized = 0.85f,
                CounterAttack2HitActiveWindowStartNormalized = 0.2f,
                CounterAttack2HitActiveWindowEndNormalized = 0.48f,
                CounterAttack2AnimationEndNormalized = 0.95f,
            });

            gameObject =  ArchRes.Instantiate<GameObject>("LongSword");
            if (gameObject == null)
            {
                ArchLog.LogError("加载LongSword失败");
            }
            Wear();
        }

        protected override void OnDispose()
        {
        }

        public override IEnumerable<ModifierDefinition> BuildDefinition()
        {
            yield return new ModifierDefinition
            {
                ContextStatType = typeof(TestCharacter),
            };
        }

        public override void ExportState(ref EquipState stateSyncEvent)
        {
        }

        public override void ImportState(in EquipState stateSyncEvent)
        {
        }
    }
}
