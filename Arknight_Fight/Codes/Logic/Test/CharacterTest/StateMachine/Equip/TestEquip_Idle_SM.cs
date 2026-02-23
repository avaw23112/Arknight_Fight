using Arch.Tools;
using Assets.HotFix.Test.CharacterTest.Character;
using Core.Core.StateMachine.Equip;
using Core.Core.Tool;
using Core.Graph.Animation;

namespace Assets.HotFix.Test.CharacterTest.StateMachine.Equip
{
    [StateMachine]
    public class TestEquip_Idle_SM : EquipStateMachine
    {
        public override void OnUpdate_Local()
        {
        }

        public override void OnUpdate_Net()
        {
        }

        public override void OnEnter_Local()
        {
            //Shell.Character.AnimationController.LoopClip(1, new ClipHandle()
            //{
            //    key = "FPP_Longs_Idle_Anim"
            //});
        }

        public override void OnEnter_Net()
        {
        }

        public override void OnExit_Local()
        {
        }

        public override void OnExit_Net()
        {
        }
    }
}