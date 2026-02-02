using Core.InputSystem.CharacterControlEvent;
using Events;
using LayerBase.DI;
using LayerBase.Layers;
using Layers;
using UnityEngine;

namespace Core.InputSystem.InputEventSwitcher
{
    public class CharacterControlEventSwitcher 
    {
        PlayerInputSystem playerInputSystem;
        IService layerContainer;
        
        //------------自定义选项-------------------------
        
        /// <summary>
        /// 当选项中配置为ForwardDoge时，会将玩家向前移+平移的跳跃也判断为闪避
        /// </summary>
        public bool IsForwardDoge = false;
        
        public CharacterControlEventSwitcher(PlayerInputSystem PlayerInputSystem,IService layerContainer)
        {
            this.playerInputSystem = PlayerInputSystem;
            this.layerContainer = layerContainer;
        }
        public void Update()
        {
            //移动和视角大于一切
            if (playerInputSystem.MoveAmount > 0.1f)
            {
                OnCharacterMove(playerInputSystem.MoveAmount,playerInputSystem.MoveVector);
            }
            if (playerInputSystem.LookDelta.sqrMagnitude > 0.1f)
            {
                OnCharacterLook(playerInputSystem.LookDelta);
            }
            
            //技能优先于攻击,且不可同时按
            if (playerInputSystem.IsSkill1Pressed)
            {
                OnCharacterSkill1();
            }
            else if (playerInputSystem.IsSkill2Pressed)
            {
                OnCharacterSkill2();
            }
            
            //跳的优先级高于蹲
            if (playerInputSystem.IsJumpPressed)
            {
                //热路径
                if (IsForwardDoge)
                {
                    //如果有向前的输入向量，且左右各存在向量，则可判定向前闪避
                    if (playerInputSystem.MoveVector.y >= 0.1f &&
                        playerInputSystem.MoveVector.x >= 0.1f ||
                        playerInputSystem.MoveVector.x <= -0.1f)
                    {
                        OnCharacterDodge(playerInputSystem.MoveVector);
                    }
                    //纯粹按向前输入，则判定为跳跃
                    else 
                    {
                        OnCharacterJump();
                    }
                }
                else
                {
                    //如果向前有向量，则判定为跳跃
                    if (playerInputSystem.MoveVector.y >= 0.1f)
                    {
                        OnCharacterJump();
                    }
                    //否则一律判定为闪避
                    else
                    {
                        OnCharacterDodge(playerInputSystem.MoveVector);
                    }
                }
            }
            else if(playerInputSystem.IsCrouchPressed)
            {
                OnCharacterCrouch();
            }
            
            //呼出ECS面板
            if (playerInputSystem.IsCallUI)
            {
                OnCallUI();
            }
            
            //交互
            if (playerInputSystem.IsInteractPressed)
            {
                OnCharacterInteract();
            }

            //格挡和瞄准优先于攻击
            if (playerInputSystem.IsAttack2Pressed)
            {
                OnCharacterBlockingOrAim();
                //防守反击
                if (playerInputSystem.IsAttack1AfterAttack2)
                {
                    OnCharacterCounterattack();
                }
            }
            else 
            {
                if (playerInputSystem.IsAttack1Pressed)
                {
                    //攻击准备
                    OnCharacterPrepareAttack();
                }
                else if (playerInputSystem.IsAttack1Released)
                {
                    //蓄力攻击
                    if (playerInputSystem.IsAttack1LongPressed)
                    {
                        OnCharacterChargeAttack();
                    }
                    //点按攻击
                    else if (playerInputSystem.IsAttack1ShortPressed)
                    {
                        OnCharacterAttack();
                    }
                }
            }
           
            // 仅清理当帧的点按/长按标记
            playerInputSystem.Reset();
        }

        public void OnCharacterInteract()
        {
            layerContainer.Drop( new LocalPlayerInteractEvent());            
            //HU_EVENTBUS.Publish(new LocalPlayerInteractEvent());
        }
        
        public void OnCallUI()
        {
            layerContainer.Drop(new LocalPlayerCallUIEvent());
            //HU_EVENTBUS.Publish(new LocalPlayerCallUIEvent());
        }
        public void OnCharacterLook(Vector2 LookDelta)
        {
            layerContainer.Drop(new LocalPlayerLookEvent()
            {
                LookDelta =  LookDelta
            });
            //HU_EVENTBUS.Publish(new LocalPlayerLookEvent()
            //{
            //    LookDelta =  LookDelta
            //});
        }
        
        public void OnCharacterMove(float MoveAmount,Vector2 MoveVector)
        {
            layerContainer.Drop(new LocalPlayerMoveEvent()
            {
                MoveAmount =  MoveAmount,
                MoveVector =  MoveVector
            });
            //HU_EVENTBUS.Publish(new LocalPlayerMoveEvent()
            //{
            //    MoveAmount =  MoveAmount,
            //    MoveVector =  MoveVector
            //});
        }

        public void OnCharacterDodge(Vector2 DodgeLocalDirection)
        {
            layerContainer.Drop(new LocalPlayerDodgeEvent()
            {
                DodgeLocalDirection = DodgeLocalDirection
            });
        }
        public void OnCharacterJump()
        {
            layerContainer.Drop(new LocalPlayerJumpEvent());
            //HU_EVENTBUS.Publish(new LocalPlayerJumpEvent());
        }
        
        public void OnCharacterCrouch()
        {
            layerContainer.Drop(new LocalPlayerCrouchEvent());
            //HU_EVENTBUS.Publish(new LocalPlayerCrouchEvent());
        }
        
        //点按左键攻击
        public void OnCharacterAttack()
        {
            layerContainer.Drop(new LocalPlayerAttack1Event());
            //HU_EVENTBUS.Publish(new LocalPlayerAttack1Event());
        }
        
        //攻击准备姿势
        public void OnCharacterPrepareAttack()
        {
            layerContainer.Drop(new LocalPlayerPrepareAttack1Event());
            //HU_EVENTBUS.Publish(new LocalPlayerPrepareAttack1Event());
        }
        
        //蓄力左键攻击
        public void OnCharacterChargeAttack()
        {
            layerContainer.Drop(new LocalPlayerChargeAttack1Event());
            //HU_EVENTBUS.Publish(new LocalPlayerChargeAttack1Event());
        }

        public void OnCharacterBlockingOrAim()
        {
            layerContainer.Drop(new LocalPlayerBlockingOrAimEvent());
            //HU_EVENTBUS.Publish(new LocalPlayerBlockingOrAimEvent());
        }
        
        //防守的同时攻击
        public void OnCharacterCounterattack()
        {
            layerContainer.Drop(new LocalPlayerCounterattackEvent());
            //HU_EVENTBUS.Publish(new LocalPlayerCounterattackEvent());
        }
        
        //点按角色技能1
        public void OnCharacterSkill1()
        {
            layerContainer.Drop(new LocalPlayerSkill1Event());
            //HU_EVENTBUS.Publish(new LocalPlayerSkill1Event());
        }
        
        //点按角色技能2
        public void OnCharacterSkill2()
        {
            layerContainer.Drop(new LocalPlayerSkill2Event());
            //HU_EVENTBUS.Publish(new LocalPlayerSkill2Event());
        }

   
    }
}
