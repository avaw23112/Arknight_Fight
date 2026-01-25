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
			        .Push(new InteractiveLayer())
			        .Push(new ApplicationLayer())
			        .Push(new CoreLayer())
			        .Push(new NetLayer())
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