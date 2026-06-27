namespace MUtil.Test;
public static class NilTest
{
	[Fact]
	public static void Equality()
	{
		Nil a = default;
		Nil b = Nil.Inst;
		Assert.True(a.Equals(b));
		Assert.True(a.Equals((object)b));
		Assert.True(a == b);
		Assert.False(a != b);
		Assert.Equal(0, a.GetHashCode());
		Assert.Equal(0, b.GetHashCode());
	}
	[Fact]
	public static void Comparison()
	{
		Nil a = default;
		Nil b = Nil.Inst;
		Assert.Equal(0, a.CompareTo(b));
		Assert.False(a > b);
		Assert.True(a >= b);
		Assert.False(a < b);
		Assert.True(a <= b);
	}
	[Fact]
	public static void String()
	{
		Assert.Null(default(Nil).ToString());
		Assert.Null(Nil.Inst.ToString());
	}
}
