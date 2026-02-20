using Core.Core.Tool;
using UnityEngine.Scripting;

namespace Core.Core.StateMachine.Equip
{
    [StateMachine]
    [Preserve]
    public class EmptyEquipStateMachine : EquipStateMachine
    {
        public override void OnUpdate_Local()
        {
            
        }

        public override void OnUpdate_Net()
        {
        }

        public override void OnEnter_Local()
        {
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