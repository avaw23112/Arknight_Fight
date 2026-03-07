#if UNITY_EDITOR

using System.Linq;

namespace Arch.Compilation.Editor
{
	public class PureAwakeSection : BaseSystemSection
	{
		public PureAwakeSection() : base("PureAwake 系统", "systemBuildSetting.pureAwakeSystems", "systemBuildSetting.pureAwakeLayout",
			AttributeTargetRegistry.All<PureAwakeSystemRegistry, IPureAwake>().Select(o => o.GetType()))
		{ }
	}

	public class ReactiveAwakeSection : BaseSystemSection
	{
		public ReactiveAwakeSection() : base("ReactiveAwake 系统", "systemBuildSetting.reactiveAwakeSystems", "systemBuildSetting.reactiveAwakeLayout",
			AttributeTargetRegistry.All<ReactiveAwakeSystemRegistry, IReactiveAwake>().Select(o => o.GetType()))
		{ }
	}

	public class UpdateSection : BaseSystemSection
	{
		public UpdateSection() : base("Update 系统", "systemBuildSetting.updateSystems", "systemBuildSetting.updateLayout",
			AttributeTargetRegistry.All<UpdateSystemRegistry, IUpdate>().Select(o => o.GetType()))
		{ }
	}

	public class FixedUpdateSection : BaseSystemSection
	{
		public FixedUpdateSection() : base("FixedUpdate 系统", "systemBuildSetting.fixedUpdateSystems", "systemBuildSetting.fixedUpdateLayout",
			AttributeTargetRegistry.All<FixedUpdateSystemRegistry, IFixedUpdate>().Select(o => o.GetType()))
		{ }
	}

	public class LateUpdateSection : BaseSystemSection
	{
		public LateUpdateSection() : base("LateUpdate 系统", "systemBuildSetting.lateUpdateSystems", "systemBuildSetting.lateUpdateLayout",
			AttributeTargetRegistry.All<LateUpdateSystemRegistry, ILateUpdate>().Select(o => o.GetType()))
		{ }
	}

	public class PureDestroySection : BaseSystemSection
	{
		public PureDestroySection() : base("PureDestroy 系统", "systemBuildSetting.pureDestroySystems", "systemBuildSetting.pureDestroyLayout",
			AttributeTargetRegistry.All<PureDestroySystemRegistry, IPureDestroy>().Select(o => o.GetType()))
		{ }
	}

	public class ReactiveDestroySection : BaseSystemSection
	{
		public ReactiveDestroySection() : base("ReactiveDestroy 系统", "systemBuildSetting.reactiveDestroySystems", "systemBuildSetting.reactiveDestroyLayout",
			AttributeTargetRegistry.All<ReactiveDestroySystemRegistry, IReactiveDestroy>().Select(o => o.GetType()))
		{ }
	}
}

#endif
