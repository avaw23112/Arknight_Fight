using System;
using Core.Core.StateMachine;
using Core.Equip;
using InjectPipeline;

namespace Core.Entity
{

    public struct CharacterInfo
    {
        public int Health;
        public float Speed;
        public float CorachSpeed;
        public int Skill1Energy;
        public int Skill2Energy;
    }
    /// <summary>
    /// 模具接口
    /// </summary>
    public interface ICharacterDie
    {
        public void Create();
        public void Init();
    }
    /// <summary>
    /// 角色基类不会真实作为游戏数据存储,而是作为实体的数据模型存在
    /// </summary>
    public class Character : ICloneable<Character>,ICharacterDie,IDisposable
    {
        public CharacterInfo Info;
        public Equips Equips;
        public CharacterStateMachine StateMachine;
        
        protected EquipValueInjectPipeline equipPipeline = new EquipValueInjectPipeline();
        protected TalentValueInjectPipeline talentPipeline = new TalentValueInjectPipeline();
        
        public Character()
        {
            Info = new CharacterInfo();
            Equips = new Equips();
            StateMachine = new EmptyCharacterState();
            StateMachine.Character = this;
        }
        
        public Character Clone()
        {
            Character character = new Character();
            character.Info = Info;
            character.Equips = Equips.Clone();
            return character;
        }
        
        /// <summary>
        /// 从配置初始化角色
        /// </summary>
        public void Init()
        {
            
        }
        
        /// <summary>
        /// 创建角色实体
        /// </summary>
        public void Create()
        {
            //将所有管线合并
            var pipeline = CharacterValueInjectPipeline.Merge(equipPipeline,talentPipeline);
            //运行管线
            var characterValue =  pipeline.Inject( this);
            //创建实体
            
        }
        public void WearEquips()
        {
            equipPipeline.Reset();
            WearWeapon();
            WearAccessor();
            WearModule();
        }
        public void ApplyTalent()
        {
            talentPipeline.Reset();
        }
        
        private void WearModule()
        {
            var listModule = Equips[EquipType.Module];
            foreach (var equipSlot in listModule)
            {
                if (!equipSlot.IsEquip) continue;
                
                string equipName = EquipInfoExtractor.GetEquipName(equipSlot.EquipInfo.EquipID);
                if(!LocalInjectorCollector.TryGet(equipName,out LocalInjector localInjector)) continue;
                if(localInjector is EquipValueInjectPipeline.Injector injector)
                    equipPipeline.Add(injector);
            }
        }

        private void WearAccessor()
        {
            var listAccessor = Equips[EquipType.Accessor];
            foreach (var equipSlot in listAccessor)
            {
                if (!equipSlot.IsEquip) continue;
                
                string equipName = EquipInfoExtractor.GetEquipName(equipSlot.EquipInfo.EquipID);
                if(!LocalInjectorCollector.TryGet(equipName,out LocalInjector localInjector)) continue;
                if(localInjector is EquipValueInjectPipeline.Injector injector)
                    equipPipeline.Add(injector);
            }
        }

        private void WearWeapon()
        {
            var listWeapon = Equips[EquipType.Weapon];
            foreach (var equipSlot in listWeapon)
            {
                if (!equipSlot.IsEquip) continue;
                
                string equipName = EquipInfoExtractor.GetEquipName(equipSlot.EquipInfo.EquipID);
                if(!LocalInjectorCollector.TryGet(equipName,out LocalInjector localInjector)) continue;
                if(localInjector is EquipValueInjectPipeline.Injector injector)
                    equipPipeline.Add(injector);
            }
        }

        public void Dispose()
        {
            // TODO 在此释放托管资源
        }
    }
}