namespace MUtil.Test
{
	using Xunit;

	public static class ParseTest
	{
		[Fact]
		public static void LatinIntWorks()
		{
			Assert.Equal(1234567890, Parse.Int32Latin("1234567890").ValueOr(0));
			Assert.Equal(987654321, Parse.Int32Latin("0987654321").ValueOr(0));
			Assert.Equal(2147483647, Parse.Int32Latin("2147483647").ValueOr(0));
		}
		[Fact]
		public static void LatinIntFails()
		{
			Assert.Equal("String is longer than 10, which is too large for an Int32 to hold: 12345678901234567890", Parse.Int32Latin("12345678901234567890").ErrorOr(null));
			Assert.Equal("Found a non-latin digit in the string: 123abc", Parse.Int32Latin("123abc").ErrorOr(null));
			Assert.Equal("Found a non-latin digit in the string: 123#bc", Parse.Int32Latin("123#bc").ErrorOr(null));
			Assert.Equal("Value overflowed. String: 9999999999", Parse.Int32Latin("9999999999").ErrorOr(null));
			Assert.Equal("Value overflowed. String: 2147483648", Parse.Int32Latin("2147483648").ErrorOr(null));
		}
	}
}
