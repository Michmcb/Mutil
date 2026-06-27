namespace MUtil.Dates;

using System;

/// <summary>
/// All parts of a parsed date and time string.
/// </summary>
public ref struct DateParts
{
	/// <summary>
	/// The year.
	/// </summary>
	public int year;
	/// <summary>
	/// The month.
	/// </summary>
	public int month;
	/// <summary>
	/// The day.
	/// </summary>
	public int day;
	/// <summary>
	/// The hour.
	/// </summary>
	public int hour;
	/// <summary>
	/// The minute.
	/// </summary>
	public int minute;
	/// <summary>
	/// The second.
	/// </summary>
	public int second;
	/// <summary>
	/// The fractional seconds, as ticks.
	/// </summary>
	public long ticks;
	/// <summary>
	/// The hours offset of the timezone.
	/// </summary>
	public int tzh;
	/// <summary>
	/// The minutes offset of the timezone.
	/// </summary>
	public int tzm;
	/// <summary>
	/// Checks that all parts of the date are in allowable ranges.
	/// </summary>
	/// <returns>If any problems are found, an error message. Otherwise, <see langword="null"/>.</returns>
	public readonly string? Validate()
	{
		if (year < 1 || year > 9999)
		{
			return "Year must be at least 1 and at most 9999, but was " + year.ToString();
		}
		if (month < 1 || month > 12)
		{
			return "Month must be at least 1 and at most 12, but was " + month.ToString();
		}
		if (day < 1 || day > DateTime.DaysInMonth(year, month))
		{
			return string.Concat("Day must be at least 1 and, for the provided month (", month, "), at most ", DateTime.DaysInMonth(year, month), ", but was " + day.ToString());
		}
		if ((uint)hour >= 24)
		{
			return "Hour must be at least 0 and at most 23, but was " + hour.ToString();
		}
		if ((uint)minute >= 60)
		{
			return "Minute must be at least 0 and at most 59, but was " + minute.ToString();
		}
		if ((uint)second >= 60)
		{
			return "Second must be at least 0 and at most 59, but was " + second.ToString();
		}
		if ((ulong)ticks >= TimeSpan.TicksPerSecond)
		{
			return "Fractional part was out of range; in ticks, it is " + ticks.ToString();
		}
		if (tzm < -59 || tzm > 59 || tzh < -14 || tzh > 14 ||
			(tzh == 14 || tzh == -14) && tzm != 0)
		{
			return Error.Tz_OutOfRange(tzh, tzm);
		}
		// If these parts result in an unrepresentable DateTime, we'll get an exception from the ctors on trying to convert it.
		// There really isn't anything we can do about that; it's just plain unrepresentable.
		// If the parsed string is a DateTime that doesn't exist in a specific timezone, again that's tricky to resolve.
		// We only know the offset; we don't actually know what the timezone itself is, so we don't know if it is subject to DST rules or not.
		return null;
	}
	/// <summary>
	/// Constructs a <see cref="DateTime"/> from all parts, with a kind of <see cref="DateTimeKind.Utc"/>.
	/// </summary>
	/// <returns>A <see cref="DateTime"/>.</returns>
	public readonly DateTime AsDateTime()
	{
		return new DateTime(year, month, day, hour, minute, second, DateTimeKind.Utc).AddTicks(ticks - (tzh * TimeSpan.TicksPerHour + tzm * TimeSpan.TicksPerMinute));
	}
	/// <summary>
	/// Constructs a <see cref="UtcDateTime"/> from all parts.
	/// </summary>
	/// <returns>A <see cref="UtcDateTime"/>.</returns>
	public readonly UtcDateTime AsUtcDateTime()
	{
		return new UtcDateTime(year, month, day, hour, minute, second).AddTicks(ticks - (tzh * TimeSpan.TicksPerHour + tzm * TimeSpan.TicksPerMinute));
	}
	/// <summary>
	/// Constructs a <see cref="DateTimeOffset"/> from all parts, with an offset as specified by <see cref="tzh"/> and <see cref="tzm"/>.
	/// </summary>
	/// <returns>A <see cref="DateTimeOffset"/>.</returns>
	public readonly DateTimeOffset AsDateTimeOffset()
	{
		return new DateTimeOffset(year, month, day, hour, minute, second, new TimeSpan(tzh, tzm, 0)).AddTicks(ticks);
	}
}
