using System;
using Arch.Tools;
using Core.Core.Manager;
using Core.Core.StateMachine.Collector;
using Core.Entity;
using LayerBase.LayerHub;
using Layers;

namespace Core.Core.StateMachine.StateMachineShell
{
    /// <summary>
    /// 外层状态机包装类型，占位以便后续扩展，不直接管理 Hook。
    /// </summary>
    public class StateMachineShell
    {
        //Shell资源获取
        private CharacterStateManager characterStateManager = LayerHub.ResolveInstance<CoreLayer>().GetService<CharacterStateManager>();
        
        internal CharacterStateMachine CurrentStateMachine = new EmptyCharacterState();
        
        //状态机可用资源
        public Character Character;
        
        //初始注入状态机
        public void Initial(Character character,CharacterStateMachine characterStateMachine)
        {
            if (characterStateMachine == null) throw new NullReferenceException();
            if(character == null) throw new NullReferenceException();
            this.Character = character;
            ChangeState(characterStateMachine);
        }
        
        //状态机事件
        public void ChangeState(CharacterStateMachine stateMachine)
        {
            if (Character == null )
            {
                ArchLog.LogError("当前状态机尚未初始化");
                return;
            }
            if (stateMachine == null)
            {
                ArchLog.LogError("不可转移到空状态");
                return;
            }
            characterStateManager.ChangeState(Character,stateMachine);
        }
        
        public void ChangeState<T>()  where T : CharacterStateMachine
        {
            if (Character == null )
            {
                ArchLog.LogError("当前状态机尚未初始化");
                return;
            }
            var stateMachineToken = StateMachineCollector.GetToken<T>();
            characterStateManager.ChangeState(Character,stateMachineToken);
        }

        //状态机Hook
        
        //命中敌人
        
        //InAir
        
        //OnGround
        
        //OnWall
        
        //OnCrouch
        
    }
}
