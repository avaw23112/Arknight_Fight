using System;
using Core.InputSystem;
using LayerBase.LayerHub;
using Layers;

namespace Core.Core.StateMachine.Combat
{
    public abstract class CombatBlockStateMachineBase : CombatPrepareStateMachineBase
    {
        protected abstract void OnBlockReleased();
        protected abstract void OnBlockStarted();
        protected abstract void OnBlockFinished();
        protected abstract void OnBlockTick(float normalizedTime, float deltaTime);
        
        protected override void OnPrepareEnter()
        {
            OnBlockStarted();
        }

        protected override void OnPrepareTick(float normalizedTime, float deltaTime)
        {
            OnBlockTick(normalizedTime, deltaTime);
            //避免在中间过程切换状态后仍继续进行
            if(Shell == null) return;
            if (!Shell.WeaponAction.OnPlayerBlockingOrAim.TryTake(out _))
            {
                OnBlockReleased();
            }
        }

        protected override void OnPrepareFinished()
        {
            OnBlockFinished();
        }
    }
}
