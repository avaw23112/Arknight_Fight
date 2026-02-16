using Core.Core.Manager;
using Core.Core.Scene;
using Core.Core.Sound;
using Core.Graph.Animation;
using Core.Interactive.UI;
using Core.Net;
using Core.Net.Room;
using Cysharp.Threading.Tasks;
using Events;
using LayerBase.LayerHub;
using Layers;
using Tools;
using UI;
using UnityEngine.Scripting;

namespace Assets.HotFix
{
	[Preserve]
	internal class GameStart : Event<GameStartEvent>
	{
		public override void Run(GameStartEvent value)
		{
			RegisterManager();
			OnGameStart().Forget();
		}

		public void RegisterManager()
		{
			Manager.UI = LayerHub.ResolveInstance<InteractiveLayer>().GetService<UIManager>();
			Manager.Scene = LayerHub.ResolveInstance<CoreLayer>().GetService<SceneManager>();
			Manager.Character = LayerHub.ResolveInstance<CoreLayer>().GetService<CharacterManager>();
			Manager.Network = LayerHub.ResolveInstance<NetLayer>().GetService<NetworkConnectionManager>();
			Manager.Room = LayerHub.ResolveInstance<NetLayer>().GetService<RoomManager>();
			Manager.Animation = LayerHub.ResolveInstance<GraphLayer>().GetService<AnimationRuntimeManager>();
			Manager.Sound = LayerHub.ResolveInstance<CoreLayer>().GetService<SoundManager>();
		}

		public async UniTask OnGameStart()
		{
			
			await Manager.Scene.ChangeScene("StartScene");
			
			//加载起始UI
			await Manager.UI.Open<StartPanel>();
		}
	}
}