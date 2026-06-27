namespace MUtil.Test
{
	using System;

	public static class FormattingTest
	{
		[Fact]
		public static void Format2()
		{
			int value = 89;
			uint uvalue = (uint)value;
			Span<char> str = stackalloc char[2];
			Formatting.Write2Digits(value, str);
			Assert.Equal("89", str);
			str.Clear();
			Formatting.Write2Digits(uvalue, str);
			Assert.Equal("89", str);
		}
		[Fact]
		public static void Format3()
		{
			int value = 946;
			uint uvalue = (uint)value;
			Span<char> str = stackalloc char[3];
			Formatting.Write3Digits(value, str);
			Assert.Equal("946", str);
			str.Clear();
			Formatting.Write3Digits(uvalue, str);
			Assert.Equal("946", str);
		}
		[Fact]
		public static void Format4()
		{
			int value = 4865;
			uint uvalue = (uint)value;
			Span<char> str = stackalloc char[4];
			Formatting.Write4Digits(value, str);
			Assert.Equal("4865", str);
			str.Clear();
			Formatting.Write4Digits(uvalue, str);
			Assert.Equal("4865", str);
		}
		[Fact]
		public static void Format5()
		{
			int value = 57445;
			uint uvalue = (uint)value;
			Span<char> str = stackalloc char[5];
			Formatting.Write5Digits(value, str);
			Assert.Equal("57445", str);
			str.Clear();
			Formatting.Write5Digits(uvalue, str);
			Assert.Equal("57445", str);
		}
		[Fact]
		public static void Format6()
		{
			int value = 157415;
			uint uvalue = (uint)value;
			Span<char> str = stackalloc char[6];
			Formatting.Write6Digits(value, str);
			Assert.Equal("157415", str);
			str.Clear();
			Formatting.Write6Digits(uvalue, str);
			Assert.Equal("157415", str);
		}
		[Fact]
		public static void Format7()
		{
			int value = 4685651;
			uint uvalue = (uint)value;
			Span<char> str = stackalloc char[7];
			Formatting.Write7Digits(value, str);
			Assert.Equal("4685651", str);
			str.Clear();
			Formatting.Write7Digits(uvalue, str);
			Assert.Equal("4685651", str);
		}
	}
}
