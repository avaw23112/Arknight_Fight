using Arch.Tools;
using Arch.Tools.Pool;
using Attributes;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Events
{
	public partial class HU_EVENTBUS : Singleton<HU_EVENTBUS>
	{
		private const int MAX_DEPTH = 0;

		private static class Handlers<T> where T : struct
		{
			public static readonly List<Action<T>> actions = new List<Action<T>>();
			public static int publishDepth;
		}

		private List<IEvent> Events = new List<IEvent>();

		public static void Subscribe<T>(Action<T> handler) where T : struct
		{
			Handlers<T>.actions.Add(handler);
		}

		public static void Unsubscribe<T>(Action<T> handler) where T : struct
		{
			Handlers<T>.actions.Remove(handler);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void Publish<T>(in T eventData) where T : struct
		{
			if (Handlers<T>.publishDepth++ > MAX_DEPTH)
			{
				throw new InvalidOperationException($"事件 {typeof(T).Name} 超出可循环次数");
			}
			if (Handlers<T>.actions.Count == 0)
			{
				ArchLog.LogWarning($"事件 {typeof(T).Name}无监听对象");
				return;
			}
			try
			{
				var actions = Handlers<T>.actions;
				for (int i = 0; i < actions.Count; i++)
				{
					actions[i](eventData);
				}
			}
			finally
			{
				Handlers<T>.publishDepth--;
			}
		}

		public static void RegisterEvents()
		{
			if (Instance.Events.Count > 0)
			{
				foreach (var eventHandle in Instance.Events)
				{
					eventHandle.Release();
				}
				Instance.Events.Clear();
			}
			List<Type> aEvents = ListPool<Type>.Get();
			Collector.CollectTypes<IEvent>(aEvents);
			try
			{
				foreach (var aEvent in aEvents)
				{
					if (aEvent.IsAbstract)
					{
						continue;
					}
					if (Collector.isForget(aEvent))
					{
						continue;
					}
					var genericArgs = aEvent.BaseType.GetGenericArguments();
					var aEventInstance = Activator.CreateInstance(aEvent) as IEvent;
					if (aEventInstance == null)
					{
						throw new Exception($"错误事件类型{aEvent.GetType().Name}无法初始化");
					}
					if (genericArgs.Length <= 0)
					{
						throw new Exception("不存在的泛型事件");
					}
					aEventInstance.Handle();
					Instance.Events.Add(aEventInstance);
					ArchLog.LogInfo($"[Events] : build {aEvent.Name}");
				}
			}
			catch (Exception e)
			{
				ArchLog.LogError(e.Message);
				throw;
			}
			finally
			{
				ListPool<Type>.Release(aEvents);
			}
		}
	}
}