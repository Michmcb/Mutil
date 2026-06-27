namespace MUtil.Test.Dates.Tz
{
	using MUtil.Dates;
	using System;
	using Xunit;

	public static class FromTimeSpan
	{
		[Fact]
		public static void Valid()
		{
			Tz tz = Tz.FromTimeSpan(new TimeSpan(10, 30, 0));
			Assert.Equal(10, tz.Hours);
			Assert.Equal(30, tz.Minutes);

			tz = Tz.FromTimeSpan(new TimeSpan(-10, -30, 0));
			Assert.Equal(-10, tz.Hours);
			Assert.Equal(-30, tz.Minutes);
		}
		[Fact]
		public static void Invalid()
		{
			Assert.Throws<ArgumentException>(() => Tz.FromTimeSpan(new TimeSpan(10, 0, 30)));
			Assert.Throws<ArgumentOutOfRangeException>(() => Tz.FromTimeSpan(new TimeSpan(15, 0, 0)));
			Assert.Throws<ArgumentOutOfRangeException>(() => Tz.FromTimeSpan(new TimeSpan(14, 30, 0)));
			Assert.Throws<ArgumentOutOfRangeException>(() => Tz.FromTimeSpan(new TimeSpan(10, 999, 0)));
			Assert.Throws<ArgumentOutOfRangeException>(() => Tz.FromTimeSpan(new TimeSpan(-20, 0, 0)));
		}
	}
}
