namespace MUtil.Test.Dates.DateParts;

using MUtil.Dates;
using System;

public static class Validate
{
	[Fact]
	public static void TicksOutOfRange()
	{
		Assert.Equal("Fractional part was out of range; in ticks, it is 10000000", new DateParts()
		{
			year = 1,
			month = 1,
			day = 1,
			hour = 1,
			minute = 1,
			second = 1,
			ticks = TimeSpan.TicksPerSecond,
		}.Validate());
		Assert.Equal("Fractional part was out of range; in ticks, it is -10000000", new DateParts()
		{
			year = 1,
			month = 1,
			day = 1,
			hour = 1,
			minute = 1,
			second = 1,
			ticks = -TimeSpan.TicksPerSecond,
		}.Validate());
	}
	[Fact]
	public static void OutOfRange()
	{
		DateParts dp = new()
		{
			year = 9999,
			month = 12,
			day = 31,
			hour = 23,
			minute = 59,
			second = 59,
			ticks = TimeSpan.TicksPerSecond - 1,
			tzh = -14,
			tzm = 0,
		};
		Assert.Null(dp.Validate());
	}
}
