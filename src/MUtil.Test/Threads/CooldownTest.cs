namespace MUtil.Test.Threads
{
	using MUtil.Threads;
	using System;
	using System.Diagnostics;
	using System.Threading;
	using System.Threading.Tasks;

	public static class CooldownTest
	{
		private static readonly TimeSpan differenceAllowed = TimeSpan.FromMilliseconds(100);
		[Fact]
		public static void FixedCooldown()
		{
			Cooldown cd = new(TimeSpan.FromSeconds(1));
			TimeSpan[] tss = new TimeSpan[5];
			cd.Wait();
			for (int i = 0; i < tss.Length; i++)
			{
				long start = Stopwatch.GetTimestamp();
				cd.Wait();
				tss[i] = Stopwatch.GetElapsedTime(start, Stopwatch.GetTimestamp());
			}
			// 00:00:00.0228216
			TimeSpan totalDiff = default;
			foreach (var ts in tss)
			{
				totalDiff += (ts - cd.DefaultCooldown).Duration();
			}
			foreach (var ts in tss)
			{
				TimeSpan difference = (ts - cd.DefaultCooldown).Duration();
				Assert.True(difference < differenceAllowed, string.Concat("Difference is too large: ", difference.ToString()));
			}
		}
		[Fact]
		public static void FixedCooldownArg()
		{
			Cooldown cd = new(TimeSpan.Zero);
			TimeSpan[] waitTimes = [
				TimeSpan.FromMilliseconds(Random.Shared.Next(1000, 6000)),
				TimeSpan.FromMilliseconds(Random.Shared.Next(1000, 6000)),
				TimeSpan.FromMilliseconds(Random.Shared.Next(1000, 6000)),
				TimeSpan.FromMilliseconds(Random.Shared.Next(1000, 6000)),
				TimeSpan.FromMilliseconds(Random.Shared.Next(1000, 6000)),
			];
			TimeSpan[] expectedWaits = [TimeSpan.Zero, .. waitTimes];
			TimeSpan[] actualWaits = new TimeSpan[6];
			long start;
			for (int i = 0; i < waitTimes.Length; i++)
			{
				start = Stopwatch.GetTimestamp();
				cd.Wait(waitTimes[i]);
				actualWaits[i] = Stopwatch.GetElapsedTime(start);
			}
			start = Stopwatch.GetTimestamp();
			cd.Wait(default);
			actualWaits[5] = Stopwatch.GetElapsedTime(start);

			for (int i = 0; i < expectedWaits.Length; i++)
			{
				TimeSpan difference = (expectedWaits[i] - actualWaits[i]).Duration();
				Assert.True(difference < differenceAllowed, string.Concat("Difference is too large: ", difference.ToString()));
			}
		}
		[Fact]
		public static async Task FixedCooldownAsync()
		{
			Cooldown cd = new(TimeSpan.FromSeconds(1));
			await cd.WaitAsync();
			Task<TimeSpan>[] tasks = new Task<TimeSpan>[5];
			for (int i = 0; i < tasks.Length; i++)
			{
				tasks[i] = DoTheWait(cd, TimeSpan.FromSeconds(i + 1));
			}
			// 00:00:00.0228216
			await Task.WhenAll(tasks);
			TimeSpan[] results = new TimeSpan[tasks.Length];
			for (int i = 0; i < tasks.Length; i++)
			{
				results[i] = await tasks[i];
			}
			TimeSpan totalDiff = default;
			foreach (var ts in results)
			{
				totalDiff += ts;
			}
			foreach (var ts in results)
			{
				TimeSpan difference = ts;
				Assert.True(difference < differenceAllowed, string.Concat("Difference is too large: ", difference.ToString()));
			}
		}
		private static async Task<TimeSpan> DoTheWait(Cooldown cd, TimeSpan expected)
		{
			long start = Stopwatch.GetTimestamp();
			await cd.WaitAsync();
			return (expected - Stopwatch.GetElapsedTime(start)).Duration();
		}
		[Fact]
		public static async Task FixedCooldownArgAsync()
		{
			Cooldown cd = new(TimeSpan.Zero);
			TimeSpan[] waitTimes = [
				TimeSpan.FromMilliseconds(Random.Shared.Next(1000, 6000)),
				TimeSpan.FromMilliseconds(Random.Shared.Next(1000, 6000)),
				TimeSpan.FromMilliseconds(Random.Shared.Next(1000, 6000)),
				TimeSpan.FromMilliseconds(Random.Shared.Next(1000, 6000)),
				TimeSpan.FromMilliseconds(Random.Shared.Next(1000, 6000)),
			];
			Task<TimeSpan>[] tasks = new Task<TimeSpan>[6];
			for (int i = 0; i < waitTimes.Length; i++)
			{
				tasks[i] = DoTheWaitArg(cd, waitTimes[i]);
			}
			tasks[5] = DoTheWaitArg(cd, default);
			TimeSpan[] actualWakes = new TimeSpan[tasks.Length];
			for (int i = 0; i < tasks.Length; i++)
			{
				actualWakes[i] = await tasks[i];
			}

			for (int i = 1; i < actualWakes.Length; i++)
			{
				TimeSpan waitTime = (actualWakes[i - 1] - actualWakes[i]).Duration();
				TimeSpan difference = waitTime - waitTimes[i - 1];
				Assert.True(difference < differenceAllowed, string.Concat("Difference is too large: ", difference.ToString()));
			}
		}
		private static async Task<TimeSpan> DoTheWaitArg(Cooldown cd, TimeSpan waitFor)
		{
			long start = Stopwatch.GetTimestamp();
			await cd.WaitAsync(waitFor);
			return Stopwatch.GetElapsedTime(start);
		}
		[Fact]
		public static void Sleeping()
		{
			TimeSpan[] tss = new TimeSpan[5];
			for (int i = 0; i < tss.Length; i++)
			{
				long start = Stopwatch.GetTimestamp();
				Thread.Sleep(1000);
				tss[i] = Stopwatch.GetElapsedTime(start, Stopwatch.GetTimestamp());
			}
			TimeSpan cd = TimeSpan.FromSeconds(1);
			foreach (var ts in tss)
			{
				TimeSpan difference = (ts - cd).Duration();
				Assert.True(difference < differenceAllowed, string.Concat("Difference is too large: ", difference.ToString()));
			}
		}
	}
}
