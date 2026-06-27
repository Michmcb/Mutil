namespace MUtil.Test.Dates.Tz
{
	using MUtil.Dates;
	using System;
	using Xunit;

	public static class ToString
	{
		[Fact]
		public static void Default()
		{
			Assert.Equal("+10:30", Tz.TryCreate(10, 30).ValueOrThrow(_ => throw new Exception()).ToString());
			Assert.Equal("+09:30", Tz.TryCreate(10, -30).ValueOrThrow(_ => throw new Exception()).ToString());
			Assert.Equal("-09:30", Tz.TryCreate(-10, 30).ValueOrThrow(_ => throw new Exception()).ToString());
			Assert.Equal("-10:30", Tz.TryCreate(-10, -30).ValueOrThrow(_ => throw new Exception()).ToString());

			Assert.Equal("+10:30", Tz.TryCreate(10, 30).ValueOrThrow(_ => throw new Exception()).ToString(true));
			Assert.Equal("+09:30", Tz.TryCreate(10, -30).ValueOrThrow(_ => throw new Exception()).ToString(true));
			Assert.Equal("-09:30", Tz.TryCreate(-10, 30).ValueOrThrow(_ => throw new Exception()).ToString(true));
			Assert.Equal("-10:30", Tz.TryCreate(-10, -30).ValueOrThrow(_ => throw new Exception()).ToString(true));

			Assert.Equal("+1030", Tz.TryCreate(10, 30).ValueOrThrow(_ => throw new Exception()).ToString(false));
			Assert.Equal("+0930", Tz.TryCreate(10, -30).ValueOrThrow(_ => throw new Exception()).ToString(false));
			Assert.Equal("-0930", Tz.TryCreate(-10, 30).ValueOrThrow(_ => throw new Exception()).ToString(false));
			Assert.Equal("-1030", Tz.TryCreate(-10, -30).ValueOrThrow(_ => throw new Exception()).ToString(false));
		}
		[Fact]
		public static void Write()
		{
			Tz t = new(3, 10);
			Span<char> s1 = stackalloc char[5];
			Span<char> s2 = stackalloc char[6];
			Assert.Equal(5, t.TryFormat(s1, false));
			Assert.Equal(6, t.TryFormat(s2, true));
			Assert.Equal(s1, "+0310");
			Assert.Equal(s2, "+03:10");

			Assert.Equal(-5, t.TryFormat(default, false));
			Assert.Equal(-6, t.TryFormat(default, true));
		}
	}
}
