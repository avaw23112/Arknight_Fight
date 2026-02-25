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
    public class TurnInPlaceManager : IUpdate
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

            var character = characterManager.GetOtherCharacter(evt.CharacterToken);
            DriveCharacter(character, in evt.ViewState);
            return LayerBase.Core.Event.EventHandledState.Handled;
        }
        
        public void Update()
        {
            if (!EnsureCharacterManager())
            {
                return;
            }
            //TODO:测试
            var localCharacter = characterManager.LocalCharacter;
            if (localCharacter != null)
            {
                DriveCharacter(localCharacter, in localCharacter.ViewState);
            }
            foreach (var evt in characterManager.OtherCharacters)
            {
                DriveCharacter(evt, in evt.ViewState);
            }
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

        private void DriveCharacter(Character character, in ViewState view)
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

            driver.ApplyViewState(in view, character, Time.deltaTime);
        }

      
    }
}
