using Core.Core.Entity.Control;
using Core.Core.EventReceiver;
using Core.Core.Manager;
using Core.Entity;
using Core.Graph.Camera;
using Core.Net.Event.LocalEvent.Server;
using Core.Net.NetEvent.ClientEvent;
using Core.Net.NetEvent.ServerEvent;
using Core.Net.NetEvent.ServerMessage;
using Core.Net.NetEventBus;
using LayerBase.Core.Event;
using LayerBase.DI;
using LayerBase.DI.Options;
using LayerBase.Layers;
using Layers;

namespace Core.Core
{
    [OwnerLayer(typeof(CoreLayer))]
    public class CharacterService : IService,IUpdate
    {
        CharacterManager characterManager;
        LocalPlayerEventReceiver localPlayerEventReceiver; 
        CharacterStateManager characterStateManager;
        ViewStateManager viewStateManager;
        
        public void ConfigureServices(IServiceCollection services)
        {
            characterManager = new CharacterManager(this);
            characterStateManager = new CharacterStateManager(characterManager,this);
            localPlayerEventReceiver = new LocalPlayerEventReceiver(characterManager, this,services);
            viewStateManager = new ViewStateManager(this);
            
            services.AddSingleton(characterManager);
            services.AddSingleton(characterStateManager);
            services.AddSingleton(viewStateManager);
            
            //角色状态同步
            this.Subscribe<LocalCRS_CharacterPositionSyncMessage>(OnServerPositionSyncMessageEvent);
            this.Subscribe<LocalCRS_CharacterQuaternionSyncMessage>(
                OnServerQuaternionSyncMessageEvent);
            this.Subscribe<LocalSRC_CharacterPositionSyncMessage>(OnClientPositionSyncMessageEvent);
            this.Subscribe<LocalSRC_ViewStateSyncMessage>(OnClientViewStateSyncMessageEvent);
            this.Subscribe<LocalCRS_ViewStateSyncMessage>(OnServerViewStateSyncMessageEvent);
            
            //角色连接和断连
            this.Subscribe<LocalCRS_DisconnectedEvent>(OnServerDisconnectEvent);
            this.Subscribe<LocalCRS_ConnectedEvent>(OnServerConnectEvent);
            this.Subscribe<LocalCRS_ErrorEvent>(OnServerErrorEvent);
            this.Subscribe<LocalSRC_AcceptConnectEvent>(OnClientConnect);
            this.Subscribe<LocalSRC_AcceptErrorEvent>(OnClientErrorEvent);
            this.Subscribe<LocalSRC_LoseConnectEvent>(OnClientDisConnect);
        }
        
        public void Update()
        {
            characterManager.Update();
            viewStateManager.Update();
        }
        
        private EventHandledState OnClientDisConnect(in LocalSRC_LoseConnectEvent value)
        {
             return EventHandledState.HandledAndContinue;
        }

        private EventHandledState OnClientErrorEvent(in LocalSRC_AcceptErrorEvent value)
        {
             return EventHandledState.HandledAndContinue;
        }

        private EventHandledState OnServerErrorEvent(in LocalCRS_ErrorEvent value)
        {
             return EventHandledState.HandledAndContinue;
        }

        private EventHandledState OnClientConnect(in LocalSRC_AcceptConnectEvent value)
        {
             return EventHandledState.HandledAndContinue;
        }

        private EventHandledState OnServerConnectEvent(in LocalCRS_ConnectedEvent value)
        {
             return EventHandledState.HandledAndContinue;
        }

        private EventHandledState OnServerDisconnectEvent(in LocalCRS_DisconnectedEvent value)
        {
            return EventHandledState.HandledAndContinue;
        }

        private EventHandledState OnClientPositionSyncMessageEvent(in LocalSRC_CharacterPositionSyncMessage value)
        {
            if (value.identity.IsValid)
            {
                Character character = characterManager.GetOtherCharacter(value.identity);
                if (character != null)
                {
                    character.SyncPosition(value.position);
                }
            }
            
            NET_EVENTBUS.BroadcastExpect(new STC_CharacterPositionSyncMessage()
            {
                Identity = value.identity,
                Position = value.position
            }, value.identity);

            return EventHandledState.Handled;
        }

        private EventHandledState OnClientViewStateSyncMessageEvent(in LocalSRC_ViewStateSyncMessage value)
        {
            if (!value.identity.IsValid)
            {
                return EventHandledState.HandledAndContinue;
            }

            var character = characterManager.GetOtherCharacter(value.identity);
            if (character != null)
            {
                this.PostBubble(new LocalCommend_ViewStateUpdatedEvent()
                {
                    ViewState = value.viewState,
                    CharacterToken = value.identity,
                    IsLocalPlayer = false
                });
            }

            NET_EVENTBUS.BroadcastExpect(new STC_CharacterViewStateSyncMessage
            {
                Identity = value.identity,
                viewState = value.viewState
            }, value.identity);

            return EventHandledState.Handled;
        }

        private EventHandledState OnServerViewStateSyncMessageEvent(in LocalCRS_ViewStateSyncMessage value)
        {
            if (!value.identifyToken.IsValid)
            {
                return EventHandledState.HandledAndContinue;
            }

            var character = characterManager.GetOtherCharacter(value.identifyToken);
            if (character != null)
            {
                character.ViewState = value.viewState;
            }

            // 下发到视图层驱动显示
            this.Bubble(new LocalCommend_ViewStateUpdatedEvent
            {
                CharacterToken = value.identifyToken,
                ViewState = value.viewState,
                IsLocalPlayer = false
            });

            return EventHandledState.Handled;
        }

        private EventHandledState OnServerQuaternionSyncMessageEvent(in LocalCRS_CharacterQuaternionSyncMessage value)
        {
            if (value.identifyToken.IsValid)
            {
                Character character = characterManager.GetOtherCharacter(value.identifyToken);
                if (character != null)
                {
                    character.SyncQuaternion(value.quaternion);
                }
            }

            return EventHandledState.Handled;
        }

        private EventHandledState OnServerPositionSyncMessageEvent(in LocalCRS_CharacterPositionSyncMessage value)
        {
            if (value.identifyToken.IsValid)
            {
                Character character = characterManager.GetOtherCharacter(value.identifyToken);
                if (character != null)
                {
                    character.SyncPosition(value.position);
                }
            }
            return EventHandledState.Handled;
        }
   
    }
}
