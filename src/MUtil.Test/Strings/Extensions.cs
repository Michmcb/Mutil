namespace MUtil.Test.Strings;

using System;

public static class Extensions
{
	[Fact]
	public static void StartsWith()
	{
		Assert.Equal("/hello", "hello".EnsureStartsWith('/'));
		Assert.Equal("/hello", "/hello".EnsureStartsWith('/'));
		Assert.Equal("/hello", "hello".EnsureStartsWith("/"));
		Assert.Equal("/hello", "/hello".EnsureStartsWith("/"));
		Assert.Equal("///hello", "hello".EnsureStartsWith("///"));
	}
	[Fact]
	public static void EndsWith()
	{
		Assert.Equal("hello/", "hello".EnsureEndsWith('/'));
		Assert.Equal("hello/", "hello/".EnsureEndsWith('/'));
		Assert.Equal("hello/", "hello".EnsureEndsWith("/"));
		Assert.Equal("hello/", "hello/".EnsureEndsWith("/"));
		Assert.Equal("hello///", "hello".EnsureEndsWith("///"));
	}
	[Fact]
	public static void Truncate()
	{
		Assert.Equal("12345", "123456789".Truncate(5));
		Assert.Equal("1234", "1234".Truncate(5));

		Assert.Equal("12345", "123456789".AsSpan().Truncate(5));
		Assert.Equal("1234", "1234".AsSpan().Truncate(5));

		Span<char> slong = new char[] { '1', '2', '3', '4', '5', '6', '7', '8', '9' };
		Span<char> smed = new char[] { '1', '2', '3', '4', '5' };
		Span<char> sshort = new char[] { '1', '2', '3' };
		Assert.Equal(smed, slong.Truncate(5));
		Assert.Equal(sshort, sshort.Truncate(5));
	}
}
