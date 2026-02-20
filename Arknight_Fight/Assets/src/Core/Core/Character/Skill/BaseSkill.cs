using System;
using System.Collections.Generic;
using Core.Core.Domain;
using Core.Core.StateMachine;
using Core.Net.NetEvent.NetEvent.CharacterStateEvent;
using Tools.WorldState;

namespace Core.Core.Skill
{
    /// <summary>
    /// 天赋也可以订阅StateMachineHook
    /// </summary>
    public abstract class BaseSkill :RequireStateMachineHook, IDisposable,IWorldState<SkillState>
    {
        public IEnumerable<ModifierDefinition> skillModifierDefinitions;
        internal void Init()
        {
            skillModifierDefinitions = BuildDefinition();
            OnInit();
        }
        public void Dispose()
        {
            OnDispose();
        }
        public abstract IEnumerable<ModifierDefinition> BuildDefinition();
        public abstract void ExportState(ref SkillState stateSyncEvent);
        
        /// <summary>
        /// 天赋的状态是给StateMachineHook相关事件调用的，而不是初始化SkillModifierDefinition时使用的。因此要先应用天赋再导入实时状态
        /// </summary>
        /// <param name="stateSyncEvent"></param>
        public abstract void ImportState(in SkillState stateSyncEvent);
    }
}