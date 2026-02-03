using Arch.Tools;
using Core.Net;
using Core.Net.Event.LocalEvent;
using Core.Net.Event.NetEvent.ClientMessage;
using Core.Net.Event.NetEvent.Commen;
using Core.Net.NetEvent.ClientEvent;
using Core.Net.NetEvent.ServerMessage;
using Core.Net.NetEventBus;
using Cysharp.Threading.Tasks;
using LayerBase.Core.Event;
using LayerBase.DI;
using LayerBase.Layers;
using LayerBase.Tools.Timer;
using Layers;
using Mirror;

namespace Core.Core.Scene
{
    [OwnerLayer(typeof(CoreLayer))]
    public class SceneService : IService
    {
        public SceneManager sceneManager;
        public readonly TimerScheduler TimerScheduler = TimerSchedulers.GetOrCreate(nameof(SceneService));
        private TimerToken _timerToken;
        
        public void ConfigureServices(IServiceCollection services)
        {
            sceneManager = new SceneManager(this);
            
            services.AddSingleton(sceneManager);
            
            this.Subscribe<LocalCommendChangeSceneEvent>(OnServerChangeSceneEvent);
            
            this.Subscribe<LocalManagerSceneChangedEvent>(OnManagerChangedSceneEvent);
            
            this.Subscribe<LocalSRC_ChangedSceneEvent>(OnClientChangedSceneEvent);
            this.Subscribe<LocalCRS_ChangeSceneEvent>(OnCRSChangeSceneEvent);
        }

        private EventHandledState OnClientChangedSceneEvent(in LocalSRC_ChangedSceneEvent value)
        {
            if (!NetworkServer.active)
            {
                return EventHandledState.Handled;
            }
            
            var clientStateTracer = this.GetService<ClientStateTracer>();
            
            clientStateTracer.SetState(value.token,value,((LocalSRC_ChangedSceneEvent value, ref ClientState state) =>
            {
                state.CurrentSceneName = value.SceneName;
            } ));
            
            // 检查所有客户端是否已经完成场景切换
            if (clientStateTracer.CheckAllState(value.SceneName,
                    (token,sceneName,state) => 
                        state.ClientStateType == ClientStateType.Connected &&
                        state.CurrentSceneName == sceneName
                ))
            {
                OnReceiveAllClientSceneChanged();
            }
            
            return EventHandledState.Handled;
        }
        
        /// <summary>
        /// 当所有客户端完成场景切换
        /// </summary>
        private void OnReceiveAllClientSceneChanged()
        {
            if (!NetworkServer.active)
            {
                return ;
            }
            
            var clientStateTracer = this.GetService<ClientStateTracer>();

            foreach (var connections in NetworkServer.connections.Values)
            {
                var netToken = new NetworkIdentifyToken(connections);
                
                //向连接正常的客户端发送场景切换完毕通知
                if (clientStateTracer.CheckState(netToken,
                        (state) => state.ClientStateType == ClientStateType.Connected))
                {
                    NetworkServer.SetClientReady(connections);
                    NET_EVENTBUS.SendToClient(connections,new STC_ChangedSceneMessage());
                }
            }
            
            //Host自己也发送场景切换完毕通知
            this.Post(new LocalCRS_ChangedSceneEvent());
            
            //取消定时器任务
            if(_timerToken.IsValid)
                TimerScheduler.Cancel(_timerToken);
        }

        /// <summary>
        /// 客户端/服务端完成场景转换
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private EventHandledState OnManagerChangedSceneEvent(in LocalManagerSceneChangedEvent value)
        {
            if (NET_EVENTBUS.IsClient)
            {
                //发送场景切换完毕通知
                NET_EVENTBUS.SendToServer(new CTS_ChangedSceneMessage
                {
                    sceneName = sceneManager.CurrentScene,
                    flag = NetworkFlag.Success,
                    message = ""
                });
            }
            else
            {
                //如果服务端已经将场景加载完毕,启动定时任务
                //如果30秒内没有接收到全部客户端的场景加载完毕请求,则当作异常处理
                _timerToken = TimerScheduler.RegisterAfter(10f, OnReceiveAllClientSceneChanged);
            }
            
            //处理,且允许传播至其他层
            return EventHandledState.HandledAndContinue;
        }


        /// <summary>
        /// Client Receive Server：场景切换开始事件
        /// </summary>
        /// <param name="value"></param>
        private EventHandledState OnCRSChangeSceneEvent(in LocalCRS_ChangeSceneEvent value)
        {
            if (string.IsNullOrEmpty(value.newSceneName))
            {
                ArchLog.LogError($"不可能的场景名称{value.newSceneName}");
                return EventHandledState.Handled;
            }
            
            if (value.newSceneName == sceneManager.CurrentScene)
            {
                ArchLog.LogWarning($"不能切换到当前场景：{value.newSceneName}");
                return EventHandledState.Handled;
            }
            
            sceneManager.ChangeScene(value.newSceneName).Forget();
            
            return EventHandledState.HandledAndContinue;
        }

        /// <summary>
        /// 本地场景切换事件.
        /// 若当前是服务器，则通知所有客户端进行场景切换
        /// 若当前是客户端，则直接忽略
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private EventHandledState OnServerChangeSceneEvent(in LocalCommendChangeSceneEvent value)
        {
            if (!NetworkServer.active)
            {
                return EventHandledState.HandledAndContinue;
            }

            NetworkServer.SetAllClientsNotReady();
            
            //广播给其他客户端
            NET_EVENTBUS.Broadcast<STC_ChangeSceneMessage>(new STC_ChangeSceneMessage());
                
            //发送场景切换事件
            this.Post(new LocalCRS_ChangeSceneEvent()
            {
                newSceneName = value.newSceneName
            });

            return EventHandledState.HandledAndContinue;
        }
    }
}
