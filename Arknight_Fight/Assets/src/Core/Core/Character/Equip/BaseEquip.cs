using System;
using System.Collections.Generic;
using Arch.Tools;
using Core.Core.Domain;
using Core.Core.Equip.Context;
using Core.Core.StateMachine;
using Core.Core.StatModifier.Context;
using Core.Graph.Camera.Mono;
using Core.Net.NetEvent.NetEvent.CharacterStateEvent;
using Tools.WorldState;
using UnityEngine;

namespace Core.Core.Equip
{
    public abstract class BaseEquip :RequireStateMachineHook, IDisposable,IWorldState<EquipState>
    {
        public IEnumerable<ModifierDefinition> equipModifierDefinitions;
        public Context<BaseEquipState> BaseEquipState;
        public GameObject gameObject;
        internal void Init()
        {
            if (BaseEquipState == null)
            {
                BaseEquipState = new Context<BaseEquipState>(default);
            }

            equipModifierDefinitions = BuildDefinition();
            OnInit();
        }

        public void Wear(Vector3 offset = new Vector3())
        {
            var chracterGO = StateMachineShell.Character.gameObject;
            if (chracterGO == null)
            {
                ArchLog.LogError("角色模型尚未初始化");
                return;
            }
            
            var handlerCollector = chracterGO.GetComponent<HandlerSocketCollector>();
            if (handlerCollector == null)
            {
                ArchLog.LogError("角色模型未有抓握点");
                return;
            }
            
            gameObject.transform.SetParent(handlerCollector.HandlerSocket);
            gameObject.transform.localPosition = Vector3.zero + offset;
            gameObject.transform.localRotation = Quaternion.identity;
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
