namespace MUtil.Test.Dates.Tz
{
	using MUtil.Dates;
	using Xunit;

	public static class TryCreate
	{
		[Fact]
		public static void Valid()
		{
			Tz tz = Tz.TryCreate(10, 30).ValueOr(default);
			Assert.Equal(10, tz.Hours);
			Assert.Equal(30, tz.Minutes);

			tz = Tz.TryCreate(-10, -30).ValueOr(default);
			Assert.Equal(-10, tz.Hours);
			Assert.Equal(-30, tz.Minutes);
		}
		[Fact]
		public static void Invalid()
		{
			Assert.Equal("Timezone component(s) out of range. Hours: 15 Minutes: 0 (Parameter 'hours')", Tz.TryCreate(15, 0).ErrorOr(default).Message);
			Assert.Equal("Timezone component(s) out of range. Hours: 14 Minutes: 30", Tz.TryCreate(14, 30).ErrorOr(default).Message);
			Assert.Equal("Timezone component(s) out of range. Hours: -20 Minutes: 0 (Parameter 'hours')", Tz.TryCreate(-20, 0).ErrorOr(default).Message);
			Assert.Equal("Timezone component(s) out of range. Hours: 10 Minutes: 999 (Parameter 'minutes')", Tz.TryCreate(10, 999).ErrorOr(default).Message);
		}
	}
}
