using System.Collections.Generic;
using Arch.Tools;
using Core.Core.Domain;
using Core.Core.StateMachine.StateMachineShell;
using Core.Core.StatModifier.Equip.Collector;
using Core.Net.NetEvent.NetEvent.CharacterStateEvent;
using Tools.WorldState;

namespace Core.Core.Equip
{
    public class EquipController:RequireContextProxy, IWorldState<CharactersCurrentState>
    {
        StateMachineShell StateMachineShell;
        private readonly List<BaseEquip> equips = new List<BaseEquip>();
        public IEnumerable<BaseEquip> Equips => equips;
        public BaseEquip CurrentEquip => equips.Count > 0 ? equips[0] : null;
        public EquipController(StateMachineShell stateMachineShell)
        {
            StateMachineShell = stateMachineShell;
        }
        
        public void ApplyEquip(BaseEquip equip)
        {
            equip.StateMachineShell = StateMachineShell;
            equip.Init();
            foreach (var modifierDefinition in equip.equipModifierDefinitions)
            {
                if (contextProxies.TryGetValue(modifierDefinition.ContextStatType, out var proxy))
                {
                    proxy.AddModifier(modifierDefinition.StatModifier);
                }
            }
            equips.Add(equip);
        }

        public void RemoveEquip(BaseEquip equip)
        {
            equip.Dispose();
            equips.Remove(equip);
            foreach (var modifierDefinition in equip.equipModifierDefinitions)
            {
                if (contextProxies.TryGetValue(modifierDefinition.ContextStatType, out var proxy))
                {
                    proxy.RemoveModifier(modifierDefinition.StatModifier);
                }
            }
        }
        public void ExportState(ref CharactersCurrentState stateSyncEvent)
        {
            //只需导出BaseSkill，不需要管理ContextProxy，因为角色生成时会自动绑定
            var states = new List<EquipState>();
            foreach (var baseEquip in equips)
            {
                states.Add(new EquipState
                {
                    token = EquipCollector.GetToken(baseEquip.GetType())
                });
            }
            stateSyncEvent.equips = states;
        }

        public void ImportState(in CharactersCurrentState stateSyncEvent)
        {
            for (int i = 0; i < stateSyncEvent.equips.Count; i++)
            {
                var equipState = stateSyncEvent.equips[i];
                EquipCollector.TryGetInstance(equipState.token,out var baseEquip);
                if (baseEquip == null)
                {
                    ArchLog.LogError($"无法获取技能:{equipState.token}");
                    continue;
                }
                ApplyEquip(baseEquip);
                baseEquip.ImportState(equipState);
            }
        }
    }
}