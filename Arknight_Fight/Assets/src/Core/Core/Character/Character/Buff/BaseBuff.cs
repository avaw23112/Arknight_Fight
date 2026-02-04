using System;
using Core.Core.StateMachine;
using Core.Core.StateMachine.StateMachineShell;
using Core.Net.NetEvent.NetEvent.CharacterStateEvent;
using Tools.WorldState;

namespace Core.Core.StatModifier.Buff
{
    public abstract class BaseBuff : RequireStateMachineHook,IWorldState<BuffState>,IDisposable
    {
        public abstract float DurationTime  { get; }
        public abstract bool isTimeLimitedType { get; }
        
        public bool isRemoved = false;
        public bool isArrivedTimeLimit = false;
        public float TickedTime;
        
        /// <summary>
        /// 给子类自定义的有效验证
        /// </summary>
        /// <returns></returns>
        protected abstract bool IsValid();
        
        /// <summary>
        /// 当添加了重复的Buff 
        /// </summary>
        protected abstract void OnAddRepeated();
        
        /// <summary>
        /// 导出当前buff状态
        /// </summary>
        /// <param name="stateSyncEvent"></param>
        
        public abstract void ExportState(ref BuffState stateSyncEvent);
        
        /// <summary>
        /// 初始化当前buff状态
        /// </summary>
        /// <param name="stateSyncEvent"></param>

        public abstract void ImportState(in BuffState stateSyncEvent);
        

        public bool Validate()
        {
            if (isTimeLimitedType)
            {
                return !isArrivedTimeLimit && IsValid();
            }
            return IsValid();
        }
        
        public void Tick(float deltaTime)
        {
            if (isTimeLimitedType)
            {
                TickedTime += deltaTime;
                if (TickedTime >= DurationTime)
                {
                    isArrivedTimeLimit = true;
                }
            }
        }

        public void Init()
        {
            isRemoved = false;
            TickedTime = 0;
            isArrivedTimeLimit = false;
            OnInit();
        }

        public void AddRepeated()
        {
            if (isTimeLimitedType)
            {
                TickedTime = 0;
                isArrivedTimeLimit = false;
                isRemoved = false;
            }
            OnAddRepeated();
        }
        
        public void Dispose()
        {
            OnDispose();
            isRemoved = true;
        }
    }
}