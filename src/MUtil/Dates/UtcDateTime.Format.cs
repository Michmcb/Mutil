namespace MUtil.Dates;
using System;
using System.Diagnostics.CodeAnalysis;

public readonly partial struct UtcDateTime
{
	/// <summary>
	/// Returns this date formatted as an RFC3339 string to 3 decimal places, with a timezone of UTC.
	/// </summary>
	/// <returns>The value of the date as RFC3339.</returns>
	public override string? ToString()
	{
		return DateTimeFormatter.Default.Format(this, default(Tz));
	}
	/// <summary>
	/// Equivalent to <see cref="DateTime.ToString()"/>
	/// </summary>
	/// <param name="format">A standard or custom date and time format string.</param>
	/// <returns>A string representation of the <see cref="UtcDateTime"/>, formatted as specified by <paramref name="format"/>.</returns>
	public string ToString([StringSyntax(StringSyntaxAttribute.DateTimeFormat)] string? format)
	{
		return DateTime.ToString(format);
	}
	/// <inheritdoc/>
	public string ToString([StringSyntax(StringSyntaxAttribute.DateTimeFormat)] string? format, IFormatProvider? formatProvider)
	{
		return DateTime.ToString(format, formatProvider);
	}
#if NET9_0_OR_GREATER
	/// <inheritdoc/>
	public bool TryFormat(Span<char> destination, out int charsWritten, [StringSyntax(StringSyntaxAttribute.DateTimeFormat)] ReadOnlySpan<char> format, IFormatProvider? provider)
	{
		return DateTime.TryFormat(destination, out charsWritten, format, provider);
	}
	/// <inheritdoc/>
	public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, [StringSyntax(StringSyntaxAttribute.DateTimeFormat)] ReadOnlySpan<char> format, IFormatProvider? provider)
	{
		return DateTime.TryFormat(utf8Destination, out bytesWritten, format, provider);
	}
#endif
}
