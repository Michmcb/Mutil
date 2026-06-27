namespace MUtil.Test.Dates.UtcDateTime
{
	using MUtil.Dates;
	using System;
	using System.Text;

	public static class Formatting
	{
		[Fact]
		public static void Rfc3339String()
		{
			UtcDateTime udt = new UtcDateTime(1970, 1, 2, 3, 4, 5, 123, 456).AddTicks(7);
			Assert.Equal("1970-01-02T03:04:05.123Z", udt.ToString());
		}
		[Fact]
		public static void DateTimeString()
		{
			UtcDateTime udt = new UtcDateTime(1970, 1, 2, 3, 4, 5, 123, 456).AddTicks(7);

			// Yeah...whatever, I mean, it calls through to DateTime
			Assert.Equal(udt.DateTime.ToString(), udt.ToString(null, null));
			Assert.Equal(udt.DateTime.ToString("dd MMMM yyyy"), udt.ToString("dd MMMM yyyy"));
			Assert.Equal(udt.DateTime.ToString("dd MMMM yyyy", null), udt.ToString("dd MMMM yyyy", null));
			CheckTryFormat(udt.DateTime.ToString("yyyy MMMM dddd"), udt, "yyyy MMMM dddd");
			CheckTryFormat(Encoding.UTF8.GetBytes(udt.DateTime.ToString("yyyy MMMM dddd")), udt, "yyyy MMMM dddd");
		}
		private static void CheckTryFormat(string expected, UtcDateTime udt, ReadOnlySpan<char> format)
		{
			Span<char> str = stackalloc char[expected.Length];
			Assert.True(udt.TryFormat(str, out int w, format, null));
			Assert.Equal(str.Length, w);
			Assert.Equal(expected, str);
		}
		private static void CheckTryFormat(ReadOnlySpan<byte> expected, UtcDateTime udt, ReadOnlySpan<char> format)
		{
			Span<byte> str = stackalloc byte[expected.Length];
			Assert.True(udt.TryFormat(str, out int w, format, null));
			Assert.Equal(str.Length, w);
			Assert.Equal(expected, str);
		}
	}
}
