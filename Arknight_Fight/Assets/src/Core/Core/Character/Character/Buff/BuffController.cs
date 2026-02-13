using System.Collections.Generic;
using Arch.Tools;
using Arch.Tools.Pool;
using Core.Core.StateMachine.StateMachineShell;
using Core.Core.StatModifier.Buff.Collector;
using Core.Net.NetEvent.NetEvent.CharacterStateEvent;
using Tools.WorldState;

namespace Core.Core.StatModifier.Buff
{
    /// <summary>
    /// 角色Buff 管理器：维护实例列表、互斥叠层规则，并将修饰器注入到各 Context
    /// </summary>
    public class BuffController : IWorldState<CharactersCurrentState>
    {
        List<BaseBuff> buffs = new List<BaseBuff>();
        StateMachineShell StateMachine;
        
        public IEnumerable<BaseBuff> Buffs => buffs;
        
        public BuffController(StateMachineShell stateMachine)
        {
            StateMachine = stateMachine;
        }
        
        public void ApplyBuff(BaseBuff buff)
        {
            if (buff == null)
            {
                ArchLog.LogDebug("无效Buff");
                return;
            }
            if (buffs.Contains(buff))
            {
                buff.AddRepeated();
                return;
            }

            buff.StateMachineShell = StateMachine;
            buffs.Add(buff);
            buff.Init();
        }
        public void RemoveBuff(BaseBuff buff)
        {
            buffs.Remove(buff);
            buff.Dispose();
        }
        public void Update(float deltaTime)
        {
            List<BaseBuff> toRemove = ListPool<BaseBuff>.Get();
            for (int i = 0; i < buffs.Count; i++)
            {
                if (!buffs[i].Validate())
                {
                    toRemove.Add(buffs[i]);
                }
            }
            for (int i = 0; i < toRemove.Count; i++)
            {
                RemoveBuff(toRemove[i]);
            }
            ListPool<BaseBuff>.Release(toRemove);
            
            for (int i = 0; i < buffs.Count; i++)
            {
                buffs[i].Tick(deltaTime);
            }
        }
        
        public void ExportState(ref CharactersCurrentState stateSyncEvent)
        {
            var buffStates = new List<BuffState>();
            for (int i = 0; i < buffs.Count; i++)
            {
                buffStates.Add(new BuffState
                {
                    token = BuffCollector.GetToken(buffs[i].GetType()),
                    tickedTime = buffs[i].TickedTime
                });
            }
            stateSyncEvent.buffs = buffStates;
        }

        public void ImportState(in CharactersCurrentState stateSyncEvent)
        {
            for (int i = 0; i < stateSyncEvent.buffs.Count; i++)
            {
                var buffstate = stateSyncEvent.buffs[i];
                var buff = BuffCollector.TryGetInstance(buffstate.token,out var baseBuff);
                if (baseBuff == null)
                {
                    ArchLog.LogError($"无法获取Buff:{buffstate.token}");
                    continue;
                }
                //先应用再导入状态
                ApplyBuff(baseBuff);
                baseBuff.ImportState(in buffstate);
            }
        }
    }
}





