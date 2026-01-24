using Arch;
using Character;

namespace Characters
{
    public class Character_Texas : Core.Entity.Character
    {
        public override void Create()
        {
            var world = NamedWorld.GetNamed("Character");
            Entity = world.Create<HeathComponent,PositionComponent,SkillComponent>();
            
            //数值注入
        }
    }
}