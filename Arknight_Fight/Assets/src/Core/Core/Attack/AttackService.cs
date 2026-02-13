using Core.Core.Attack.Attack;
using Core.Core.Attack.Event;
using LayerBase.Core.Event;
using LayerBase.DI;
using LayerBase.DI.Options;
using LayerBase.Layers;
using Layers;

namespace Core.Core.Attack
{
    [OwnerLayer(typeof(CoreLayer))]
    public class AttackService : IService,IUpdate
    {
        AttackManager attackManager;
        
        public void ConfigureServices(IServiceCollection services)
        {
            attackManager = new AttackManager(this);
            
            services.AddSingleton<AttackManager>(attackManager);
            
            this.Subscribe<LocalCommend_AttackHitBufferFlush>(OnCommendAttackBufferFlush);
        }
        
        //由动画状态机或其他地方统一调用攻击合批，避免
        private EventHandledState OnCommendAttackBufferFlush(in LocalCommend_AttackHitBufferFlush value)
        {
            attackManager.FlushBatch();
            return EventHandledState.Handled;
        }
        
        public void Update()
        {
            // 默认每帧刷新一次攻击合批
            attackManager.FlushBatch();
        }
    }
}