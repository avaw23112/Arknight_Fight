#if UNITY_2020_1_OR_NEWER

using Assets.src.AOT.ECS.SystemScheduler;
using Assets.src.Application;
using System;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;

namespace Arch
{
	public class UnityPlayerLoopScheduler : ISystemScheduler
	{
		private PlayerLoopSystem originalLoop;

		public void Start(Action update, Action fixedUpdate, Action lateUpdate)
		{
			originalLoop = PlayerLoop.GetCurrentPlayerLoop();
			var loop = PlayerLoop.GetCurrentPlayerLoop();

			var updateSys = new PlayerLoopSystem
			{
				type = typeof(UnityPlayerLoopScheduler),
				updateDelegate = () =>
				{
					// AOT 循环
					ApplicationHandler.ApplicationUpdate();

					// ECS 系统循环
					update?.Invoke();
				}
			};
			var lateSys = new PlayerLoopSystem
			{
				type = typeof(UnityPlayerLoopScheduler),
				updateDelegate = () => lateUpdate?.Invoke()
			};
			var fixedSys = new PlayerLoopSystem
			{
				type = typeof(UnityPlayerLoopScheduler),
				updateDelegate = () => fixedUpdate?.Invoke()
			};

			var subs = loop.subSystemList;
			subs = subs.InsertAfter(typeof(Update), updateSys);
			subs = subs.InsertIntoSubSystem(typeof(FixedUpdate), fixedSys);
			subs = subs.InsertAfter(typeof(PreLateUpdate), lateSys);
			loop.subSystemList = subs;
			PlayerLoop.SetPlayerLoop(loop);
		}

		public void Stop()
		{
			PlayerLoop.SetPlayerLoop(originalLoop);
		}
	}

	internal static class PlayerLoopHelperExt
	{
		public static PlayerLoopSystem[] InsertAfter(this PlayerLoopSystem[] list, Type type, PlayerLoopSystem item)
		{
			var newList = new System.Collections.Generic.List<PlayerLoopSystem>(list);
			for (int i = 0; i < newList.Count; i++)
			{
				if (newList[i].type == type)
				{
					newList.Insert(i + 1, item);
					break;
				}
			}
			return newList.ToArray();
		}

		public static PlayerLoopSystem[] InsertIntoSubSystem(this PlayerLoopSystem[] list, Type groupType, PlayerLoopSystem item)
		{
			var newList = new System.Collections.Generic.List<PlayerLoopSystem>(list);
			for (int i = 0; i < newList.Count; i++)
			{
				if (newList[i].type != groupType)
				{
					continue;
				}

				var parent = newList[i];
				var subSystems = parent.subSystemList != null
					? new System.Collections.Generic.List<PlayerLoopSystem>(parent.subSystemList)
					: new System.Collections.Generic.List<PlayerLoopSystem>();
				subSystems.Add(item);
				parent.subSystemList = subSystems.ToArray();
				newList[i] = parent;
				break;
			}
			return newList.ToArray();
		}
	}
}

#endif
