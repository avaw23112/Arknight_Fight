using System.Collections.Generic;
using Arch.Resource;
using Arch.Tools;
using Assets.HotFix.Test.CharacterTest.Character;
using Assets.HotFix.Test.CharacterTest.StateMachine.Character;
using Core.Core.Domain;
using Core.Core.Equip;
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