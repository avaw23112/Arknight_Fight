using System.Collections.Generic;
using Arch.Tools;
using Core.Core.Domain;
using Core.Core.StateMachine.StateMachineShell;
using Core.Core.StatModifier.Skill.Collector;
using Core.Net.NetEvent.NetEvent.CharacterStateEvent;
using Tools.WorldState;

namespace Core.Core.Skill
{
    public class SkillController : RequireContextProxy,IWorldState<CharactersCurrentState>
    {
        StateMachineShell StateMachineShell;
        private readonly List<BaseSkill> skills = new List<BaseSkill>();

        public IEnumerable<BaseSkill> Skills => skills;
        public SkillController(StateMachineShell stateMachineShell)
        {
            StateMachineShell = stateMachineShell;
        }
        public void ApplySkill(BaseSkill skill)
        {
            skill.StateMachineShell = StateMachineShell;
            skill.Init();
            foreach (var skillModifierDefinition in skill.skillModifierDefinitions)
            {
                if (contextProxies.TryGetValue(skillModifierDefinition.ContextStatType, out var proxy))
                {
                    proxy.AddModifier(skillModifierDefinition.StatModifier);
                }
            }
            skills.Add(skill);
        }

        public void RemoveSkill(BaseSkill skill)
        {
            skill.Dispose();
            skills.Remove(skill);
            foreach (var skillModifierDefinition in skill.skillModifierDefinitions)
            {
                if (contextProxies.TryGetValue(skillModifierDefinition.ContextStatType, out var proxy))
                {
                    proxy.RemoveModifier(skillModifierDefinition.StatModifier);
                }
            }
        }
        public void ExportState(ref CharactersCurrentState stateSyncEvent)
        {
            //只需导出BaseSkill，不需要管理ContextProxy，因为角色生成时会自动绑定
            var skillStates = new List<SkillState>();
            foreach (var baseSkill in skills)
            {
                skillStates.Add(new SkillState
                {
                    token = SkillCollector.GetToken(baseSkill.GetType())
                });
            }
            stateSyncEvent.skills = skillStates;
        }

        public void ImportState(in CharactersCurrentState stateSyncEvent)
        {
            for (int i = 0; i < stateSyncEvent.skills.Count; i++)
            {
                var skillState = stateSyncEvent.skills[i];
                SkillCollector.TryGetInstance(skillState.token,out var baseSkill);
                if (baseSkill == null)
                {
                    ArchLog.LogError($"无法获取技能:{skillState.token}");
                    continue;
                }
                ApplySkill(baseSkill);
                baseSkill.ImportState(in skillState);
            }
        }
    }
}