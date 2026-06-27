namespace MUtil.Dates;

using System;

/// <summary>
/// Formats an instant in time, by default as an RFC3339 string.
/// Strings are always ISO-style, but they may be nonconformant if you choose custom separators.
/// </summary>
public sealed class DateTimeFormatter
{
	/// <summary>
	/// A formatter that uses all the default options, which results in an RFC3339 string.
	/// </summary>
	public static readonly DateTimeFormatter Default = new();
	/// <summary>
	/// Creates a new instance to format dates.
	/// </summary>
	/// <exception cref="ArgumentOutOfRangeException"></exception>
	public DateTimeFormatter(TimeZoneType timeZoneType = TimeZoneType.Utc, int decimalPlaces = 3, char datePartSeparator = '-', char dateTimeSeparator = 'T', char timePartSeparator = ':')
	{
		TimeZoneType = timeZoneType;
		DecimalPlaces = decimalPlaces;
		DatePartSeparator = datePartSeparator;
		DateTimeSeparator = dateTimeSeparator;
		TimePartSeparator = timePartSeparator;
		// Base length is 19
		// If we have decimal places, then it's 1 + decimalPlaces
		// Timezone adds 0 or 1 or 6
		int len = 19 + (decimalPlaces != 0 ? 1 + decimalPlaces : 0);
		switch (timeZoneType)
		{
			case TimeZoneType.Utc:
				len++;
				break;
			case TimeZoneType.Full:
				len += 6;
				break;
			case TimeZoneType.Local:
				break;
			default:
				throw new ArgumentOutOfRangeException(nameof(timeZoneType), "Invalid value for timeZoneType. Underlying value was: " + ((int)timeZoneType).ToString());
		}
		LengthRequired = len;
	}
	/// <summary>
	/// The type of timezone written.
	/// </summary>
	public TimeZoneType TimeZoneType { get; }
	/// <summary>
	/// The number of decimal places written.
	/// </summary>
	public int DecimalPlaces { get; }
	/// <summary>
	/// The separator to use between year, month, and day.
	/// </summary>
	public char DatePartSeparator { get; }
	/// <summary>
	/// The separator to ues between the date part and the time part.
	/// </summary>
	public char DateTimeSeparator { get; }
	/// <summary>
	/// The separator to use between hour, minute, and second.
	/// </summary>
	public char TimePartSeparator { get; }
	/// <summary>
	/// The length required to create an RFC3339 string.
	/// </summary>
	public int LengthRequired { get; }
	/// <summary>
	/// Formats <paramref name="dateTime"/> as a string according to the configured options.
	/// For <see cref="TimeZoneType.Utc"/>, converts <paramref name="dateTime"/> to UTC, unless it is <see cref="DateTimeKind.Unspecified"/>.
	/// For <see cref="TimeZoneType.Full"/> and <see cref="TimeZoneType.Local"/>, converts <paramref name="dateTime"/> to the offset <paramref name="timezone"/>, unless it is <see cref="DateTimeKind.Unspecified"/>.
	/// If <paramref name="dateTime"/> has a kind of <see cref="DateTimeKind.Unspecified"/>, then <paramref name="dateTime"/> is used as is; no conversion takes place.
	/// </summary>
	/// <param name="dateTime">The <see cref="DateTime"/> to format.</param>
	/// <param name="timezone">The timezone to render <paramref name="dateTime"/> as. Ignored if <see cref="TimeZoneType"/> is <see cref="TimeZoneType.Utc"/>.</param>
	/// <returns>A string representation of <paramref name="dateTime"/>.</returns>
	public string Format(DateTime dateTime, TimeSpan timezone)
	{
		Span<char> str = stackalloc char[LengthRequired];
		TryFormat(dateTime, Tz.FromTimeSpan(timezone), ref str);
#if NETSTANDARD2_0
		return str.ToString();
#else
		return new string(str);
#endif
	}
	/// <summary>
	/// Formats <paramref name="dateTime"/> as a string according to the configured options.
	/// For <see cref="TimeZoneType.Utc"/>, converts <paramref name="dateTime"/> to UTC, unless it is <see cref="DateTimeKind.Unspecified"/>.
	/// For <see cref="TimeZoneType.Full"/> and <see cref="TimeZoneType.Local"/>, converts <paramref name="dateTime"/> to the offset <paramref name="timezone"/>, unless it is <see cref="DateTimeKind.Unspecified"/>.
	/// If <paramref name="dateTime"/> has a kind of <see cref="DateTimeKind.Unspecified"/>, then <paramref name="dateTime"/> is used as is; no conversion takes place.
	/// </summary>
	/// <param name="dateTime">The <see cref="DateTime"/> to format.</param>
	/// <param name="timezone">The timezone to render <paramref name="dateTime"/> as. Ignored if <see cref="TimeZoneType"/> is <see cref="TimeZoneType.Utc"/>.</param>
	/// <returns>A string representation of <paramref name="dateTime"/>.</returns>
	public string Format(DateTime dateTime, Tz timezone)
	{
		Span<char> str = stackalloc char[LengthRequired];
		TryFormat(dateTime, timezone, ref str);
#if NETSTANDARD2_0
		return str.ToString();
#else
		return new string(str);
#endif
	}
	/// <summary>
	/// Formats <paramref name="dateTime"/> as a string according to the configured options.
	/// For <see cref="TimeZoneType.Utc"/>, converts <paramref name="dateTime"/> to UTC.
	/// For <see cref="TimeZoneType.Full"/> and <see cref="TimeZoneType.Local"/>, uses the offset of <paramref name="dateTime"/> as provided.
	/// </summary>
	/// <param name="dateTime">The <see cref="DateTimeOffset"/> to format.</param>
	/// <returns>A string representation of <paramref name="dateTime"/>.</returns>
	public string Format(DateTimeOffset dateTime)
	{
		Span<char> str = stackalloc char[LengthRequired];
		TryFormat(dateTime, ref str);
#if NETSTANDARD2_0
		return str.ToString();
#else
		return new string(str);
#endif
	}
	/// <summary>
	/// Formats <paramref name="dateTime"/> as a string according to the configured options.
	/// For <see cref="TimeZoneType.Utc"/>, <paramref name="dateTime"/> is unaffected.
	/// For <see cref="TimeZoneType.Full"/> and <see cref="TimeZoneType.Local"/>, converts <paramref name="dateTime"/> to the offset <paramref name="timezone"/>.
	/// </summary>
	/// <param name="dateTime">The <see cref="UtcDateTime"/> to format.</param>
	/// <param name="timezone">The timezone to render <paramref name="dateTime"/> as. Ignored if <see cref="TimeZoneType"/> is <see cref="TimeZoneType.Utc"/>.</param>
	/// <returns>A string representation of <paramref name="dateTime"/>.</returns>
	public string Format(UtcDateTime dateTime, TimeSpan timezone)
	{
		Span<char> str = stackalloc char[LengthRequired];
		TryFormat(dateTime, Tz.FromTimeSpan(timezone), ref str);
#if NETSTANDARD2_0
		return str.ToString();
#else
		return new string(str);
#endif
	}
	/// <summary>
	/// Formats <paramref name="dateTime"/> as a string according to the configured options.
	/// For <see cref="TimeZoneType.Utc"/>, <paramref name="dateTime"/> is unaffected.
	/// For <see cref="TimeZoneType.Full"/> and <see cref="TimeZoneType.Local"/>, converts <paramref name="dateTime"/> to the offset <paramref name="timezone"/>.
	/// </summary>
	/// <param name="dateTime">The <see cref="UtcDateTime"/> to format.</param>
	/// <param name="timezone">The timezone to render <paramref name="dateTime"/> as. Ignored if <see cref="TimeZoneType"/> is <see cref="TimeZoneType.Utc"/>.</param>
	/// <returns>A string representation of <paramref name="dateTime"/>.</returns>
	public string Format(UtcDateTime dateTime, Tz timezone)
	{
		Span<char> str = stackalloc char[LengthRequired];
		TryFormat(dateTime, timezone, ref str);
#if NETSTANDARD2_0
		return str.ToString();
#else
		return new string(str);
#endif
	}
	/// <summary>
	/// Formats <paramref name="dateTime"/> to <paramref name="dest"/> according to the configured options.
	/// For <see cref="TimeZoneType.Utc"/>, converts <paramref name="dateTime"/> to UTC, unless it is <see cref="DateTimeKind.Unspecified"/>.
	/// For <see cref="TimeZoneType.Full"/> and <see cref="TimeZoneType.Local"/>, converts <paramref name="dateTime"/> to the offset <paramref name="timezone"/>, unless it is <see cref="DateTimeKind.Unspecified"/>.
	/// If <paramref name="dateTime"/> has a kind of <see cref="DateTimeKind.Unspecified"/>, then <paramref name="dateTime"/> is used as is; no conversion takes place.
	/// </summary>
	/// <param name="dateTime">The <see cref="DateTimeOffset"/> to format.</param>
	/// <param name="timezone">The timezone to render <paramref name="dateTime"/> as. Ignored if <see cref="TimeZoneType"/> is <see cref="TimeZoneType.Utc"/>.</param>
	/// <param name="dest">The destination buffer to write the resultant string to.</param>
	/// <returns>The number of chars written to <paramref name="dest"/> if successful. Otherwise, a negative number indicating the minimum required length of <paramref name="dest"/>.</returns>
	public int TryFormat(DateTime dateTime, Tz timezone, scoped ref Span<char> dest)
	{
		if (dest.Length < LengthRequired) { return -LengthRequired; }
		// This one is a bit more complex, depending on DateTimeKind and TimeZoneType...
		// UTC + UTC = Pass as is
		// UTC + Full = Offset with timezone
		// UTC + Local = Offset with timezone
		// Local + UTC = Convert to UTC
		// Local + Full = Pass as is
		// Local + Local = Pass as is
		// Unspecified + UTC = Pass as is
		// Unspecified + Full = Pass as is
		// Unspecified + Local = Pass as is
		switch (dateTime.Kind)
		{
			default:
			case DateTimeKind.Unspecified:
				return TryFormatCore(dateTime, timezone.Ticks, ref dest);
			case DateTimeKind.Utc:
				return TimeZoneType == TimeZoneType.Utc
					? TryFormatCore(dateTime, timezone.Ticks, ref dest)
					: TryFormatCore(dateTime + timezone, timezone.Ticks, ref dest);
			case DateTimeKind.Local:
				return TimeZoneType == TimeZoneType.Utc
					? TryFormatCore(dateTime.ToUniversalTime(), timezone.Ticks, ref dest)
					: TryFormatCore(dateTime.ToUniversalTime() + timezone, timezone.Ticks, ref dest);
		}
	}
	/// <summary>
	/// Formats <paramref name="dateTime"/> to <paramref name="dest"/> according to the configured options.
	/// For <see cref="TimeZoneType.Utc"/>, converts <paramref name="dateTime"/> to UTC.
	/// For <see cref="TimeZoneType.Full"/> and <see cref="TimeZoneType.Local"/>, uses the offset of <paramref name="dateTime"/> as provided.
	/// </summary>
	/// <param name="dateTime">The <see cref="DateTimeOffset"/> to format.</param>
	/// <param name="dest">The destination buffer to write the resultant string to.</param>
	/// <returns>The number of chars written to <paramref name="dest"/> if successful. Otherwise, a negative number indicating the minimum required length of <paramref name="dest"/>.</returns>
	public int TryFormat(DateTimeOffset dateTime, scoped ref Span<char> dest)
	{
		// DateTimeOffset is the DateTime AFTER the offset has been applied.
		// Consequently, requesting the UTC representation adds the negative of the offset.
		if (dest.Length < LengthRequired) { return -LengthRequired; }
		DateTime dt = TimeZoneType == TimeZoneType.Utc ? dateTime.UtcDateTime : dateTime.DateTime;
		return TryFormatCore(dt, dateTime.Offset.Ticks, ref dest);
	}
	/// <summary>
	/// Formats <paramref name="dateTime"/> to <paramref name="dest"/> according to the configured options.
	/// For <see cref="TimeZoneType.Utc"/>, <paramref name="dateTime"/> is unaffected.
	/// For <see cref="TimeZoneType.Full"/> and <see cref="TimeZoneType.Local"/>, converts <paramref name="dateTime"/> to the offset <paramref name="timezone"/>.
	/// </summary>
	/// <param name="dateTime">The <see cref="UtcDateTime"/> to format.</param>
	/// <param name="timezone">The timezone to render <paramref name="dateTime"/> as. Ignored if <see cref="TimeZoneType"/> is <see cref="TimeZoneType.Utc"/>.</param>
	/// <param name="dest">The destination buffer to write the resultant string to.</param>
	/// <returns>The number of chars written to <paramref name="dest"/> if successful. Otherwise, a negative number indicating the minimum required length of <paramref name="dest"/>.</returns>
	public int TryFormat(UtcDateTime dateTime, Tz timezone, scoped ref Span<char> dest)
	{
		if (dest.Length < LengthRequired) { return -LengthRequired; }
		// If the timezone type isn't UTC, then we need to apply the timezone.
		// Otherwise it is already correct.
		DateTime dt = TimeZoneType == TimeZoneType.Utc ? dateTime.DateTime : dateTime.DateTime + timezone;
		return TryFormatCore(dt, timezone.Ticks, ref dest);
	}
	private int TryFormatCore(DateTime dt, long tz, scoped ref Span<char> dest)
	{
		// yyyy-MM-ddTHH:mm:ss.sssZ
		// 012345678901234567890123
		Formatting.Write4Digits(dt.Year, dest, 0);
		dest[4] = DatePartSeparator;
		Formatting.Write2Digits(dt.Month, dest, 5);
		dest[7] = DatePartSeparator;
		Formatting.Write2Digits(dt.Day, dest, 8);
		dest[10] = DateTimeSeparator;
		Formatting.Write2Digits(dt.Hour, dest, 11);
		dest[13] = TimePartSeparator;
		Formatting.Write2Digits(dt.Minute, dest, 14);
		dest[16] = TimePartSeparator;
		Formatting.Write2Digits(dt.Second, dest, 17);
		int i = 19 + WriteDecimalPlaces(dest, dt.Ticks, DecimalPlaces, 19);
		switch (TimeZoneType)
		{
			default:
			case TimeZoneType.Utc:
				dest[i] = 'Z';
				return i + 1;
			case TimeZoneType.Full:
				dest[i] = tz >= 0 ? '+' : '-';
				int hours = (int)(tz / TimeSpan.TicksPerHour);
				Formatting.Write2Digits(Math.Abs(hours), dest, i + 1);
				int minutes = (int)(tz / TimeSpan.TicksPerMinute % 60);
				dest[i + 3] = TimePartSeparator;
				Formatting.Write2Digits(Math.Abs(minutes), dest, i + 4);
				return i + 6;
			case TimeZoneType.Local:
				return i;
		}
	}
	/// <summary>
	/// Writes the decimal point and any further digits, returning the number of characters written.
	/// </summary>
	internal static int WriteDecimalPlaces(Span<char> dest, long ticks, int decimalDigits, int offset)
	{
		int frac = (int)(ticks % TimeSpan.TicksPerSecond);
		int fractionalUnits;
		switch (decimalDigits)
		{
			default:
				// Anything larger and we just pad with zeroes
				fractionalUnits = frac;
				dest[offset++] = '.';
				Formatting.Write7Digits(fractionalUnits, dest, offset);
				for (int f = 7; f < decimalDigits; f++)
				{
					dest[f + offset] = '0';
				}
				break;
			case 7:
				fractionalUnits = frac;
				dest[offset++] = '.';
				Formatting.Write7Digits(fractionalUnits, dest, offset);
				break;
			case 6:
				fractionalUnits = frac / 10;
				dest[offset++] = '.';
				Formatting.Write6Digits(fractionalUnits, dest, offset);
				break;
			case 5:
				fractionalUnits = frac / 100;
				dest[offset++] = '.';
				Formatting.Write5Digits(fractionalUnits, dest, offset);
				break;
			case 4:
				fractionalUnits = frac / 1_000;
				dest[offset++] = '.';
				Formatting.Write4Digits(fractionalUnits, dest, offset);
				break;
			case 3:
				fractionalUnits = frac / 10_000;
				dest[offset++] = '.';
				Formatting.Write3Digits(fractionalUnits, dest, offset);
				break;
			case 2:
				fractionalUnits = frac / 100_000;
				dest[offset++] = '.';
				Formatting.Write2Digits(fractionalUnits, dest, offset);
				break;
			case 1:
				fractionalUnits = frac / 1_000_000;
				dest[offset++] = '.';
				dest[offset] = (char)('0' + fractionalUnits);
				break;
			case 0:
				return 0;
		}
		return decimalDigits + 1;
	}
}
