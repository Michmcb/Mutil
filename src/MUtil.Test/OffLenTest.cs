namespace MUtil.Test;

using System;

public static class OffLenTest
{
	[Fact]
	public static void Ctor()
	{
		{
			OffLen o = new(1, 5);
			Assert.Equal(1, o.Offset);
			Assert.Equal(5, o.Length);
			Assert.Equal(6, o.End);
		}
		{
			OffLen o = new(1..6, 6);
			Assert.Equal(1, o.Offset);
			Assert.Equal(5, o.Length);
			Assert.Equal(6, o.End);
		}
		Assert.Throws<ArgumentOutOfRangeException>(() => new OffLen(1..6, 2));
	}
	[Fact]
	public static void Equality()
	{
		OffLen a1 = new(1, 5);
		OffLen a2 = new(1, 5);
		OffLen b = new(2, 3);
		Assert.True(a1.Equals(a2));
		Assert.False(a1.Equals(b));
		Assert.True(a1.Equals((object)a2));
		Assert.False(a1.Equals((object)b));
		Assert.False(a1.Equals(20));
		Assert.Equal(a1.GetHashCode(), a2.GetHashCode());
		Assert.NotEqual(a1.GetHashCode(), b.GetHashCode());
		Assert.True(a1 == a2);
		Assert.False(a1 == b);
		Assert.False(a1 != a2);
		Assert.True(a1 != b);
	}
	[Fact]
	public static void String()
	{
		var x = new Range(1, 5).ToString();
		OffLen a = new(1, 5);
		OffLen b = new(2, 7);
		Assert.Equal("1..6", a.ToString());
		Assert.Equal("2..9", b.ToString());
	}
	[Fact]
	public static void AsRange()
	{
		OffLen o = new(1, 5);
		Range r = o;
		(int Offset, int Length) = r.GetOffsetAndLength(10);
		Assert.Equal(Offset, o.Offset);
		Assert.Equal(Length, o.Length);
		Assert.Equal(r.End, o.End);
	}
	[Fact]
	public static void SliceSpan()
	{
		ReadOnlySpan<char> s = "foobarbaz";
		OffLen o = new(2, 4);
		Assert.Equal("obar", o.Slice(s));
		Assert.Equal("obar", s[(Range)o]);

		Span<char> s2 = "foobarbaz".ToCharArray();
		Assert.Equal("obar", o.Slice(s2));
		Assert.Equal("obar", s2[(Range)o]);
	}
	[Fact]
	public static void SliceMemory()
	{
		ReadOnlyMemory<char> s = "foobarbaz".ToCharArray();
		OffLen o = new(2, 4);
		Assert.Equal("obar".ToCharArray(), o.Slice(s));
		Assert.Equal("obar".ToCharArray(), s[(Range)o]);

		Memory<char> s2 = "foobarbaz".ToCharArray();
		Assert.Equal("obar".ToCharArray(), o.Slice(s2));
		Assert.Equal("obar".ToCharArray(), s2[(Range)o]);
	}
}
