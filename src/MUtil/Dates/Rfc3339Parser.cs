namespace MUtil.Dates;

using System;
/// <summary>
/// A parser which picks out the components of an RFC3339 string. RFC3339 is a stricter form of ISO-8601; specifically, it is identical to the
/// ISO-8601 extended format, with a mandatory timezone, with or without milliseconds.
/// </summary>
public sealed class Rfc3339Parser
{
	/// <summary>
	/// A formatter that uses all the default options.
	/// </summary>
	public static readonly Rfc3339Parser Default = new();
	private readonly bool truncateFractional;
	private readonly bool allowSpaceInsteadOfT;
	private readonly Tz? localTimezone;
	/// <summary>
	/// </summary>
	/// <param name="truncateFractional">If <see langword="true"/>, truncates decimal places beyond 7 for fractional seconds. If <see langword="false"/>, returns an error if more than 7 decimal places are present.</param>
	/// <param name="allowSpaceInsteadOfT">If <see langword="true"/>, allows a space to be used instead of T for separating date and time parts. Otherwise, T must be used.</param>
	/// <param name="localTimezone">The timezone to use when missing a timezone designator. Note that doing this is not RFC3339 compliant; use with caution.</param>
	public Rfc3339Parser(bool truncateFractional = false, bool allowSpaceInsteadOfT = false, Tz? localTimezone = null)
	{
		this.truncateFractional = truncateFractional;
		this.allowSpaceInsteadOfT = allowSpaceInsteadOfT;
		this.localTimezone = localTimezone;
	}
	/// <summary>
	/// Parses <paramref name="s"/> as an RFC3339 string, returning the components of the string.
	/// Makes sure that it's well formed.
	/// </summary>
	/// <param name="s">The string to parse.</param>
	/// <param name="result">The results of parsing</param>
	/// <returns>Returns <see langword="null"/> on success, otherwise an error message.</returns>
	public string? Parse(scoped ReadOnlySpan<char> s, scoped ref DateParts result)
	{
		if (s.Length < 19)
		{
			return "String is too short to be a valid RFC3339 string";
		}
		if (s[4] != '-')
		{
			return "Separator at index 4 must be dash (-)";
		}
		if (s[7] != '-')
		{
			return "Separator at index 7 must be dash (-)";
		}
		if (s[13] != ':')
		{
			return "Separator at index 13 must be colon (:)";
		}
		if (s[16] != ':')
		{
			return "Separator at index 16 must be colon (:)";
		}
		if (s[10] != 'T' && (!allowSpaceInsteadOfT || s[10] != ' '))
		{
			return allowSpaceInsteadOfT
				? "Separator at index 10 must be T or space"
				: "Separator at index 10 must be T";
		}
		// yyyy-MM-ddTHH:mm:ssZ
		// yyyy-MM-ddTHH:mm:ss+00:00
		// yyyy-MM-ddTHH:mm:ss.nnn+00:00
		// 01234567890123456789012345678
		if (!MUtil.Parse.Int32Latin(s.Slice(0, 4)).Success(out int year, out string? errMsg))
		{
			return string.Concat("Failed to parse year because ", errMsg);
		}
		if (!MUtil.Parse.Int32Latin(s.Slice(5, 2)).Success(out int month, out errMsg))
		{
			return string.Concat("Failed to parse month because ", errMsg);
		}
		if (!MUtil.Parse.Int32Latin(s.Slice(8, 2)).Success(out int day, out errMsg))
		{
			return string.Concat("Failed to parse day because ", errMsg);
		}
		if (!MUtil.Parse.Int32Latin(s.Slice(11, 2)).Success(out int hour, out errMsg))
		{
			return string.Concat("Failed to parse hour because ", errMsg);
		}
		if (!MUtil.Parse.Int32Latin(s.Slice(14, 2)).Success(out int minute, out errMsg))
		{
			return string.Concat("Failed to parse minute because ", errMsg);
		}
		if (!MUtil.Parse.Int32Latin(s.Slice(17, 2)).Success(out int second, out errMsg))
		{
			return string.Concat("Failed to parse second because ", errMsg);
		}
		int next = 19;
		int ticks = 0;
		// Now, we parse the milliseconds, if we've hit a dot.
		if (next < s.Length && s[19] == '.')
		{
			// Offset by 1 so we're not on the dot anymore
			int idxf = ++next;
			// Max of 7 digits precision
			int max = Math.Min(idxf + 7, s.Length);
			// This can never overflow because we only loop up to 7 times max, and an Int32 can represent that much easily.
			for (; idxf < max; idxf++)
			{
				char c = s[idxf];
				if (c < '0' || c > '9') { break; }
				ticks *= 10;
				ticks += c - '0';
			}
			// Skip the rest of the digits
			while (idxf < s.Length && s[idxf] >= '0' && s[idxf] <= '9')
			{
				++idxf;
			}
			int chRead = idxf - next;
			if (chRead == 0)
			{
				return "Fractional separator was found but no fractional seconds were found";
			}
			switch (chRead)
			{
				case 1:
					ticks *= 1_000_000;
					break;
				case 2:
					ticks *= 100_000;
					break;
				case 3:
					ticks *= 10_000;
					break;
				case 4:
					ticks *= 1_000;
					break;
				case 5:
					ticks *= 100;
					break;
				case 6:
					ticks *= 10;
					break;
				case 7:
					break;
				default:
					if (!truncateFractional)
					{
						return "Too many digits for fractional seconds, precision would be lost";
					}
					break;
			}
			next = idxf;
		}

		// At this point we can't be sure the string is actually long enough, so, we have to check the length
		if (next < s.Length)
		{
			char tzc = s[next];
			switch (tzc)
			{
				case 'Z':
					if (s.Length != next + 1)
					{
						return "String has Z as a timezone, but has extra chars following the end of the string";
					}
					result.tzh = 0;
					result.tzm = 0;
					break;
				case '+':
				case '-':
					// After the +/-, we need 5 more chars: HH:mm
					if (s.Length != next + 6)
					{
						return "String has +/- as a timezone, but does not have exactly 5 chars (HH:mm) following the +/-";
					}
					if (s[next + 3] != ':')
					{
						return "Separator for timezone must be colon (:)";
					}
					if (!MUtil.Parse.Int32Latin(s.Slice(next + 1, 2)).Success(out int tzh, out errMsg))
					{
						return string.Concat("Failed to parse timezone hours because ", errMsg);
					}
					if (!MUtil.Parse.Int32Latin(s.Slice(next + 4, 2)).Success(out int tzm, out errMsg))
					{
						return string.Concat("Failed to parse timezone minutes because ", errMsg);
					}
					if (tzc == '-')
					{
						result.tzh = -tzh;
						result.tzm = -tzm;
					}
					else
					{
						result.tzh = tzh;
						result.tzm = tzm;
					}
					break;
				default:
					return "Timezone designator is not Z, +, or -";
			}
		}
		else if (localTimezone.TryGet(out var tz))
		{
			result.tzh = tz.Hours;
			result.tzm = tz.Minutes;
		}
		else
		{
			return "Found end of string when trying to parse timezone";
		}
		result.year = year;
		result.month = month;
		result.day = day;
		result.hour = hour;
		result.minute = minute;
		result.second = second;
		result.ticks = ticks;
		return result.Validate();
	}
	/// <summary>
	/// Parses <paramref name="s"/> as an RFC3339 string, and returns a <see cref="DateTime"/>, or an error message.
	/// </summary>
	/// <param name="s">The string to parse.</param>
	/// <returns>Returns a <see cref="DateTime"/> on success, otherwise an error message.</returns>
	public Maybe<DateTime, string> ParseAsDateTime(scoped ReadOnlySpan<char> s)
	{
		DateParts result = new();
		string? err = Parse(s, ref result);
		if (err is not null)
		{
			return _string.Concat("Could not parse the string \"".AsSpan(), s, "\" because: ".AsSpan(), err.AsSpan());
		}
		return result.AsDateTime();
	}
	/// <summary>
	/// Parses <paramref name="s"/> as an RFC3339 string, and returns a <see cref="UtcDateTime"/>, or an error message.
	/// </summary>
	/// <param name="s">The string to parse.</param>
	/// <returns>Returns a <see cref="UtcDateTime"/> on success, otherwise an error message.</returns>
	public Maybe<UtcDateTime, string> ParseAsUtcDateTime(scoped ReadOnlySpan<char> s)
	{
		DateParts result = new();
		string? err = Parse(s, ref result);
		if (err is not null)
		{
			return _string.Concat("Could not parse the string \"".AsSpan(), s, "\" because: ".AsSpan(), err.AsSpan());
		}
		return result.AsUtcDateTime();
	}
	/// <summary>
	/// Parses <paramref name="s"/> as an RFC3339 string, and returns a <see cref="DateTimeOffset"/>, or an error message.
	/// The resultant <see cref="DateTimeOffset"/> will have the timezone as specified in <paramref name="s"/>.	
	/// </summary>
	/// <param name="s">The string to parse.</param>
	/// <returns>Returns a <see cref="DateTimeOffset"/> on success, otherwise an error message.</returns>
	public Maybe<DateTimeOffset, string> ParseAsDateTimeOffset(scoped ReadOnlySpan<char> s)
	{
		DateParts result = new();
		string? err = Parse(s, ref result);
		if (err is not null)
		{
			return _string.Concat("Could not parse the string \"".AsSpan(), s, "\" because: ".AsSpan(), err.AsSpan());
		}
		return result.AsDateTimeOffset();
	}
}