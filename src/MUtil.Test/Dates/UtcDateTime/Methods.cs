namespace MUtil.Test.Dates.UtcDateTime
{
	using MUtil.Dates;
	using System;
	using Xunit;

	public static class Methods
	{
		[Fact]
		public static void DateTimeSimilarity()
		{
			var dt = DateTime.UtcNow;
			var dto = new DateTimeOffset(dt, default);
			var udt = UtcDateTime.FromDateTime(dt);

			TimeSpan ts = new(Random.Shared.Next(0, 10_000_000));
			Assert.Equal(dt.Add(ts), udt.Add(ts).DateTime);
			Assert.Equal(dt.Subtract(ts), udt.Subtract(ts).DateTime);

			Assert.Equal(dt + ts, (udt + ts).DateTime);
			Assert.Equal(dt - ts, (udt - ts).DateTime);

			TimeOnly to = TimeOnly.FromTimeSpan(ts);
			Assert.Equal(dt + ts, (udt + to).DateTime);
			Assert.Equal(dt - ts, (udt - to).DateTime);

			Assert.Equal(dt.Add(ts), udt.Add(ts).DateTime);
			Assert.Equal(dt.Subtract(ts), udt.Subtract(ts).DateTime);

			int amt = Random.Shared.Next(0, 1000);
			Assert.Equal(dt.AddYears(amt), udt.AddYears(amt).DateTime);
			Assert.Equal(dt.AddMonths(amt), udt.AddMonths(amt).DateTime);
			Assert.Equal(dt.AddDays(amt), udt.AddDays(amt).DateTime);
			Assert.Equal(dt.AddHours(amt), udt.AddHours(amt).DateTime);
			Assert.Equal(dt.AddMinutes(amt), udt.AddMinutes(amt).DateTime);
			Assert.Equal(dt.AddSeconds(amt), udt.AddSeconds(amt).DateTime);
			Assert.Equal(dt.AddMilliseconds(amt), udt.AddMilliseconds(amt).DateTime);
			Assert.Equal(dt.AddTicks(amt), udt.AddTicks(amt).DateTime);

			Assert.Equal(dto, udt.ToDateTimeOffset());
			Assert.Equal(dto, udt.ToDateTimeOffset(TimeSpan.Zero));
			Assert.Equal(new DateTimeOffset(dto.DateTime, new TimeSpan(10, 0, 0)), udt.ToDateTimeOffset(new TimeSpan(10, 0, 0)));
			Assert.Equal(DateOnly.FromDateTime(dt), udt.ToDateOnly());

			Assert.Equal(udt, UtcDateTime.FromDateTimeOffset(dto));
		}
		[Fact]
		public static void Truncate()
		{
			UtcDateTime dt = new(2020, 7, 14, 16, 24, 59, 129);
			Assert.Equal(dt, dt.Truncate(DateTimePart.Millisecond));
			Assert.Equal(new UtcDateTime(2020, 7, 14, 16, 24, 59), dt.Truncate(DateTimePart.Second));
			Assert.Equal(new UtcDateTime(2020, 7, 14, 16, 24, 0), dt.Truncate(DateTimePart.Minute));
			Assert.Equal(new UtcDateTime(2020, 7, 14, 16, 0, 0), dt.Truncate(DateTimePart.Hour));
			Assert.Equal(new UtcDateTime(2020, 7, 14, 0, 0, 0), dt.Truncate(DateTimePart.Day));
			Assert.Equal(new UtcDateTime(2020, 7, 1, 0, 0, 0), dt.Truncate(DateTimePart.Month));
			Assert.Equal(new UtcDateTime(2020, 1, 1, 0, 0, 0), dt.Truncate(DateTimePart.Year));
			Assert.Throws<ArgumentOutOfRangeException>(() => dt.Truncate((DateTimePart)999));
		}
		[Fact]
		public static void UnixTimeSeconds()
		{
			UtcDateTime udt = UtcDateTime.FromUnixTimeSeconds(1262304000);
			Assert.Equal(new UtcDateTime(2010, 1, 1), udt);
			Assert.Equal(1262304000, udt.ToUnixTimeSeconds());
		}
		[Fact]
		public static void ToDateTime()
		{
			DateTime dtu = DateTime.UtcNow;
			DateTime dtl = dtu.ToLocalTime();

			Assert.Equal(dtu, new UtcDateTime(dtu.Ticks).ToDateTime());
			Assert.Equal(dtl, new UtcDateTime(dtu.Ticks).ToDateTime(DateTimeKind.Local));
			Assert.Throws<ArgumentOutOfRangeException>(() => new UtcDateTime(dtu.Ticks).ToDateTime(DateTimeKind.Unspecified));
		}
		[Fact]
		public static void FromDateTime()
		{
			DateTime dtu = DateTime.UtcNow;
			DateTime dtl = dtu.ToLocalTime();
			DateTime dtln = DateTime.SpecifyKind(dtl, DateTimeKind.Unspecified);
			DateTime dtun = DateTime.SpecifyKind(dtu, DateTimeKind.Unspecified);
			UtcDateTime udt = new UtcDateTime(dtu.Ticks);

			Assert.Equal(udt, UtcDateTime.FromDateTime(dtu));
			Assert.Equal(udt, UtcDateTime.FromDateTime(dtu, DateTimeKind.Utc));
			Assert.Equal(udt, UtcDateTime.FromDateTime(dtu, DateTimeKind.Local));

			Assert.Equal(udt, UtcDateTime.FromDateTime(dtl));
			Assert.Equal(udt, UtcDateTime.FromDateTime(dtl, DateTimeKind.Utc));
			Assert.Equal(udt, UtcDateTime.FromDateTime(dtl, DateTimeKind.Local));

			Assert.Throws<ArgumentException>(() => UtcDateTime.FromDateTime(dtun));
			Assert.Equal(udt, UtcDateTime.FromDateTime(dtun, DateTimeKind.Utc));
			Assert.Equal(udt, UtcDateTime.FromDateTime(dtln, DateTimeKind.Local));
		}
		[Fact]
		public static void AbsDifference()
		{
			UtcDateTime d1 = new(2000, 1, 1);
			UtcDateTime d2 = new(2000, 1, 2);
			UtcDateTime d3 = new(2000, 1, 3);

			Assert.Equal(TimeSpan.FromDays(1), d1.AbsDifference(d2));
			Assert.Equal(TimeSpan.FromDays(1), d2.AbsDifference(d1));

			Assert.Equal(TimeSpan.FromDays(2), d1.AbsDifference(d3));
			Assert.Equal(TimeSpan.FromDays(2), d3.AbsDifference(d1));

			Assert.Equal(TimeSpan.FromDays(1), d2.AbsDifference(d3));
			Assert.Equal(TimeSpan.FromDays(1), d3.AbsDifference(d2));
		}
		[Fact]
		public static void FromDateOnly()
		{
			Assert.Equal(new UtcDateTime(1924, 1, 5, 1, 2, 3), UtcDateTime.FromDateOnly(new DateOnly(1924, 1, 5), new TimeOnly(1, 2, 3)));
		}
	}
}
