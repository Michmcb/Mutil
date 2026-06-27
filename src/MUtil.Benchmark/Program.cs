namespace MUtil.Benchmark
{
	using BenchmarkDotNet.Attributes;
	using BenchmarkDotNet.Jobs;
	using BenchmarkDotNet.Running;
	using MUtil.Dates;

	public static class Program
	{
		public static void Main(string[] args)
		{
			BenchmarkRunner.Run<Check>();
		}
	}
	[SimpleJob(RuntimeMoniker.Net90)]
	[RPlotExporter]
	public class Check
	{
		public int hours = 14;
		public int minutes = 30;
		[Benchmark]
		public bool Mult()
		{
			if (minutes < -59 || minutes > 59)
			{
				return false;
			}
			if (hours < -14 || hours > 14)
			{
				return false;
			}
			long th = TimeSpan.TicksPerHour * hours;
			long tm = TimeSpan.TicksPerMinute * minutes;
			long t = th + tm;

			if (t < Tz.MinTicks || t > Tz.MaxTicks)
			{
				return false;
			}
			return true;
		}
		[Benchmark]
		public bool Ifs()
		{
			if (minutes < -59 || minutes > 59)
			{
				return false;
			}
			if (hours < -14 || hours > 14)
			{
				return false;
			}
			if ((hours == 14 || hours == -14) && minutes != 0)
			{
				return false;
			}
			return true;
		}
	}
	[SimpleJob(RuntimeMoniker.Net90)]
	[RPlotExporter]
	public class FormatDigits
	{
		[Benchmark]
		public void Old()
		{
			Span<char> str = stackalloc char[2];
			for (int i = 0; i < 100; i++)
			{
				Formatting.Write2Digits((uint)i, str);
			}
		}
		[Benchmark]
		public void New()
		{
			Span<char> str = stackalloc char[2];
			for (int i = 0; i < 100; i++)
			{
				Formatting.Write2Digits(i, str);
			}
		}
		[Benchmark]
		public void NewUCast()
		{
			Span<char> str = stackalloc char[2];
			for (uint i = 0; i < 100; i++)
			{
				Formatting.Write2Digits((int)i, str);
			}
		}
	}
}
