namespace MUtil.Test.Dates.DateTimeFormatter
{
	using MUtil.Dates;
	using System;

	public static class FormatDateTimes
	{
		[Fact]
		public static void TryFormatUtcDateTime()
		{
			DateTimeFormatter local = new(TimeZoneType.Local, 0);
			DateTimeFormatter full = new(TimeZoneType.Full, 0);
			DateTimeFormatter utc = new(TimeZoneType.Utc, 0);

			Span<char> empty = default;
			int len;

			// For UtcDateTime, we pass in the UTC time and it gets converted to a specific timezone
			len = local.TryFormat(new UtcDateTime(2000, 1, 2, 3, 4, 5, 678, 901).AddTicks(2), new Tz(2, 0), ref empty);
			Assert.Equal(local.LengthRequired, -len);
			Span<char> dest1 = stackalloc char[-len];
			len = local.TryFormat(new UtcDateTime(2000, 1, 2, 3, 4, 5, 678, 901).AddTicks(2), new Tz(2, 0), ref dest1);
			Assert.Equal(len, dest1.Length);
			Assert.Equal("2000-01-02T05:04:05", dest1);

			len = full.TryFormat(new UtcDateTime(2000, 1, 2, 3, 4, 5, 678, 901).AddTicks(2), new Tz(2, 0), ref empty);
			Assert.Equal(full.LengthRequired, -len);
			Span<char> dest2 = stackalloc char[-len];
			len = full.TryFormat(new UtcDateTime(2000, 1, 2, 3, 4, 5, 678, 901).AddTicks(2), new Tz(2, 0), ref dest2);
			Assert.Equal(len, dest2.Length);
			Assert.Equal("2000-01-02T05:04:05+02:00", dest2);

			len = utc.TryFormat(new UtcDateTime(2000, 1, 2, 3, 4, 5, 678, 901).AddTicks(2), new Tz(2, 0), ref empty);
			Assert.Equal(utc.LengthRequired, -len);
			Span<char> dest3 = stackalloc char[-len];
			len = utc.TryFormat(new UtcDateTime(2000, 1, 2, 3, 4, 5, 678, 901).AddTicks(2), new Tz(2, 0), ref dest3);
			Assert.Equal(len, dest3.Length);
			Assert.Equal("2000-01-02T03:04:05Z", dest3);
		}
		[Fact]
		public static void TryFormatDateTimeOffset()
		{
			DateTimeFormatter local = new(TimeZoneType.Local, 0);
			DateTimeFormatter full = new(TimeZoneType.Full, 0);
			DateTimeFormatter utc = new(TimeZoneType.Utc, 0);

			TimeSpan tz2 = new(2, 0, 0);
			Span<char> empty = default;
			int len;

			// For DateTimeOffset, it is in a specific timezone, so it is rendered as such or converted to UTC; the opposite of UtcDateTime
			len = local.TryFormat(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, tz2).AddTicks(2), ref empty);
			Assert.Equal(local.LengthRequired, -len);
			Span<char> dest1 = stackalloc char[-len];
			len = local.TryFormat(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, tz2).AddTicks(2), ref dest1);
			Assert.Equal(len, dest1.Length);
			Assert.Equal("2000-01-02T03:04:05", dest1);

			len = full.TryFormat(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, tz2).AddTicks(2), ref empty);
			Assert.Equal(full.LengthRequired, -len);
			Span<char> dest2 = stackalloc char[-len];
			len = full.TryFormat(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, tz2).AddTicks(2), ref dest2);
			Assert.Equal(len, dest2.Length);
			Assert.Equal("2000-01-02T03:04:05+02:00", dest2);

			len = utc.TryFormat(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, tz2).AddTicks(2), ref empty);
			Assert.Equal(utc.LengthRequired, -len);
			Span<char> dest3 = stackalloc char[-len];
			len = utc.TryFormat(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, tz2).AddTicks(2), ref dest3);
			Assert.Equal(len, dest3.Length);
			Assert.Equal("2000-01-02T01:04:05Z", dest3);
		}
		[Fact]
		public static void UtcDateTimeFormatting()
		{
			// UTC should render exactly as is when the timezone type is also UTC, but otherwise it should zone the UTC time to the provided timezone
			Assert.Equal("2000-01-02T05:04:05", new DateTimeFormatter(TimeZoneType.Local, 0).Format(new UtcDateTime(2000, 1, 2, 3, 4, 5, 678, 901).AddTicks(2), new Tz(2, 0)));
			Assert.Equal("2000-01-02T05:04:05+02:00", new DateTimeFormatter(TimeZoneType.Full, 0).Format(new UtcDateTime(2000, 1, 2, 3, 4, 5, 678, 901).AddTicks(2), new Tz(2, 0)));
			Assert.Equal("2000-01-02T03:04:05Z", new DateTimeFormatter(TimeZoneType.Utc, 0).Format(new UtcDateTime(2000, 1, 2, 3, 4, 5, 678, 901).AddTicks(2), new Tz(2, 0)));

			Assert.Equal("2000-01-02T05:04:05", new DateTimeFormatter(TimeZoneType.Local, 0).Format(new UtcDateTime(2000, 1, 2, 3, 4, 5, 678, 901).AddTicks(2), new TimeSpan(2, 0, 0)));
			Assert.Equal("2000-01-02T05:04:05+02:00", new DateTimeFormatter(TimeZoneType.Full, 0).Format(new UtcDateTime(2000, 1, 2, 3, 4, 5, 678).AddTicks(2), new TimeSpan(2, 0, 0)));
			Assert.Equal("2000-01-02T03:04:05Z", new DateTimeFormatter(TimeZoneType.Utc, 0).Format(new UtcDateTime(2000, 1, 2, 3, 4, 5, 678, 901).AddTicks(2), new TimeSpan(2, 0, 0)));
		}
		[Fact]
		public static void DateTimeFormatting()
		{
			// Unspecified should just render exactly what we give it, no assumptions
			Assert.Equal("2000-01-02T03:04:05", new DateTimeFormatter(TimeZoneType.Local, 0).Format(new DateTime(2000, 1, 2, 3, 4, 5, 678, 901, DateTimeKind.Unspecified).AddTicks(2), new Tz(2, 0)));
			Assert.Equal("2000-01-02T03:04:05+02:00", new DateTimeFormatter(TimeZoneType.Full, 0).Format(new DateTime(2000, 1, 2, 3, 4, 5, 678, 901, DateTimeKind.Unspecified).AddTicks(2), new Tz(2, 0)));
			Assert.Equal("2000-01-02T03:04:05Z", new DateTimeFormatter(TimeZoneType.Utc, 0).Format(new DateTime(2000, 1, 2, 3, 4, 5, 678, 901, DateTimeKind.Unspecified).AddTicks(2), new Tz(2, 0)));

			Assert.Equal("2000-01-02T03:04:05", new DateTimeFormatter(TimeZoneType.Local, 0).Format(new DateTime(2000, 1, 2, 3, 4, 5, 678, 901, DateTimeKind.Unspecified).AddTicks(2), new TimeSpan(2, 0, 0)));
			Assert.Equal("2000-01-02T03:04:05+02:00", new DateTimeFormatter(TimeZoneType.Full, 0).Format(new DateTime(2000, 1, 2, 3, 4, 5, 678, 901, DateTimeKind.Unspecified).AddTicks(2), new TimeSpan(2, 0, 0)));
			Assert.Equal("2000-01-02T03:04:05Z", new DateTimeFormatter(TimeZoneType.Utc, 0).Format(new DateTime(2000, 1, 2, 3, 4, 5, 678, 901, DateTimeKind.Unspecified).AddTicks(2), new TimeSpan(2, 0, 0)));

			// UTC should render exactly as is when the timezone type is also UTC, but otherwise it should zone the UTC time to the provided timezone
			Assert.Equal("2000-01-02T05:04:05", new DateTimeFormatter(TimeZoneType.Local, 0).Format(new DateTime(2000, 1, 2, 3, 4, 5, 678, 901, DateTimeKind.Utc).AddTicks(2), new Tz(2, 0)));
			Assert.Equal("2000-01-02T05:04:05+02:00", new DateTimeFormatter(TimeZoneType.Full, 0).Format(new DateTime(2000, 1, 2, 3, 4, 5, 678, 901, DateTimeKind.Utc).AddTicks(2), new Tz(2, 0)));
			Assert.Equal("2000-01-02T03:04:05Z", new DateTimeFormatter(TimeZoneType.Utc, 0).Format(new DateTime(2000, 1, 2, 3, 4, 5, 678, 901, DateTimeKind.Utc).AddTicks(2), new Tz(2, 0)));

			Assert.Equal("2000-01-02T05:04:05", new DateTimeFormatter(TimeZoneType.Local, 0).Format(new DateTime(2000, 1, 2, 3, 4, 5, 678, 901, DateTimeKind.Utc).AddTicks(2), new TimeSpan(2, 0, 0)));
			Assert.Equal("2000-01-02T05:04:05+02:00", new DateTimeFormatter(TimeZoneType.Full, 0).Format(new DateTime(2000, 1, 2, 3, 4, 5, 678, 901, DateTimeKind.Utc).AddTicks(2), new TimeSpan(2, 0, 0)));
			Assert.Equal("2000-01-02T03:04:05Z", new DateTimeFormatter(TimeZoneType.Utc, 0).Format(new DateTime(2000, 1, 2, 3, 4, 5, 678, 901, DateTimeKind.Utc).AddTicks(2), new TimeSpan(2, 0, 0)));

			// Local should be converted to the requisite timezone
			// UTC is pretty simple
			// Local/Full should be converted to the provided timezone

			var dtLocal = new DateTime(2000, 1, 2, 3, 4, 5, 678, 901, DateTimeKind.Local).AddTicks(2);
			// This should be the proper time, with the local offset removed, and the +2 offset added
			var dtUtc = dtLocal.ToUniversalTime();
			var expected = DateTime.SpecifyKind(dtUtc + new Tz(2, 0), DateTimeKind.Unspecified);
			var expectedStr = expected.ToString("yyyy-MM-dd'T'HH:mm:ss");

			Assert.Equal(expectedStr, new DateTimeFormatter(TimeZoneType.Local, 0).Format(dtLocal, new Tz(2, 0)));
			Assert.Equal(expectedStr + "+02:00", new DateTimeFormatter(TimeZoneType.Full, 0).Format(dtLocal, new Tz(2, 0)));
			Assert.Equal(dtUtc.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'"), new DateTimeFormatter(TimeZoneType.Utc, 0).Format(dtLocal, new Tz(2, 0)));
		}
		[Fact]
		public static void DateTimeOffsetFormatting()
		{
			Assert.Equal("2000-01-02T03:04:05+02:00", new DateTimeFormatter(TimeZoneType.Full, 0).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(2, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T03:04:05.6+02:00", new DateTimeFormatter(TimeZoneType.Full, 1).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(2, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T03:04:05.67+02:00", new DateTimeFormatter(TimeZoneType.Full, 2).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(2, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T03:04:05.678+02:00", new DateTimeFormatter(TimeZoneType.Full, 3).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(2, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T03:04:05.6789+02:00", new DateTimeFormatter(TimeZoneType.Full, 4).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(2, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T03:04:05.67890+02:00", new DateTimeFormatter(TimeZoneType.Full, 5).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(2, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T03:04:05.678901+02:00", new DateTimeFormatter(TimeZoneType.Full, 6).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(2, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T03:04:05.6789012+02:00", new DateTimeFormatter(TimeZoneType.Full, 7).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(2, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T03:04:05.67890120+02:00", new DateTimeFormatter(TimeZoneType.Full, 8).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(2, 0, 0)).AddTicks(2)));

			Assert.Equal("2000-01-02T03:04:05-01:00", new DateTimeFormatter(TimeZoneType.Full, 0).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(-1, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T03:04:05.6-01:00", new DateTimeFormatter(TimeZoneType.Full, 1).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(-1, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T03:04:05.67-01:00", new DateTimeFormatter(TimeZoneType.Full, 2).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(-1, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T03:04:05.678-01:00", new DateTimeFormatter(TimeZoneType.Full, 3).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(-1, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T03:04:05.6789-01:00", new DateTimeFormatter(TimeZoneType.Full, 4).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(-1, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T03:04:05.67890-01:00", new DateTimeFormatter(TimeZoneType.Full, 5).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(-1, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T03:04:05.678901-01:00", new DateTimeFormatter(TimeZoneType.Full, 6).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(-1, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T03:04:05.6789012-01:00", new DateTimeFormatter(TimeZoneType.Full, 7).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(-1, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T03:04:05.67890120-01:00", new DateTimeFormatter(TimeZoneType.Full, 8).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(-1, 0, 0)).AddTicks(2)));

			Assert.Equal("2000-01-02T03:04:05", new DateTimeFormatter(TimeZoneType.Local, 0).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(2, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T03:04:05.6", new DateTimeFormatter(TimeZoneType.Local, 1).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(2, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T03:04:05.67", new DateTimeFormatter(TimeZoneType.Local, 2).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(2, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T03:04:05.678", new DateTimeFormatter(TimeZoneType.Local, 3).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(2, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T03:04:05.6789", new DateTimeFormatter(TimeZoneType.Local, 4).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(2, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T03:04:05.67890", new DateTimeFormatter(TimeZoneType.Local, 5).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(2, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T03:04:05.678901", new DateTimeFormatter(TimeZoneType.Local, 6).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(2, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T03:04:05.6789012", new DateTimeFormatter(TimeZoneType.Local, 7).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(2, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T03:04:05.67890120", new DateTimeFormatter(TimeZoneType.Local, 8).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(2, 0, 0)).AddTicks(2)));

			Assert.Equal("2000-01-02T03:04:05", new DateTimeFormatter(TimeZoneType.Local, 0).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(-3, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T03:04:05.6", new DateTimeFormatter(TimeZoneType.Local, 1).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(-3, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T03:04:05.67", new DateTimeFormatter(TimeZoneType.Local, 2).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(-3, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T03:04:05.678", new DateTimeFormatter(TimeZoneType.Local, 3).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(-3, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T03:04:05.6789", new DateTimeFormatter(TimeZoneType.Local, 4).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(-3, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T03:04:05.67890", new DateTimeFormatter(TimeZoneType.Local, 5).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(-3, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T03:04:05.678901", new DateTimeFormatter(TimeZoneType.Local, 6).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(-3, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T03:04:05.6789012", new DateTimeFormatter(TimeZoneType.Local, 7).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(-3, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T03:04:05.67890120", new DateTimeFormatter(TimeZoneType.Local, 8).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(-3, 0, 0)).AddTicks(2)));

			Assert.Equal("2000-01-02T01:04:05Z", new DateTimeFormatter(TimeZoneType.Utc, 0).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(2, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T01:04:05.6Z", new DateTimeFormatter(TimeZoneType.Utc, 1).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(2, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T01:04:05.67Z", new DateTimeFormatter(TimeZoneType.Utc, 2).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(2, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T01:04:05.678Z", new DateTimeFormatter(TimeZoneType.Utc, 3).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(2, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T01:04:05.6789Z", new DateTimeFormatter(TimeZoneType.Utc, 4).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(2, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T01:04:05.67890Z", new DateTimeFormatter(TimeZoneType.Utc, 5).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(2, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T01:04:05.678901Z", new DateTimeFormatter(TimeZoneType.Utc, 6).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(2, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T01:04:05.6789012Z", new DateTimeFormatter(TimeZoneType.Utc, 7).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(2, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T01:04:05.67890120Z", new DateTimeFormatter(TimeZoneType.Utc, 8).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(2, 0, 0)).AddTicks(2)));

			Assert.Equal("2000-01-02T06:04:05Z", new DateTimeFormatter(TimeZoneType.Utc, 0).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(-3, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T06:04:05.6Z", new DateTimeFormatter(TimeZoneType.Utc, 1).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(-3, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T06:04:05.67Z", new DateTimeFormatter(TimeZoneType.Utc, 2).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(-3, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T06:04:05.678Z", new DateTimeFormatter(TimeZoneType.Utc, 3).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(-3, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T06:04:05.6789Z", new DateTimeFormatter(TimeZoneType.Utc, 4).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(-3, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T06:04:05.67890Z", new DateTimeFormatter(TimeZoneType.Utc, 5).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(-3, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T06:04:05.678901Z", new DateTimeFormatter(TimeZoneType.Utc, 6).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(-3, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T06:04:05.6789012Z", new DateTimeFormatter(TimeZoneType.Utc, 7).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(-3, 0, 0)).AddTicks(2)));
			Assert.Equal("2000-01-02T06:04:05.67890120Z", new DateTimeFormatter(TimeZoneType.Utc, 8).Format(new DateTimeOffset(2000, 1, 2, 3, 4, 5, 678, 901, new TimeSpan(-3, 0, 0)).AddTicks(2)));
		}
		[Fact]
		public static void BadTimezoneType()
		{
			Assert.Throws<ArgumentOutOfRangeException>(() => new DateTimeFormatter((TimeZoneType)(-1)));
		}
	}
}
