namespace MUtil.Test.Dates.Rfc3339Parser
{
	using MUtil.Dates;
	using System;
	using Xunit;

	public static class Parse
	{
		private static Exception Throw(string arg)
		{
			return new Exception(arg);
		}
		private static void CheckOk(string s, DateTimeOffset expected, bool truncateFractional = false, bool allowSpaceInsteadOfT = false, Tz? localTimezone = null)
		{
			var p = new Rfc3339Parser(truncateFractional, allowSpaceInsteadOfT, localTimezone);
			DateTimeOffset actual1 = p.ParseAsDateTimeOffset(s).ValueOrThrow(Throw);
			DateTime actual2 = p.ParseAsDateTime(s).ValueOrThrow(Throw);
			UtcDateTime actual3 = p.ParseAsUtcDateTime(s).ValueOrThrow(Throw);
			Assert.Equal(expected, actual1);
			Assert.Equal(expected.ToUniversalTime().DateTime, actual2);
			Assert.Equal(UtcDateTime.FromDateTimeOffset(expected), actual3);
		}
		private static void CheckBad(string s, string expected, bool truncateFractional, bool allowSpaceInsteadOfT)
		{
			var p = new Rfc3339Parser(truncateFractional, allowSpaceInsteadOfT);
			expected = string.Concat("Could not parse the string \"", s, "\" because: ", expected);
			Assert.Equal(expected, p.ParseAsDateTimeOffset(s).ErrorOr(null));
			Assert.Equal(expected, p.ParseAsDateTime(s).ErrorOr(null));
			Assert.Equal(expected, p.ParseAsUtcDateTime(s).ErrorOr(null));
		}
		[Fact]
		public static void Ok()
		{
			TimeSpan tzPlus10 = new(10, 0, 0);
			TimeSpan tzMinus10 = new(-10, 0, 0);
			CheckOk("1234-05-15T10:20:30Z", new DateTimeOffset(1234, 5, 15, 10, 20, 30, default), false, false);
			CheckOk("1234-05-15T10:20:30.1Z", new DateTimeOffset(1234, 5, 15, 10, 20, 30, 100, default), false, false);
			CheckOk("1234-05-15T10:20:30.12Z", new DateTimeOffset(1234, 5, 15, 10, 20, 30, 120, default), false, false);
			CheckOk("1234-05-15T10:20:30.123Z", new DateTimeOffset(1234, 5, 15, 10, 20, 30, 123, default), false, false);
			CheckOk("1234-05-15T10:20:30.1234Z", new DateTimeOffset(1234, 5, 15, 10, 20, 30, 123, 400, default), false, false);
			CheckOk("1234-05-15T10:20:30.12345Z", new DateTimeOffset(1234, 5, 15, 10, 20, 30, 123, 450, default), false, false);
			CheckOk("1234-05-15T10:20:30.123456Z", new DateTimeOffset(1234, 5, 15, 10, 20, 30, 123, 456, default), false, false);
			CheckOk("1234-05-15T10:20:30.1234567Z", new DateTimeOffset(1234, 5, 15, 10, 20, 30, 123, 456, default).AddTicks(7), false, false);
			CheckOk("1234-05-15T10:20:30+10:00", new DateTimeOffset(1234, 5, 15, 10, 20, 30, tzPlus10), false, false);
			CheckOk("1234-05-15T10:20:30.3+10:00", new DateTimeOffset(1234, 5, 15, 10, 20, 30, 300, tzPlus10), false, false);
			CheckOk("1234-05-15T10:20:30.32+10:00", new DateTimeOffset(1234, 5, 15, 10, 20, 30, 320, tzPlus10), false, false);
			CheckOk("1234-05-15T10:20:30.321+10:00", new DateTimeOffset(1234, 5, 15, 10, 20, 30, 321, tzPlus10), false, false);
			CheckOk("1234-05-15T10:20:30-10:00", new DateTimeOffset(1234, 5, 15, 10, 20, 30, 0, tzMinus10), false, false);
			CheckOk("1234-05-15T10:20:30.4-10:00", new DateTimeOffset(1234, 5, 15, 10, 20, 30, 400, tzMinus10), false, false);
			CheckOk("1234-05-15T10:20:30.45-10:00", new DateTimeOffset(1234, 5, 15, 10, 20, 30, 450, tzMinus10), false, false);
			CheckOk("1234-05-15T10:20:30.456-10:00", new DateTimeOffset(1234, 5, 15, 10, 20, 30, 456, tzMinus10), false, false);

			CheckOk("1234-05-15 10:20:30.456-10:00", new DateTimeOffset(1234, 5, 15, 10, 20, 30, 456, tzMinus10), truncateFractional: false, allowSpaceInsteadOfT: true);
			CheckOk("1234-05-15T10:20:30.1234567890123456789-10:00", new DateTimeOffset(1234, 5, 15, 10, 20, 30, 123, 456, tzMinus10).AddTicks(7), truncateFractional: true, allowSpaceInsteadOfT: false);
			CheckOk("1234-05-15T10:20:30.456", new DateTimeOffset(1234, 5, 15, 10, 20, 30, 456, new TimeSpan(5, 0, 0)), localTimezone: new Tz(5, 0));
		}
		[Fact]
		public static void Fail()
		{
			CheckBad("abc", "String is too short to be a valid RFC3339 string", false, false);
			CheckBad("1234x05-15T10:20:30Z", "Separator at index 4 must be dash (-)", false, false);
			CheckBad("1234-05x15T10:20:30Z", "Separator at index 7 must be dash (-)", false, false);
			CheckBad("1234-05-15x10:20:30Z", "Separator at index 10 must be T", false, false);
			CheckBad("1234-05-15x10:20:30Z", "Separator at index 10 must be T or space", false, allowSpaceInsteadOfT: true);
			CheckBad("1234-05-15T10x20:30Z", "Separator at index 13 must be colon (:)", false, false);
			CheckBad("1234-05-15T10:20x30Z", "Separator at index 16 must be colon (:)", false, false);

			CheckBad("1x34-05-15T10:20:30Z", "Failed to parse year because Found a non-latin digit in the string: 1x34", false, false);
			CheckBad("1234-x5-15T10:20:30Z", "Failed to parse month because Found a non-latin digit in the string: x5", false, false);
			CheckBad("1234-05-x5T10:20:30Z", "Failed to parse day because Found a non-latin digit in the string: x5", false, false);
			CheckBad("1234-05-15T1x:20:30Z", "Failed to parse hour because Found a non-latin digit in the string: 1x", false, false);
			CheckBad("1234-05-15T10:2x:30Z", "Failed to parse minute because Found a non-latin digit in the string: 2x", false, false);
			CheckBad("1234-05-15T10:20:3xZ", "Failed to parse second because Found a non-latin digit in the string: 3x", false, false);

			CheckBad("1234-05-15T10:20:30.Z", "Fractional separator was found but no fractional seconds were found", false, false);
			CheckBad("1234-05-15T10:20:30F", "Timezone designator is not Z, +, or -", false, false);

			CheckBad("1234-05-15T10:20:30.1234567890123456789-10:00", "Too many digits for fractional seconds, precision would be lost", truncateFractional: false, allowSpaceInsteadOfT: false);

			CheckBad("1234-05-15T10:20:30.123", "Found end of string when trying to parse timezone", false, false);

			CheckBad("1234-05-15T10:20:30.123Z1", "String has Z as a timezone, but has extra chars following the end of the string", false, false);
			CheckBad("1234-05-15T10:20:30.123+1", "String has +/- as a timezone, but does not have exactly 5 chars (HH:mm) following the +/-", false, false);
			CheckBad("1234-05-15T10:20:30.123+10x00", "Separator for timezone must be colon (:)", false, false);

			CheckBad("1234-05-15T10:20:30.123+1x:00", "Failed to parse timezone hours because Found a non-latin digit in the string: 1x", false, false);
			CheckBad("1234-05-15T10:20:30.123+10:x0", "Failed to parse timezone minutes because Found a non-latin digit in the string: x0", false, false);

			CheckBad("1234-05-15T10:20:30.123+99:00", "Timezone component(s) out of range. Hours: 99 Minutes: 0", false, false);
			CheckBad("1234-05-15T10:20:30.123-99:00", "Timezone component(s) out of range. Hours: -99 Minutes: 0", false, false);

			CheckBad("1234-05-15T10:20:30.123+10:99", "Timezone component(s) out of range. Hours: 10 Minutes: 99", false, false);

			CheckBad("0000-05-15T10:20:30.321+10:00", "Year must be at least 1 and at most 9999, but was 0", false, false);
			CheckBad("1234-99-15T10:20:30.321+10:00", "Month must be at least 1 and at most 12, but was 99", false, false);
			CheckBad("1234-00-15T10:20:30.321+10:00", "Month must be at least 1 and at most 12, but was 0", false, false);
			CheckBad("1234-05-00T10:20:30.321+10:00", "Day must be at least 1 and, for the provided month (5), at most 31, but was 0", false, false);
			CheckBad("1234-05-99T10:20:30.321+10:00", "Day must be at least 1 and, for the provided month (5), at most 31, but was 99", false, false);
			CheckBad("1234-02-31T10:20:30.321+10:00", "Day must be at least 1 and, for the provided month (2), at most 28, but was 31", false, false);
			CheckBad("1234-05-15T99:20:30.321+10:00", "Hour must be at least 0 and at most 23, but was 99", false, false);
			CheckBad("1234-05-15T10:99:30.321+10:00", "Minute must be at least 0 and at most 59, but was 99", false, false);
			CheckBad("1234-05-15T10:20:99.321+10:00", "Second must be at least 0 and at most 59, but was 99", false, false);
		}
	}
}
