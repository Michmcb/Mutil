namespace MUtil.Test.Dates.Tz
{
	using MUtil.Dates;
	using System;
	using Xunit;

	public static class CtorAndProperties
	{
		[Fact]
		public static void TryCreate()
		{
			for (int expectedHour = -13; expectedHour < 0; expectedHour++)
			{
				for (int expectedMinute = -59; expectedMinute < 0; expectedMinute++)
				{
					Check(expectedHour, expectedMinute);
				}
			}
			for (int expectedHour = 0; expectedHour < 14; expectedHour++)
			{
				for (int expectedMinute = 0; expectedMinute < 60; expectedMinute++)
				{
					Check(expectedHour, expectedMinute);
				}
			}

			// -14:00 and 14:00 are in range, but -14:01 and 14:01 are not.
			Check(-14, 0);
			Check(14, 0);
		}
		[Fact]
		public static void Edges()
		{
			Assert.Equal(Tz.MaxValue, new Tz(14, 0));
			Assert.Equal(Tz.MaxValue, new Tz(Tz.MaxTicks));
			Assert.Equal(Tz.MinValue, new Tz(Tz.MinTicks));
			Assert.Equal(Tz.MinValue, new Tz(-14, 0));
		}
		[Fact]
		public static void AddSub()
		{
			DateTime d1 = new(2000, 1, 1, 10, 0, 0);
			Tz tz = new(5, 0);
			Assert.Equal(new DateTime(2000, 1, 1, 15, 0, 0), d1 + tz);
			Assert.Equal(new DateTime(2000, 1, 1, 5, 0, 0), d1 - tz);
		}
		[Fact]
		public static void OutOfRange()
		{
			Assert.Throws<ArgumentOutOfRangeException>(() => new Tz(10, 999));
			Assert.Throws<ArgumentOutOfRangeException>(() => new Tz(10, -999));
			Assert.Throws<ArgumentOutOfRangeException>(() => new Tz(15, 0));
			Assert.Throws<ArgumentOutOfRangeException>(() => new Tz(-15, 0));
			Assert.Throws<ArgumentOutOfRangeException>(() => new Tz(14, 1));
			Assert.Throws<ArgumentOutOfRangeException>(() => new Tz(Tz.MaxTicks + 1));
			Assert.Throws<ArgumentOutOfRangeException>(() => new Tz(Tz.MinTicks - 1));
		}
		[Fact]
		public static void Comparators()
		{
			Tz tza1 = new(0);
			Tz tzb1 = new(12, 0);
			Tz tzb2 = new(12, 0);

			Assert.True(tza1 < tzb1);
			Assert.True(tzb1 > tza1);
			Assert.True(tza1 <= tzb1);
			Assert.True(tzb1 >= tza1);

			Assert.False(tzb2 < tzb1);
			Assert.False(tzb1 > tzb2);
			Assert.True(tzb2 <= tzb1);
			Assert.True(tzb1 >= tzb2);

			Assert.False(tza1 == tzb1);
			Assert.True(tzb2 == tzb1);
			Assert.True(tza1 != tzb1);
			Assert.False(tzb2 != tzb1);

			Assert.Equal(-1, tza1.CompareTo(tzb1));
			Assert.Equal(1, tzb1.CompareTo(tza1));
			Assert.Equal(0, tzb1.CompareTo(tzb2));
			Assert.Equal(0, tzb2.CompareTo(tzb1));

			Assert.False(tza1.Equals(tzb1));
			Assert.False(tzb1.Equals(tza1));
			Assert.True(tzb1.Equals(tzb2));
			Assert.True(tzb2.Equals(tzb1));

			Assert.NotEqual(tza1.GetHashCode(), tzb1.GetHashCode());
			Assert.Equal(tzb1.GetHashCode(), tzb2.GetHashCode());

			Assert.True(tzb1.Equals((object)tzb2));
			Assert.False(tza1.Equals(null));
		}
		private static void Check(int expectedHour, int expectedMinute)
		{
			Tz tzp = Tz.TryCreate(expectedHour, expectedMinute).ValueOrThrow(_ => throw new Exception());
			TimeSpan ts = tzp.AsTimeSpan();
			tzp.GetAbsoluteParts(out int actualAbsHour, out int actualAbsMinute, out bool p);
			Assert.Equal(Math.Abs(expectedHour), actualAbsHour);
			Assert.Equal(Math.Abs(expectedMinute), actualAbsMinute);
			Assert.Equal(expectedHour >= 0, p);
			Assert.Equal(expectedHour, tzp.Hours);
			Assert.Equal(expectedMinute, tzp.Minutes);
		}
	}
}
