namespace MUtil.Test.Dates.UtcDateTime
{
	using MUtil.Dates;
	using System;
	using System.Diagnostics;
	using Xunit;

	public static class Properties
	{
		[Fact]
		public static void Now()
		{
			Stopwatch sw = Stopwatch.StartNew();
			var unow = UtcDateTime.Now;
			var now = DateTime.UtcNow;
			sw.Stop();
			Assert.Equal(now, unow.DateTime, new TimeSpan(sw.ElapsedTicks));
		}
		[Fact]
		public static void DateTimeSimilarity()
		{
			Assert.Equal(new UtcDateTime(2000, 1, 1), new UtcDateTime(2000, 1, 1, 2, 3, 4).Date);
			var dt = DateTime.UtcNow;
			var udt = UtcDateTime.FromDateTime(dt);
			Assert.Equal(dt.ToLocalTime(), udt.LocalDateTime);
			Assert.Equal(dt.TimeOfDay, udt.TimeOfDay);
			Assert.Equal(dt.TimeOfDay, udt.Time.ToTimeSpan());
			Assert.Equal(dt.DayOfWeek, udt.DayOfWeek);
		}
		[Fact]
		public static void IsoWeekDay()
		{
			Assert.Equal(IsoDayOfWeek.Monday, new UtcDateTime(2000, 1, 3).IsoDayOfWeek);
			Assert.Equal(IsoDayOfWeek.Tuesday, new UtcDateTime(2000, 1, 4).IsoDayOfWeek);
			Assert.Equal(IsoDayOfWeek.Wednesday, new UtcDateTime(2000, 1, 5).IsoDayOfWeek);
			Assert.Equal(IsoDayOfWeek.Thursday, new UtcDateTime(2000, 1, 6).IsoDayOfWeek);
			Assert.Equal(IsoDayOfWeek.Friday, new UtcDateTime(2000, 1, 7).IsoDayOfWeek);
			Assert.Equal(IsoDayOfWeek.Saturday, new UtcDateTime(2000, 1, 8).IsoDayOfWeek);
			Assert.Equal(IsoDayOfWeek.Sunday, new UtcDateTime(2000, 1, 9).IsoDayOfWeek);
		}
	}
}
