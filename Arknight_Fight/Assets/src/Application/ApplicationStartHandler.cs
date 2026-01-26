using Arch.Tools;
using LayerBase.LayerHub;
using Layers;
using UnityEngine;

namespace Assets.src.Application
{
	internal static class ApplicationStartHandler
	{
		public static void ApplicationStart()
		{
			LayerHub.CreateLayers()
			        .Push(new GraphLayer(),LayerType.Singleton)
			        .Push(new InteractiveLayer(),LayerType.Singleton)
			        .Push(new CoreLayer(),LayerType.Singleton)
			        .Push(new NetLayer(),LayerType.Singleton)
			        .SetLogTracing((msg)=>ArchLog.LogDebug(msg))
			        .SetRelease()
			        .Build();
		}

		public static void ApplicationUpdate()
		{
			LayerHub.Pump(Time.deltaTime);
		}
	}
}