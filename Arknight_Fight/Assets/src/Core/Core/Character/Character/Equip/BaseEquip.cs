using System;
using System.Collections.Generic;
using Core.Core.Domain;
using Core.Core.StateMachine;
using Core.Net.NetEvent.NetEvent.CharacterStateEvent;
using Tools.WorldState;

namespace Core.Core.Equip
{
    public abstract class BaseEquip :RequireStateMachineHook, IDisposable,IWorldState<EquipState>
    {
        public IEnumerable<ModifierDefinition> equipModifierDefinitions;
        internal void Init()
        {
            equipModifierDefinitions = BuildDefinition();
            OnInit();
        }
        public void Dispose()
        {
            OnDispose();
        }
        public abstract IEnumerable<ModifierDefinition> BuildDefinition();
        public abstract void ExportState(ref EquipState stateSyncEvent);
        /// <summary>
        /// 天赋的状态是给StateMachineHook相关事件调用的，而不是初始化SkillModifierDefinition时使用的。因此要先应用天赋再导入实时状态
        /// </summary>
        /// <param name="stateSyncEvent"></param>
        public abstract void ImportState(in EquipState stateSyncEvent);
    }
}