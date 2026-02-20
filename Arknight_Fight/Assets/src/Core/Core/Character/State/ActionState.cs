using Core.Core.StateMachine.Collector;
using Core.Core.StatModifier.Equip.Collector;

namespace Core.Entity.State
{
    public struct ActionState
    {
        public EquipToken weaponId;
        public StateMachineToken actionId;
        public float actionNormalizedTime; //动作播放进度（0~1）
        public ActionPhase phase;          //Windup/Active/Recover 等
        public uint actionEventMask;       //关键事件位（出刀点/命中窗/取消窗等）
    }
    
    public enum ActionPhase
    {
        Windup,
        Active,
        Recover,
    }
}