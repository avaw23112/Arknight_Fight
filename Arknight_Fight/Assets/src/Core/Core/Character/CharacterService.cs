using Core.Core.EventReceiver;
using Core.Core.Manager;
using Core.Entity;
using Core.Net.Event.LocalEvent;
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
        NetPlayerEventReceiver netPlayerEventReceiver;
        CharacterStateManager characterStateManager;
        public void ConfigureServices(IServiceCollection services)
        {
            characterManager = new CharacterManager(this);
            characterStateManager = new CharacterStateManager(characterManager,this);
            localPlayerEventReceiver = new LocalPlayerEventReceiver(characterManager, this);
            netPlayerEventReceiver = new NetPlayerEventReceiver(characterManager, this);
            
            services.AddSingleton(characterManager);
            services.AddSingleton(characterStateManager);
            
            //角色状态同步
            this.Subscribe<LocalCRS_CharacterPositionSyncMessage>(OnServerPositionSyncMessageEvent);
            this.Subscribe<LocalCRS_CharacterQuaternionSyncMessage>(
                OnServerQuaternionSyncMessageEvent);
            this.Subscribe<LocalSRC_CharacterPositionSyncMessage>(OnClientPositionSyncMessageEvent);
            this.Subscribe<LocalSRC_CharacterQuaternionSyncMessage>(OnClientQuaternionSyncMessageEvent);
            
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


        private EventHandledState OnClientQuaternionSyncMessageEvent(in LocalSRC_CharacterQuaternionSyncMessage value)
        {
            if (value.identity.IsValid)
            {
                Character character = characterManager.GetOtherCharacter(value.identity);
                if (character != null)
                {
                    character.SyncQuaternion(value.rotation);
                }
            }

            NET_EVENTBUS.BroadcastExpect(new STC_CharacterQuaternionSyncMessage()
            {
                Identity = value.identity,
                Rotation = value.rotation
            }, value.identity);
            
            return EventHandledState.Handled;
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