using Assets.src.AOT.ECS.SystemScheduler;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Arch
{
	public class DefaultSystemScheduler : ISystemScheduler
	{
		private CancellationTokenSource _cts;
		private Task _loop;

		public void Start(Action update, Action fixedUpdate, Action lateUpdate)
		{
			_cts = new CancellationTokenSource();
			_loop = Task.Run(async () =>
			{
				var token = _cts.Token;
				var frameSw = new System.Diagnostics.Stopwatch();
				double fixedAccumulatorMs = 0d;
				const double fixedIntervalMs = 20d;
				long lastTicks = System.Diagnostics.Stopwatch.GetTimestamp();
				double freq = System.Diagnostics.Stopwatch.Frequency;

				while (!token.IsCancellationRequested)
				{
					long nowTicks = System.Diagnostics.Stopwatch.GetTimestamp();
					double elapsedMs = (nowTicks - lastTicks) * 1000d / freq;
					lastTicks = nowTicks;
					fixedAccumulatorMs += elapsedMs;

					while (fixedAccumulatorMs >= fixedIntervalMs)
					{
						fixedUpdate?.Invoke();
						fixedAccumulatorMs -= fixedIntervalMs;
					}

					frameSw.Restart();
					update?.Invoke();
					lateUpdate?.Invoke();
					int delay = Math.Max(1, 16 - (int)frameSw.ElapsedMilliseconds);
					await Task.Delay(delay, token); // ~60fps update/late + 50Hz fixed
				}
			}, _cts.Token);
		}

		public void Stop()
		{
			_cts?.Cancel();
		}
	}
}
