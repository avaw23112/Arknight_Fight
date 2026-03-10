using System;
using System.Collections.Generic;
using Arch.Tools;
using Core.Core.Collector;
using Core.Core.Event;
using Core.Core.StatModifier.Equip.Collector;
using Core.Core.StatModifier.Skill.Collector;
using Core.Entity;
using Core.Net;
using Core.Net.Event.LocalEvent.Server;
using Core.Net.Event.NetEvent.ClientMessage;
using Core.Net.NetEvent.ClientEvent;
using Core.Net.NetEvent.NetEvent.CharacterStateEvent;
using Core.Net.NetEvent.ServerMessage;
using Core.Net.NetEventBus;
using LayerBase.Async;
using LayerBase.DI;
using LayerBase.DI.Options;
using Tools.WorldState;
using Core.Graph.Camera;
using LayerBase.LayerHub;
using Layers;
using UnityEngine;

namespace Core.Core.Manager
{
    public class CharacterManager:IUpdate,IWorldState<CharactersCurrentState>
    {
        Dictionary<NetworkIdentifyToken, Character> m_otherCharactersDic = new Dictionary<NetworkIdentifyToken, Character>();
        Character m_playerCharacter;
        IService layerContainer;
        
        public CharacterManager(IService  service)
        {
            layerContainer = service;

            //本地命令
            layerContainer.SubscribeAsync<LocalCommend_CreateCharacter>(OnCommendCreateCharacter);
            layerContainer.SubscribeAsync<LocalCommend_DestroyCharacter>(OnCommendDestroyCharacter);
            
            //服务端命令
            layerContainer.SubscribeAsync<LocalCRS_CreateCharacterEvent>(OnServerCreateCharacter);
            layerContainer.SubscribeAsync<LocalCRS_DestroyCharacterEvent>(OnServerDestroyCharacter);
            
            //客户端命令
            layerContainer.SubscribeAsync<LocalSRC_CreateCharacterEvent>(OnClientCreateCharacter);
            layerContainer.SubscribeAsync<LocalSRC_DestroyCharacterEvent>(OnClientDestroyCharacter);
        }

        private async LBTask OnClientDestroyCharacter(LocalSRC_DestroyCharacterEvent value)
        {
            DestroyCharacter(new LocalCommend_DestroyCharacter()
            {
                identifyToken = value.identifyToken
            });

            NET_EVENTBUS.BroadcastExpect(new STC_DestroyCharacterMessage()
            {
                identifyToken = value.identifyToken,
            },value.identifyToken);
        }

        private async LBTask OnClientCreateCharacter(LocalSRC_CreateCharacterEvent value)
        {
            await CreateCharacter(new LocalCommend_CreateCharacter()
            {
                characterToken = value.characterToken,
                equipTokens = value.equipTokens,
                skillTokens = value.skillTokens,
                position = value.position,
                rotation = value.rotation,
                isLocalCharacter = false,
                reason = "创建角色"
            });

            NET_EVENTBUS.BroadcastExpect(new STC_CreateCharacterMessage()
            {
                characterToken = value.characterToken,
                identifyToken = value.identifyToken,
                equipTokens = value.equipTokens,
                equipSlotIndex = value.equipTokensSlotIndex,
                position = value.position,
                rotation = value.rotation,
            }, value.identifyToken);
        }

        private async LBTask OnServerCreateCharacter(LocalCRS_CreateCharacterEvent value)
        {
            await CreateCharacter(new LocalCommend_CreateCharacter()
            {
                characterToken = value.characterToken,
                equipTokens = value.equipTokens,
                skillTokens = value.skillTokens,
                position = value.position,
                rotation = value.rotation,
                isLocalCharacter = false,
                reason = "创建角色"
            });
        }

        private async LBTask OnServerDestroyCharacter(LocalCRS_DestroyCharacterEvent value)
        {
            DestroyCharacter(new LocalCommend_DestroyCharacter()
            {
                identifyToken = value.identifyToken,
                reason = "销毁角色"
            });
        }

        private async LBTask OnCommendDestroyCharacter(LocalCommend_DestroyCharacter value)
        {
            ArchLog.LogDebug($"[CharacterManager][Info][OnCommendDestroyCharacter]：{value.reason}");
            if (DestroyCharacter(value)) return;

            NET_EVENTBUS.SendToServerOrBroadCast(new STC_DestroyCharacterMessage()
            {
                identifyToken = value.identifyToken,
            }, new CTS_DestroyCharacterMessage());
        }


        private async LBTask OnCommendCreateCharacter(LocalCommend_CreateCharacter value)
        {
            ArchLog.LogDebug($"[CharacterManager][Info][OnCommendCreateCharacter]：{value.reason}");
            if (!await CreateCharacter(value)) 
                return;
            
            NET_EVENTBUS.SendToServerOrBroadCast(new STC_CreateCharacterMessage()
            {
                characterToken = value.characterToken,
                identifyToken = value.identifyToken,
                equipTokens = value.equipTokens,
                position = value.position,
                rotation = value.rotation,
            }, new CTS_CreateCharacterMessage()
            {
                characterToken = value.characterToken,
                equipTokens =  value.equipTokens,
                skillTokens = value.skillTokens,
                position = value.position,
                rotation = value.rotation,
            });
        }
        private bool DestroyCharacter(LocalCommend_DestroyCharacter value)
        {
            Character character = GetOtherCharacter(value.identifyToken);
            if (character == null)
            {
                return true;
            }
            if (value.identifyToken == LocalCharacter.Identify)
            {
                RemoveLocalCharacter();
            }
            else
            {
                RemoveOtherCharacter(character);
            }

            return false;
        }

        private async LBTask<bool> CreateCharacter(LocalCommend_CreateCharacter value)
        {
            //无论客户端还是服务器，都必须创建角色
             Character character = await GetCharacterInstance(value.identifyToken,value.characterToken, value.isLocalCharacter);
            if (character == null)
            {
                ArchLog.LogError($"角色Token无效，创建事件失败，创建原因：{value.reason}");
                return true;
            }
            
            //天赋配置
            if (value.skillTokens != null)
            {
                foreach (var skillToken in value.skillTokens)
                {
                    if (SkillCollector.TryGetInstance(skillToken, out var baseSkill))
                    {
                        character.SkillController.ApplySkill(baseSkill);
                    }
                } 
            }
            
            //装备配置
            if (value.equipTokens != null)
            {
                foreach (var equipToken in value.equipTokens)
                {
                    if (EquipCollector.TryGetInstance(equipToken, out var baseEquip))
                    {
                        character.EquipController.ApplyEquip(baseEquip);
                    }
                }
            }
                
            //调整角色创建位置
            character.SyncPosition(value.position);
            character.SyncQuaternion(value.rotation);
            if (!character.gameObject)
            {
                ArchLog.LogError($"角色未初始化资源，创建事件失败，创建原因：{value.reason}");
                return true;
            }
            character.gameObject.transform.position = value.position;
            character.gameObject.transform.rotation = value.rotation;
            
            RegisterCharacterCamera(character);
            
            return false;
        }

        public IEnumerable<Character> OtherCharacters => m_otherCharactersDic.Values;
        public bool IsMarkedLocalCharacter { get; set; } = false;
        public Character LocalCharacter
        {
            get
            {
                if (m_playerCharacter == null)
                {
                    throw new NullReferenceException("本地角色为空，无法使用.");
                }
                return m_playerCharacter;
            }
        }
        
        public Character GetOtherCharacter(NetworkIdentifyToken  token)
        {
            if (token.IsValid)
            {
                throw new Exception("无效的网络角色！");
            }

            if (token == LocalCharacter.Identify)
            {
                ArchLog.LogError("存在循环消息体！");
                return null;
            }

            return m_otherCharactersDic.GetValueOrDefault(token);
        }

        public bool TryGetCharacter(NetworkIdentifyToken token, out Character character)
        {
            character = null;
            if (!token.IsValid)
            {
                return false;
            }

            if (m_playerCharacter != null && m_playerCharacter.Identify == token)
            {
                character = m_playerCharacter;
                return true;
            }

            return m_otherCharactersDic.TryGetValue(token, out character);
        }

        public bool TryGetCharacterEntity(NetworkIdentifyToken token, out Arch.Core.Entity entity)
        {
            entity = Arch.Core.Entity.Null;
            if (!TryGetCharacter(token, out Character character) || character == null)
            {
                return false;
            }

            entity = character.Entity;
            return entity != Arch.Core.Entity.Null;
        }

        public bool TryGetIdentifyByEntity(Arch.Core.Entity entity, out NetworkIdentifyToken identifyToken)
        {
            identifyToken = NetworkIdentifyToken.None;
            if (entity == Arch.Core.Entity.Null)
            {
                return false;
            }

            if (m_playerCharacter != null && m_playerCharacter.Entity == entity)
            {
                identifyToken = m_playerCharacter.Identify;
                return identifyToken.IsValid;
            }

            foreach (var pair in m_otherCharactersDic)
            {
                if (pair.Value != null && pair.Value.Entity == entity)
                {
                    identifyToken = pair.Key;
                    return identifyToken.IsValid;
                }
            }

            return false;
        }

        public void ExportState(ref CharactersCurrentState stateSyncEvent)
        {
        }

        public void ImportState(in CharactersCurrentState stateSyncEvent)
        {
        }
        
        public void Update()
        {
            if (IsMarkedLocalCharacter)
            {
                m_playerCharacter.StateMachineShell.CurrentCharacterStateMachine.OnUpdate_Local();
                m_playerCharacter.StateMachineShell.CurrentEquipStateMachine.OnUpdate_Local();
                m_playerCharacter.UploadingCharacterState();
                m_playerCharacter.BuffController.Update(Time.deltaTime);
            }

            foreach (var m_otherCharacter in m_otherCharactersDic.Values)
            {
                m_otherCharacter.StateMachineShell.CurrentCharacterStateMachine.OnUpdate_Net();
                m_otherCharacter.StateMachineShell.CurrentEquipStateMachine.OnUpdate_Net();
                m_otherCharacter.BuffController.Update(Time.deltaTime);
            }
        }
        
        private async LBTask<Character> GetCharacterInstance(NetworkIdentifyToken identify,CharacterToken characterToken,bool isLocalCharacter) 
        {
            
            if (!CharacterCollector.TryGetInstance(characterToken, out var instance))
            {
                ArchLog.LogError($"无效角色Token {characterToken}");
                return null;
            }
            
            instance.Identify = identify;
            if (isLocalCharacter)
            {
                MarkLocalCharacter(instance);
            }
            else
            {
                AddOtherCharacter(instance);
            }
            
            
            try
            {
                await instance.Init();
            }
            catch (Exception e)
            {
                ArchLog.LogError(e);
                throw;
            }

            if (!IsMarkedLocalCharacter && isLocalCharacter)
            {
                IsMarkedLocalCharacter = true;
                ArchLog.LogDebug("已成功绑定本地角色");
            }
            else
            {
                IsMarkedLocalCharacter = false;
                ArchLog.LogError("重复创建的本地角色");
            }
      
            return instance;
        }
        
        public void AddOtherCharacter(Character character)
        {
            if (character == null)
            {
                throw new NullReferenceException("添加角色失败，角色为空！");
            }

            if (!character.Identify.IsValid)
            {
                throw new NullReferenceException("无效网络角色！");
            }
            
            if (!m_otherCharactersDic.TryAdd(character.Identify, character))
            {
                throw new Exception("添加角色失败，角色已存在！");
            }
        }
        
        public void RemoveOtherCharacter(Character character)
        {
            if (character == null)
            {
                ArchLog.LogDebug("角色为空，无法移除！");
                return;
            }
            if (m_otherCharactersDic.Remove(character.Identify))
            {
                ArchLog.LogDebug($"角色移除成功 : {character}");
            }
            else
            {
                ArchLog.LogDebug($"角色{character}不存在于管理器");
            }
            character.Dispose();
        }
        
        public void RemoveOtherCharacter(NetworkIdentifyToken token)
        {
            Character character = m_otherCharactersDic.GetValueOrDefault(token);
            if (character == null)
            {
                ArchLog.LogDebug("角色为空，无法移除！");
                return;
            }
            if (m_otherCharactersDic.Remove(character.Identify))
            {
                ArchLog.LogDebug($"角色移除成功 : {token}");
            }
            else
            {
                ArchLog.LogDebug($"角色 {token} 不存在于管理器");
            }
            character.Dispose();
        }

        public void MarkLocalCharacter(Character LocalCharacter)
        {
            if (LocalCharacter == null)
            {
                throw new Exception("标记本地角色失败，检查角色是否有效！");
            }
            if (IsMarkedLocalCharacter)
            {
                throw new Exception("本地角色已存在！");
            }

            m_playerCharacter = LocalCharacter;
            m_playerCharacter.IsLocalCharacter = true;
        }

        private void RegisterCharacterCamera(Character character)
        {
            var graphLayer = LayerHub.ResolveInstance<GraphLayer>();
            var cameraGroupManager = graphLayer.GetService<CameraGroupManager>();
            if (cameraGroupManager == null)
            {
                ArchLog.LogWarning("[CharacterManager] CameraGroupManager not found; skip camera registration.");
                return;
            }
            
            character.CameraGroupToken = cameraGroupManager.RegisterCharacter(character);
            
            //本地玩家默认第一人称,非本地玩家全部设置为无优先级,只是注册
            if (character.IsLocalCharacter)
            {
                graphLayer.Drop(new CameraGroupSwitchRequest()
                {
                    Token = character.CameraGroupToken ,
                    Mode = CameraViewMode.FirstPerson,
                    BlendTime = 0.5f
                });
            }
        }
        
        
        public void RemoveLocalCharacter()
        {
            m_playerCharacter.Dispose();
            IsMarkedLocalCharacter = false;
            m_playerCharacter = null;
        }
    }
}
