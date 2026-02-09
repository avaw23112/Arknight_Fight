using System;
using Arch.Tools;
using Core.Core.EventReceiver;
using Core.Core.Manager;
using Core.Core.StateMachine.Collector;
using Core.Core.StateMachine.Equip;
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
        private CharacterStateManager characterStateManager = LayerHub.ResolveInstance<CoreLayer>().GetService<CharacterStateManager>();

        internal CharacterStateMachine CurrentCharacterStateMachine = new EmptyCharacterState();
        internal EquipStateMachine CurrentEquipStateMachine = new EmptyEquipStateMachine();
        
        //--------------------------------状态机可用资源--------------------------------
        public Character Character;
        
        public CharacterEventDelayHandler CharacterAction =
            LayerHub.ResolveInstance<InteractiveLayer>().GetService<CharacterEventDelayHandler>();
        
        public WeaponEventDelayHandler WeaponAction =
            LayerHub.ResolveInstance<InteractiveLayer>().GetService<WeaponEventDelayHandler>();

        /// <summary>
        /// 初始注入状态机,由业务逻辑端调用
        /// </summary>
        /// <param name="character"></param>
        /// <param name="characterStateMachine"></param>
        /// <exception cref="NullReferenceException"></exception>
        public void InitialCharacterState(Character character,CharacterStateMachine characterStateMachine)
        {
            if (characterStateMachine == null) throw new NullReferenceException();
            if(character == null) throw new NullReferenceException();
            this.Character = character;
            this.Character.StateMachineShell = this;
            ChangeState(characterStateMachine);
        }
        
        /// <summary>
        /// 初始化装备状态
        /// </summary>
        /// <param name="equipStateMachine"></param>
        /// <exception cref="NullReferenceException"></exception>
        public void InitialEquipState(EquipStateMachine equipStateMachine)
        {
            if (equipStateMachine == null) throw new NullReferenceException();
            ChangeEquipState(equipStateMachine);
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
        
        public void ChangeState<T,StateInfo>(StateInfo stateInfo,Action<T,StateInfo> stateDataImport)  where T : CharacterStateMachine where StateInfo : struct
        {
            if (Character == null )
            {
                ArchLog.LogError("当前状态机尚未初始化");
                return;
            }
            var stateMachineToken = StateMachineCollector.GetToken<T>();
            characterStateManager.ChangeState<T,StateInfo>(Character,stateMachineToken,stateInfo,stateDataImport);
        }
        
        public void ChangeEquipState(EquipStateMachine equipStateMachine)
        {
            if (Character == null )
            {
                ArchLog.LogError("当前角色尚未初始化");
                return;
            }
            if (equipStateMachine == null)
            {
                ArchLog.LogError("不可转移到空状态");
                return;
            }
            characterStateManager.ChangeEquipState(Character,equipStateMachine);
        }
        
        public void ChangeEquipState<T>() where T : EquipStateMachine
        {
            if (Character == null )
            {
                ArchLog.LogError("当前状态机尚未初始化");
                return;
            }
            var equipStateMachineToken = StateMachineCollector.GetToken<T>();
            characterStateManager.ChangeEquipState(Character,equipStateMachineToken);
        }
        
        public void ChangeEquipState<T,StateInfo>(StateInfo stateInfo,Action<T,StateInfo> stateDataImport) where T : EquipStateMachine where StateInfo : struct
        {
            if (Character == null )
            {
                ArchLog.LogError("当前状态机尚未初始化");
                return;
            }
            var equipStateMachineToken = StateMachineCollector.GetToken<T>();
            characterStateManager.ChangeEquipState<T,StateInfo>(Character,equipStateMachineToken,stateInfo,stateDataImport);
        }

        //状态机Hook
        
        //命中敌人
        
        //InAir
        
        //OnGround
        
        //OnWall
        
        //OnCrouch
        
    }
}
