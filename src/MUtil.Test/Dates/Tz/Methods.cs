namespace MUtil.Test.Dates.Tz;

using MUtil.Dates;
using Xunit;

public static class Methods
{
	[Fact]
	public static void GetAbsoluteParts()
	{
		Tz tz1 = new(6, 45);
		tz1.GetAbsoluteParts(out int h1, out int m1, out bool p1);
		Assert.Equal(6, h1);
		Assert.Equal(45, m1);
		Assert.True(p1);

		Tz tz2 = new(-5, -20);
		tz2.GetAbsoluteParts(out int h2, out int m2, out bool p2);
		Assert.Equal(5, h2);
		Assert.Equal(20, m2);
		Assert.False(p2);
	}
	[Fact]
	public static void AsTimeSpan()
	{
		Tz tz1 = new(6, 45);
		var ts1 = tz1.AsTimeSpan();
		Assert.Equal(6, ts1.Hours);
		Assert.Equal(45, ts1.Minutes);
		Assert.Equal(0, ts1.Seconds);

		Tz tz2 = new(-5, -20);
		var ts2 = tz2.AsTimeSpan();
		Assert.Equal(-5, ts2.Hours);
		Assert.Equal(-20, ts2.Minutes);
		Assert.Equal(0, ts2.Seconds);

		Tz tz3 = new(-5, 20);
		var ts3 = tz3.AsTimeSpan();
		Assert.Equal(-4, ts3.Hours);
		Assert.Equal(-40, ts3.Minutes);
		Assert.Equal(0, ts3.Seconds);
	}
}
