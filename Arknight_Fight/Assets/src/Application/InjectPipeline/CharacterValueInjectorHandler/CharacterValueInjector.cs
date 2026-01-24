using Core.Entity;

namespace InjectPipeline
{
    public abstract class EquipValueInjector : EquipValueInjectPipeline.Injector
    {
        public object OriginalObject { get; set; }
        public abstract void Inject(Character @object);
        public abstract void Initialize();
    }
    
    public abstract  class SkillValueInjector : TalentValueInjectPipeline.Injector
    {
        public object OriginalObject { get; set; }
        public abstract void Inject(Character @object);
        public abstract void Initialize();
    }
}