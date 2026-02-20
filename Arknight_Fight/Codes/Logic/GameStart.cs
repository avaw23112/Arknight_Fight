using Core.Core.Manager;
using Core.Core.Scene;
using Core.Core.Sound;
using Core.Graph.Animation;
using Core.Interactive.UI;
using Core.Net.Room;
using Events;
using LayerBase.LayerHub;
using Layers;
using Test;
using Tools;
using UnityEngine.Scripting;

namespace Assets.HotFix
{
	[Preserve]
	internal class GameStart : Event<GameStartEvent>
	{
		public override void Run(GameStartEvent value)
		{
			RegisterManager();
			HU_EVENTBUS.Publish<AfterGameStart>(new AfterGameStart());
		}

		public void RegisterManager()
		{
			Manager.UI = LayerHub.ResolveInstance<InteractiveLayer>().GetService<UIManager>();
			Manager.Scene = LayerHub.ResolveInstance<CoreLayer>().GetService<SceneManager>();
			Manager.Character = LayerHub.ResolveInstance<CoreLayer>().GetService<CharacterManager>();
			Manager.Room = LayerHub.ResolveInstance<NetLayer>().GetService<RoomManager>();
			Manager.Animation = LayerHub.ResolveInstance<GraphLayer>().GetService<AnimationRuntimeManager>();
			Manager.Sound = LayerHub.ResolveInstance<CoreLayer>().GetService<SoundManager>();
		}
	}
}