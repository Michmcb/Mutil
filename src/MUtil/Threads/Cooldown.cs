#if NET9_0_OR_GREATER
namespace MUtil.Threads;

using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Allows things to happen once every period of time.
/// </summary>
public sealed class Cooldown
{
	private readonly Lock lockObj;
	private long lastTimeStamp;
	private TimeSpan currentCooldown;
	/// <summary>
	/// Creates a new instance.
	/// </summary>
	/// <param name="defaultCooldown">The default cooldown.</param>
	/// <param name="initialCooldown">The initial cooldown to start with.</param>
	public Cooldown(TimeSpan defaultCooldown, TimeSpan initialCooldown = default)
	{
		lockObj = new();
		lastTimeStamp = Stopwatch.GetTimestamp();
		DefaultCooldown = defaultCooldown;
		currentCooldown = initialCooldown;
	}
	/// <summary>
	/// The default cooldown to use, when none is specified.
	/// </summary>
	public TimeSpan DefaultCooldown { get; set; }
	/// <summary>
	/// Blocks the calling thread until the cooldown expires. Any subsequent callers will have to wait for <see cref="DefaultCooldown"/>.
	/// </summary>
	public void Wait()
	{
		Wait(DefaultCooldown);
	}
	/// <summary>
	/// Blocks the calling thread until the cooldown expires. Any subsequent callers will have to wait for <paramref name="cooldown"/>.
	/// </summary>
	public void Wait(TimeSpan cooldown)
	{
		// If the wait time since we last called is > zero, then we want to increase the current wait time by Cooldown, sleep for the current wait time, then return.
		TimeSpan sleepTime;
		lock (lockObj)
		{
			long now = Stopwatch.GetTimestamp();
			TimeSpan elapsed = Stopwatch.GetElapsedTime(lastTimeStamp, now);
			lastTimeStamp = now;
			if (elapsed >= currentCooldown)
			{
				// If the cooldown has already elapsed, we just need to set the current cooldown to zero plus the cooldown
				// We don't need to wait at all
				currentCooldown = cooldown;
				return;
			}
			else
			{
				// If not, then we need to sleep for the current cooldown, and the cooldown increases.
				// The correct time we have to wait is the current wait time, minus the elapsed time
				// The new cooldown time has to be set equal to the cooldown property plus the waiting time.
				sleepTime = currentCooldown - elapsed;
				currentCooldown = cooldown + sleepTime;
			}
		}
		if (sleepTime > TimeSpan.Zero)
		{
			Thread.Sleep(sleepTime);
		}
	}
	/// <summary>
	/// Blocks the calling thread until the cooldown expires. Any subsequent callers will have to wait for <see cref="DefaultCooldown"/>.
	/// </summary>
	public Task WaitAsync()
	{
		return WaitAsync(DefaultCooldown);
	}
	/// <summary>
	/// Blocks the calling thread until the cooldown expires. Any subsequent callers will have to wait for <paramref name="cooldown"/>.
	/// </summary>
	public async Task WaitAsync(TimeSpan cooldown)
	{
		// If the wait time since we last called is > zero, then we want to increase the current wait time by Cooldown, sleep for the current wait time, then return.
		TimeSpan sleepTime;
		lock (lockObj)
		{
			long now = Stopwatch.GetTimestamp();
			TimeSpan elapsed = Stopwatch.GetElapsedTime(lastTimeStamp, now);
			lastTimeStamp = now;
			if (elapsed >= currentCooldown)
			{
				// If the cooldown has already elapsed, we just need to set the current cooldown to zero plus the cooldown
				// We don't need to wait at all
				currentCooldown = cooldown;
				return;
			}
			else
			{
				// If not, then we need to sleep for the current cooldown, and the cooldown increases.
				// The correct time we have to wait is the current wait time, minus the elapsed time
				// The new cooldown time has to be set equal to the cooldown property plus the waiting time.
				sleepTime = currentCooldown - elapsed;
				currentCooldown = cooldown + sleepTime;
			}
		}
		if (sleepTime > TimeSpan.Zero)
		{
			await Task.Delay(sleepTime);
		}
	}
}
#endif
