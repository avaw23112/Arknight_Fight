using Core.InputSystem.CharacterControlEvent;
using Events;
using UnityEngine;

namespace Core.InputSystem.InputEventSwitcher
{
    public class CharacterControlEventSwitcher
    {
        PlayerInputSystem playerInputSystem;

        public CharacterControlEventSwitcher(PlayerInputSystem PlayerInputSystem)
        {
            this.playerInputSystem = PlayerInputSystem;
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
                OnCharacterJump();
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
                if (playerInputSystem.IsAttack1Pressed)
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
                
                if (playerInputSystem.IsAttack1Released)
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
            HU_EVENTBUS.Publish(new LocalPlayerInteractEvent());
        }
        
        public void OnCallUI()
        {
            HU_EVENTBUS.Publish(new LocalPlayerCallUIEvent());
        }
        public void OnCharacterLook(Vector2 LookDelta)
        {
            HU_EVENTBUS.Publish(new LocalPlayerLookEvent()
            {
                LookDelta =  LookDelta
            });
        }
        
        public void OnCharacterMove(float MoveAmount,Vector2 MoveVector)
        {
            HU_EVENTBUS.Publish(new LocalPlayerMoveEvent()
            {
                MoveAmount =  MoveAmount,
                MoveVector =  MoveVector
            });
        }
        
        public void OnCharacterJump()
        {
            HU_EVENTBUS.Publish(new LocalPlayerJumpEvent());
        }
        
        public void OnCharacterCrouch()
        {
            HU_EVENTBUS.Publish(new LocalPlayerCrouchEvent());
        }
        
        //点按左键攻击
        public void OnCharacterAttack()
        {
            HU_EVENTBUS.Publish(new LocalPlayerAttack1Event());
        }
        
        //攻击准备姿势
        public void OnCharacterPrepareAttack()
        {
            HU_EVENTBUS.Publish(new LocalPlayerPrepareAttack1Event());
        }
        
        //蓄力左键攻击
        public void OnCharacterChargeAttack()
        {
            HU_EVENTBUS.Publish(new LocalPlayerChargeAttack1Event());
        }

        public void OnCharacterBlockingOrAim()
        {
            HU_EVENTBUS.Publish(new LocalPlayerBlockingOrAimEvent());
        }
        
        //防守的同时攻击
        public void OnCharacterCounterattack()
        {
            HU_EVENTBUS.Publish(new LocalPlayerCounterattackEvent());
        }
        
        //点按角色技能1
        public void OnCharacterSkill1()
        {
            HU_EVENTBUS.Publish(new LocalPlayerSkill1Event());
        }
        
        //点按角色技能2
        public void OnCharacterSkill2()
        {
            HU_EVENTBUS.Publish(new LocalPlayerSkill2Event());
        }
    }
}