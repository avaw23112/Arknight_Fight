using System.Collections.Generic;
using Arch.Tools;
using Assets.HotFix.Test.CharacterTest.Character;
using Assets.HotFix.Test.CharacterTest.Equip;
using Attributes;
using Core.Core.Collector;
using Core.Core.Event;
using Core.Core.StatModifier.Equip.Collector;
using Core.InputSystem.Event.Commend;
using Core.InputSystem.Event.InteractLayerEvent;
using Core.Net;
using Events;
using Test;
using Tools;
using UnityEngine;

namespace Assets.HotFix.Test.CharacterTest
{
    public class CharacterControllerTest : Event<AfterGameStart>
    {
        public override void Run(AfterGameStart value)
        {
            Manager.Scene.ChangeScene("RangeScene");

            List<EquipToken> equipTokens = new List<EquipToken>();
            equipTokens.Add(EquipCollector.GetToken<TestEquip>());
            
            Layer.InteractiveLayer.Drop(new LocalCommend_SwitchInputSystemEvent()
            {
                inputSystemType = InputSystemType.Player
            });
            
            Layer.CoreLayer.Drop(new LocalCommend_CreateCharacter()
            {
                characterToken = CharacterCollector.GetToken<TestCharacter>(),
                equipTokens = equipTokens,
                isLocalCharacter = true,
                position = Vector3.zero,
                rotation = Quaternion.identity,
                identifyToken = NetworkIdentifyToken.None,
                reason = "测试角色"
            });
            
            ArchLog.LogDebug("AfterGameStart");
        }
    }
}