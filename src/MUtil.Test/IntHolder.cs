namespace MUtil.Test
{
	using System.Threading;
	using System.Threading.Tasks;
	public sealed class IntHolder
	{
		public IntHolder(int delay)
		{
			Delay = delay;
		}
		public int Delay { get; }
		public int Value;
		public static async Task Run1(object? sender, IntHolder handler)
		{
			Interlocked.Increment(ref handler.Value);
			await Task.Delay(500);
		}
		public static async Task Run2(object? sender, IntHolder handler)
		{
			handler.Value += 2;
			await Task.Delay(500);
		}
	}
}
