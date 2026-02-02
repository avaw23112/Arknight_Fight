using System;
using System.Collections.Generic;
using Arch.Tools;
using Core.Net;
using Core.Net.NetEvent.ServerEvent;
using LayerBase.Core.Event;
using LayerBase.DI;

namespace Core.Core.Scene
{
    public enum ClientStateType
    {
        Connected = 0,
        NeedReconnected,
        Disconnect,
        Connecting,
    }
    public struct ClientState
    {
       public string CurrentSceneName;
       public ClientStateType ClientStateType;
    }

    public  delegate void SetStateDelegate<T>(T value,ref ClientState state);
    
    /// <summary>
    /// 只存在于服务端的客户端状态追踪器
    /// </summary>
    public class ClientStateTracer
    {
        public IService layerContainer;
        Dictionary<NetworkIdentifyToken,ClientState> syncTokens = new Dictionary<NetworkIdentifyToken, ClientState>();
        
        public ClientStateTracer(IService layerContainer)
        {
            this.layerContainer = layerContainer;
            
            layerContainer.Subscribe<LocalSRC_AcceptConnectEvent>(OnSRC_ClientConnected);
            layerContainer.Subscribe<LocalSRC_LoseConnectEvent>(OnSRC_ClientDisconnected);
        }

        private EventHandledState OnSRC_ClientDisconnected(in LocalSRC_LoseConnectEvent value)
        {
            NetworkIdentifyToken id = new NetworkIdentifyToken(value.conn);
            if (!syncTokens.ContainsKey(id))
            {
                return EventHandledState.HandledAndContinue;
            }
            SetState(id,new ClientState());
            return EventHandledState.HandledAndContinue;
        }

        private EventHandledState OnSRC_ClientConnected(in LocalSRC_AcceptConnectEvent value)
        {
            NetworkIdentifyToken id = new NetworkIdentifyToken(value.conn);
            SetState(id, ClientStateType.Disconnect,
                ((ClientStateType type, ref ClientState state) => state.ClientStateType = type));
            return EventHandledState.HandledAndContinue;
        }

        public void SetState(in NetworkIdentifyToken token,in ClientState state)
        {
            if (!syncTokens.ContainsKey(token))
            {
                syncTokens.Add(token, state);
                return;
            }
            syncTokens[token] = state;
        }
        public void SetState<T>(in NetworkIdentifyToken token,T value,SetStateDelegate<T> state)
        {
            if (!syncTokens.TryGetValue(token,out var curState))
            {
                return;
            }
            state(value,ref curState);
            syncTokens[token] = curState;
        }
        
        public void Remove(in NetworkIdentifyToken token)
        {
            syncTokens.Remove(token);
        }
        
        public bool CheckState(in NetworkIdentifyToken token, Func<ClientState, bool> checker)
        {
            if (!syncTokens.TryGetValue(token, out var state))
            {
                ArchLog.LogError($"无此 token:{token}的追踪记录");
                return false;
            }
            return checker(state);
        }
        public bool CheckAllState<T>(T value,Func<NetworkIdentifyToken,T,ClientState,bool> checker)
        {
            foreach (var pair in syncTokens)
            {
                if (!checker(pair.Key,value, pair.Value))
                {
                    return false;
                }
            }
            return true;
        }
        
        public bool CheckAllState(Func<NetworkIdentifyToken,ClientState,bool> checker)
        {
            foreach (var pair in syncTokens)
            {
                if (!checker(pair.Key, pair.Value))
                {
                    return false;
                }
            }
            return true;
        }
        
     

        public void Reset()
        {
            syncTokens.Clear();
        }
    }
}