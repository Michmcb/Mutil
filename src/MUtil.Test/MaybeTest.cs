namespace MUtil.Test
{
	using System;
	using Xunit;
	public static class MaybeTest
	{
		[Fact]
		public static void Ok()
		{
			Assert.True(new Maybe<int, bool>(1).Ok);
			Assert.False(new Maybe<int, bool>(true).Ok);
			Assert.True(Maybe<int, int>.Value(3).Ok);
			Assert.False(Maybe<int, int>.Error(5).Ok);
		}
		[Fact]
		public static void ValueOr()
		{
			Assert.Equal(1, new Maybe<int, string>(1).ValueOr(2));
			Assert.Equal(1, new Maybe<int, string>(1).ValueOrThrow(_ => throw new Exception()));
			Assert.Equal(2, new Maybe<int, string>("foo").ValueOr(2));
			Assert.Throws<Exception>(() => new Maybe<int, string>("foo").ValueOrThrow(_ => throw new Exception()));

			Assert.Equal(1, new Maybe<int, Exception>(1).ValueOrException());
		}
		[Fact]
		public static void ErrorOr()
		{
			Assert.Equal("bar", new Maybe<int, string>(1).ErrorOr("bar"));
			Assert.Equal("foo", new Maybe<int, string>("foo").ErrorOr("bar"));
		}
		[Fact]
		public static void Success()
		{
			Maybe<int, string> m1 = 1;
			Assert.True(m1.Success(out int val1, out _));
			Assert.Equal(1, val1);

			Maybe<int, string> m2 = 2;
			Assert.True(m2.Success(out int val2, out string? error2));
			Assert.Equal(2, val2);
			Assert.Null(error2);

			Maybe<int, string> m3 = "foo";
			Assert.False(m3.Success(out int val3, out _));
			Assert.Equal(0, val3);

			Maybe<int, string> m4 = "bar";
			Assert.False(m4.Success(out int val4, out string? error4));
			Assert.Equal(0, val4);
			Assert.Equal("bar", error4);
		}
		[Fact]
		public static void String()
		{
			Assert.Equal("1", new Maybe<int, string>(1).ToString());
			Assert.Equal("foo", new Maybe<int, string>("foo").ToString());
			Assert.Null(new Maybe<object?, string>((object?)null).ToString());
			Assert.Null(new Maybe<object, string?>((string?)null).ToString());
		}
		[Fact]
		public static void ComparisonThrows()
		{
			Maybe<int, string> m1 = 1;
			Maybe<int, string> m2 = "bad";
			Assert.Throws<InvalidOperationException>(() => m1 == m2);
			Assert.Throws<InvalidOperationException>(() => m1 != m2);
			Assert.Throws<InvalidOperationException>(() => m1.Equals(m2));
			Assert.Throws<InvalidOperationException>(() => m1.GetHashCode());
		}
		[Fact]
		public static void ValueOrException()
		{
			Maybe<int, string> m1 = 1;
			Maybe<int, string> m2 = "bad";
			Assert.Equal(1, m1.ValueOrThrow(_ => throw new Exception()));
			Assert.Throws<Exception>(() => m2.ValueOrThrow(_ => throw new Exception()));

			Maybe<int, Exception> m3 = new Exception("foo");
			Assert.Throws<Exception>(() => m3.ValueOrException());
		}
	}
}
