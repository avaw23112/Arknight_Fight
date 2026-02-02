using System;
using Core.Core.StateMachine;
using Core.Core.StatModifier.Context;
using Core.Net;

namespace Core.Entity
{
    public class Character :IDisposable
    {
        public CharacterStateMachine StateMachine;
        public NetworkIdentifyToken Identify;
        
        public Context<CharacterInfo> CharacterBaseInfoContext;
        
        public Character()
        {
            StateMachine = new EmptyCharacterState();
            StateMachine.Character = this;
        }
        
        public void Dispose()
        {
        }
    }
}
