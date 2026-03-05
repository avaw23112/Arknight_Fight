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
                Prepare1InputOpenNormalized = 0.08f,
                Prepare1InputCloseNormalized = 0.9f,
                Prepare1EndNormalized = 0.98f,

                Prepare2InputOpenNormalized = 0.08f,
                Prepare2InputCloseNormalized = 0.9f,
                Prepare2EndNormalized = 0.98f,

                GuardPrepare1InputOpenNormalized = 0.05f,
                GuardPrepare1InputCloseNormalized = 0.85f,
                GuardPrepare1EndNormalized = 0.95f,

                LightAttack1InputOpenNormalized = 0.35f,
                LightAttack1InputCloseNormalized = 0.9f,
                LightAttack1HitOpenNormalized = 0.22f,
                LightAttack1HitCloseNormalized = 0.45f,
                LightAttack1EndNormalized = 0.98f,

                LightAttack2InputOpenNormalized = 0.35f,
                LightAttack2InputCloseNormalized = 0.9f,
                LightAttack2HitOpenNormalized = 0.25f,
                LightAttack2HitCloseNormalized = 0.5f,
                LightAttack2EndNormalized = 0.98f,

                LightAttack3InputOpenNormalized = 0.35f,
                LightAttack3InputCloseNormalized = 0.9f,
                LightAttack3HitOpenNormalized = 0.3f,
                LightAttack3HitCloseNormalized = 0.56f,
                LightAttack3EndNormalized = 0.98f,

                HeavyAttack1InputOpenNormalized = 0.4f,
                HeavyAttack1InputCloseNormalized = 0.92f,
                HeavyAttack1HitOpenNormalized = 0.35f,
                HeavyAttack1HitCloseNormalized = 0.67f,
                HeavyAttack1EndNormalized = 0.99f,

                HeavyAttack2InputOpenNormalized = 0.4f,
                HeavyAttack2InputCloseNormalized = 0.92f,
                HeavyAttack2HitOpenNormalized = 0.38f,
                HeavyAttack2HitCloseNormalized = 0.72f,
                HeavyAttack2EndNormalized = 0.99f,

                GuardLightAttack1InputOpenNormalized = 0.28f,
                GuardLightAttack1InputCloseNormalized = 0.85f,
                GuardLightAttack1HitOpenNormalized = 0.18f,
                GuardLightAttack1HitCloseNormalized = 0.42f,
                GuardLightAttack1EndNormalized = 0.95f,

                GuardLightAttack2InputOpenNormalized = 0.28f,
                GuardLightAttack2InputCloseNormalized = 0.85f,
                GuardLightAttack2HitOpenNormalized = 0.2f,
                GuardLightAttack2HitCloseNormalized = 0.48f,
                GuardLightAttack2EndNormalized = 0.95f,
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
