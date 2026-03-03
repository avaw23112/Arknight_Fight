using Core.Core.Manager;
using Core.Entity;
using Core.Entity.State;
using LayerBase.DI;
using LayerBase.DI.Options;
using LayerBase.LayerHub;
using Layers;
using UnityEngine;
using Core.Graph.Camera.Mono;

namespace Core.Graph.Camera
{
    /// <summary>
    /// 非本地角色的转身展示桥接：把 ViewState 传给 TurnInPlaceDriver。
    /// </summary>
    public class TurnInPlaceManager
    {
        private CharacterManager characterManager;

        public TurnInPlaceManager(IService layerContainer = null)
        {
            if (layerContainer != null)
            {
                layerContainer.Subscribe<LocalCommend_TurnInPlaceEvent>(OnTurnEvent);
            }
        }

        private LayerBase.Core.Event.EventHandledState OnTurnEvent(in LocalCommend_TurnInPlaceEvent evt)
        {
            if (!EnsureCharacterManager())
            {
                return LayerBase.Core.Event.EventHandledState.Handled;
            }
            var character = characterManager.LocalCharacter.Identify == evt.CharacterToken 
                ? characterManager.LocalCharacter : characterManager.GetOtherCharacter(evt.CharacterToken);
            DriveCharacter(character, in evt.ViewState,evt.isIdle);
            return LayerBase.Core.Event.EventHandledState.Handled;
        }
 
        private bool EnsureCharacterManager()
        {
            if (characterManager != null)
            {
                return true;
            }

            var core = LayerHub.ResolveInstance<CoreLayer>();
            characterManager = core?.GetService<CharacterManager>();
            return characterManager != null;
        }

        private void DriveCharacter(Character character, in ViewState view,bool IsIdle = false)
        {
            if (character == null || character.gameObject == null)
            {
                return;
            }

            var driver = character.gameObject.GetComponentInChildren<TurnInPlaceDriver>();
            if (driver == null)
            {
                return; // 远端未挂载，跳过
            }

            driver.ApplyViewState(in view, character, Time.deltaTime,IsIdle);
        }
    }
}
