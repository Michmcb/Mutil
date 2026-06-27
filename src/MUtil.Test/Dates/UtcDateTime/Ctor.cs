namespace MUtil.Test.Dates.UtcDateTime
{
	using MUtil.Dates;
	using System;
	using Xunit;

	public static class Ctor
	{
		[Fact]
		public static void Millis()
		{
			Assert.Equal(12345, new UtcDateTime(12345).Ticks);
			Assert.Equal(0, new UtcDateTime(0).Ticks);
			Assert.Equal(DateTime.MaxValue.Ticks, new UtcDateTime(DateTime.MaxValue.Ticks).Ticks);
			Assert.Throws<ArgumentOutOfRangeException>(() => new UtcDateTime(DateTime.MaxValue.Ticks + 1));
			Assert.Throws<ArgumentOutOfRangeException>(() => new UtcDateTime(-1));
		}
		[Fact]
		public static void YearMonthDayHourMinuteSecondMillis()
		{
			Assert.Equal(0, new UtcDateTime(1, 1, 1, 0, 0, 0, 0).Ticks);
			Assert.Equal(DateTime.UnixEpoch.Ticks, new UtcDateTime(1970, 1, 1, 0, 0, 0, 0).Ticks);
			Assert.Equal(DateTime.MaxValue.Ticks, UtcDateTime.MaxValue.Ticks);
			// Micros and 100-nanosecond increments
			Assert.Equal(9999, DateTime.MaxValue.Ticks - new UtcDateTime(9999, 12, 31, 23, 59, 59, 999).Ticks);
		}
	}
}
