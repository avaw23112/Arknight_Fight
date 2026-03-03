using System;
using Arch.Tools;
using LayerBase.LayerHub;
using Layers;
using UnityEngine;

namespace Assets.src.Application
{
	public static class ApplicationHandler
	{
		public static void ApplicationStart()
		{
			try
			{
				LayerHub.CreateLayers()
				        .Push(new GraphLayer(),LayerType.Singleton)
				        .Push(new InteractiveLayer(),LayerType.Singleton)
				        .Push(new CoreLayer(),LayerType.Singleton)
				        .Push(new NetLayer(),LayerType.Singleton)
				        .SetLogTracing((msg)=>ArchLog.LogDebug(msg))
				        .SetRelease()
				        .Build();

				LayerHub.OnLayerEventError += info => ArchLog.LogError($"[{info.LayerFullName}][{info.EventFullName}][{info.HandlerFullName}]: {info.Exception.Message}");
			}
			catch (Exception e)
			{
				ArchLog.LogError(e);
				ApplicationEnd();
			}
		}

		public static void ApplicationEnd()
		{
			try
			{
				LayerHub.Reset();
			}
			catch (Exception e)
			{
				ArchLog.LogError(e);
			}
		}

		public static void ApplicationUpdate()
		{
			try
			{
				LayerHub.Pump(Time.deltaTime);
			}
			catch (Exception e)
			{
				ArchLog.LogError(e);
			}
		}
	}
}
