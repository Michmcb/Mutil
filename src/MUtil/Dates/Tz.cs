namespace MUtil.Dates;

using System;
using System.Diagnostics.CodeAnalysis;

/// <summary>
/// Represents a Timezone. Similar to <see cref="TimeSpan"/>, but this only allows a range of +14:00 to -14:00.
/// This is useful to show semantically that you need a timezone, and ensure that any provided timezones are valid.
/// </summary>
public readonly struct Tz
	: IEquatable<Tz>
	, IComparable<Tz>
	, IFormattable
#if NET9_0_OR_GREATER
	, ISpanFormattable
	, IUtf8SpanFormattable
#endif
{
	/// <summary>
	/// The maximum number of ticks this can hold, corresponding to <see cref="MaxValue"/>.
	/// </summary>
	public const long MaxTicks = 14 * TimeSpan.TicksPerHour;
	/// <summary>
	/// The minimum number of ticks this can hold, corresponding to <see cref="MinValue"/>.
	/// </summary>
	public const long MinTicks = -14 * TimeSpan.TicksPerHour;
	/// <summary>
	/// +14:00
	/// </summary>
	public static readonly Tz MaxValue = new(MaxTicks);
	/// <summary>
	/// -14:00
	/// </summary>
	public static readonly Tz MinValue = new(MinTicks);
	/// <summary>
	/// +00:00. The default value.
	/// </summary>
	public static readonly Tz Utc = default;
	/// <summary>
	/// Creates a new instance with <paramref name="ticks"/>, which must be within <see cref="MinTicks"/> and <see cref="MaxTicks"/>.
	/// </summary>
	/// <exception cref="ArgumentOutOfRangeException"></exception>
	public Tz(long ticks)
	{
		if (ticks < MinTicks || ticks > MaxTicks)
		{
			throw new ArgumentOutOfRangeException(nameof(ticks), "Ticks was out of range. Its value is: " + ticks);
		}
		Ticks = ticks;
	}
	/// <summary>
	/// Equivalent to <see cref="TryCreate(int, int)"/>, except throws <see cref="ArgumentOutOfRangeException"/> on failure.
	/// </summary>
	/// <param name="hours">The hours.</param>
	/// <param name="minutes">The minutes.</param>
	/// <exception cref="ArgumentOutOfRangeException"></exception>
	public Tz(int hours, int minutes)
	{
		Ticks = TryCreate(hours, minutes).Success(out Tz tz, out ArgumentOutOfRangeException? ex)
			? tz.Ticks
			: throw ex;
	}
	/// <summary>
	/// The timezone offset, in ticks.
	/// </summary>
	public long Ticks { get; }
	/// <summary>
	/// The hours.
	/// </summary>
	public int Hours => (int)(Ticks / TimeSpan.TicksPerHour);
	/// <summary>
	/// The minutes.
	/// </summary>
	public int Minutes => (int)(Ticks / TimeSpan.TicksPerMinute) % 60;
	/// <summary>
	/// Gets the hour and minutes parts, which are always positive.
	/// The parameter <paramref name="positive"/> indicates whether this is a positive or a negative offset.
	/// </summary>
	/// <param name="hours">The hours.</param>
	/// <param name="minutes">The minutes.</param>
	/// <param name="positive">If <see cref="Ticks"/> was positive, true. Otherwise, false.</param>
	public void GetAbsoluteParts(out int hours, out int minutes, out bool positive)
	{
		long t;
		if (Ticks < 0)
		{
			positive = false;
			t = -Ticks;
		}
		else
		{
			positive = true;
			t = Ticks;
		}
		hours = (int)(t / TimeSpan.TicksPerHour);
		minutes = (int)(t / TimeSpan.TicksPerMinute) % 60;
	}
	/// <summary>
	/// Returns a <see cref="TimeSpan"/> with <see cref="Ticks"/>.
	/// </summary>
	/// <returns>A <see cref="TimeSpan"/> that represents a span of time identical to this <see cref="Tz"/>.</returns>
	public TimeSpan AsTimeSpan()
	{
		return new TimeSpan(Ticks);
	}
	/// <summary>
	/// Creates a new instance from the provided <see cref="TimeSpan"/>.
	/// </summary>
	/// <param name="ts">The timespan to convert from.</param>
	/// <returns></returns>
	public static Tz FromTimeSpan(TimeSpan ts)
	{
		long minutes = ts.Ticks / TimeSpan.TicksPerMinute;
		if (ts.Ticks != minutes * TimeSpan.TicksPerMinute)
		{
			throw new ArgumentException(string.Concat("TimeSpan must be specified in whole minutes: ", ts.ToString()), nameof(ts));
		}
		if (ts.Ticks < MinTicks || ts.Ticks > MaxTicks)
		{
			throw new ArgumentOutOfRangeException(nameof(ts), string.Concat("TimeSpan out of range: ", ts.ToString()));
		}
		return new Tz(ts.Ticks);
	}
	/// <summary>
	/// Attempts to create a new instance with the hour and minute provided.
	/// </summary>
	/// <param name="hours">The hour.</param>
	/// <param name="minutes">The minute.</param>
	/// <returns>A <see cref="Tz"/> if <paramref name="hours"/> and <paramref name="minutes"/> are within the acceptable range. On failure, an <see cref="ArgumentOutOfRangeException"/>.</returns>
	public static Maybe<Tz, ArgumentOutOfRangeException> TryCreate(int hours, int minutes)
	{
		if (minutes < -59 || minutes > 59)
		{
			return new ArgumentOutOfRangeException(nameof(minutes), Error.Tz_OutOfRange(hours, minutes));
		}
		if (hours < -14 || hours > 14)
		{
			return new ArgumentOutOfRangeException(nameof(hours), Error.Tz_OutOfRange(hours, minutes));
		}
		if ((hours == 14 || hours == -14) && minutes != 0)
		{
			return new ArgumentOutOfRangeException(null, Error.Tz_OutOfRange(hours, minutes));
		}
		return new Tz(hours * TimeSpan.TicksPerHour + minutes * TimeSpan.TicksPerMinute);
	}
	/// <inheritdoc/>
	public override bool Equals(object? obj)
	{
		return obj is Tz zone && Equals(zone);
	}
	/// <inheritdoc/>
	public bool Equals(Tz other)
	{
		return Ticks == other.Ticks;
	}
	/// <inheritdoc/>
	public override int GetHashCode()
	{
		return Ticks.GetHashCode();
	}
	/// <summary>
	/// Returns a string like "+HH:mm".
	/// </summary>
	public override string ToString()
	{
		return _string.Create(6, this, (dest, obj) => obj.TryFormat(dest, true));
	}
	/// <summary>
	/// Returns a string like "+HH:mm" or "+HHmm"
	/// </summary>
	public string ToString(bool colon)
	{
		return _string.Create(colon ? 6 : 5, this, (dest, obj) => obj.TryFormat(dest, colon));
	}
	/// <inheritdoc/>
	public string ToString(string? format, IFormatProvider? formatProvider)
	{
		return new TimeSpan(Ticks).ToString(format, formatProvider);
	}
#if NET9_0_OR_GREATER
	/// <inheritdoc/>
	public bool TryFormat(Span<char> destination, out int charsWritten, [StringSyntax(StringSyntaxAttribute.TimeSpanFormat)] ReadOnlySpan<char> format, IFormatProvider? provider)
	{
		return new TimeSpan(Ticks).TryFormat(destination, out charsWritten, format, provider);
	}
	/// <inheritdoc/>
	public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, [StringSyntax(StringSyntaxAttribute.TimeSpanFormat)] ReadOnlySpan<char> format, IFormatProvider? provider)
	{
		return new TimeSpan(Ticks).TryFormat(utf8Destination, out bytesWritten, format, provider);
	}
#endif
	/// <summary>
	/// Writes this <see cref="Tz"/> to <paramref name="dest"/>.
	/// </summary>
	/// <param name="dest">The <see cref="Span{T}"/> to write to.</param>
	/// <param name="colon">If true, includes a :. If false, does not.</param>
	/// <returns>The number of characters written, or the number of characters required as a negative number if <paramref name="dest"/> is too short.</returns>
	public int TryFormat(Span<char> dest, bool colon)
	{
		if (colon)
		{
			if (dest.Length < 6)
			{
				return -6;
			}
			// +00:00
			// 012345
			GetAbsoluteParts(out int h, out int m, out bool positive);
			dest[0] = positive ? '+' : '-';
			dest[3] = ':';
			Formatting.Write2Digits((uint)h, dest, offset: 1);
			Formatting.Write2Digits((uint)m, dest, offset: 4);
			return 6;
		}
		else
		{
			if (dest.Length < 5)
			{
				return -5;
			}
			// +0000
			// 01234
			GetAbsoluteParts(out int h, out int m, out bool positive);
			dest[0] = positive ? '+' : '-';
			Formatting.Write2Digits((uint)h, dest, offset: 1);
			Formatting.Write2Digits((uint)m, dest, offset: 3);
			return 5;
		}
	}
	/// <inheritdoc/>
	public int CompareTo(Tz other)
	{
		var x = default(DateTime) + default(TimeSpan);
		return Ticks.CompareTo(other.Ticks);
	}
	/// <summary>
	/// Returns <see langword="true"/> if <paramref name="left"/> and <paramref name="right"/> are equal, else <see langword="false"/>
	/// </summary>
	public static bool operator ==(Tz left, Tz right) => left.Equals(right);
	/// <summary>
	/// Returns <see langword="true"/> if <paramref name="left"/> and <paramref name="right"/> are not equal, else <see langword="false"/>
	/// </summary>
	public static bool operator !=(Tz left, Tz right) => !(left == right);
	/// <summary>
	/// Returns <see langword="true"/> if <paramref name="left"/> is less than to <paramref name="right"/>, else <see langword="false"/>
	/// </summary>
	public static bool operator <(Tz left, Tz right) => left.CompareTo(right) < 0;
	/// <summary>
	/// Returns <see langword="true"/> if <paramref name="left"/> is less than or equal to <paramref name="right"/>, else <see langword="false"/>
	/// </summary>
	public static bool operator <=(Tz left, Tz right) => left.CompareTo(right) <= 0;
	/// <summary>
	/// Returns <see langword="true"/> if <paramref name="left"/> is greater than to <paramref name="right"/>, else <see langword="false"/>
	/// </summary>
	public static bool operator >(Tz left, Tz right) => left.CompareTo(right) > 0;
	/// <summary>
	/// Returns <see langword="true"/> if <paramref name="left"/> is greater than or equal to <paramref name="right"/>, else <see langword="false"/>
	/// </summary>
	public static bool operator >=(Tz left, Tz right) => left.CompareTo(right) >= 0;
	/// <summary>
	/// Adds this <see cref="Tz"/> to a <see cref="DateTime"/>, yielding a new <see cref="DateTime"/>. Does not change <see cref="DateTimeKind"/>.
	/// </summary>
	public static DateTime operator +(DateTime left, Tz right) => left.AddTicks(right.Ticks);
	/// <summary>
	/// Subtracts this <see cref="Tz"/> to a <see cref="DateTime"/>, yielding a new <see cref="DateTime"/>. Does not change <see cref="DateTimeKind"/>.
	/// </summary>
	public static DateTime operator -(DateTime left, Tz right) => left.AddTicks(-right.Ticks);
}
