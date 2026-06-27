namespace MUtil;

using System;

/// <summary>
/// Extension methods for <see cref="string"/>.
/// </summary>
public static class StringExtensions
{
#if NET9_0_OR_GREATER
	/// <summary>
	/// Prepends <paramref name="s"/> with <paramref name="start"/>, if it doesn't start with <paramref name="start"/> already.
	/// </summary>
	/// <param name="s">The string.</param>
	/// <param name="start">The char to make sure <paramref name="s"/> starts with.</param>
	/// <returns><paramref name="s"/> with <paramref name="start"/> guaranteed to be prepended.</returns>
	public static string EnsureStartsWith(this string s, char start)
	{
		return !s.StartsWith(start) ? start + s : s;
	}
#endif
	/// <summary>
	/// Prepends <paramref name="s"/> with <paramref name="start"/>, if it doesn't start with <paramref name="start"/> already.
	/// </summary>
	/// <param name="s">The string.</param>
	/// <param name="start">The string to make sure <paramref name="s"/> starts with.</param>
	/// <returns><paramref name="s"/> with <paramref name="start"/> guaranteed to be prepended.</returns>
	public static string EnsureStartsWith(this string s, string start)
	{
		return !s.StartsWith(start) ? start + s : s;
	}
#if NET9_0_OR_GREATER
	/// <summary>
	/// Appends <paramref name="s"/> with <paramref name="end"/>, if it doesn't end with <paramref name="end"/> already.
	/// </summary>
	/// <param name="s">The string.</param>
	/// <param name="end">The char to make sure <paramref name="s"/> ends with.</param>
	/// <returns><paramref name="s"/> with <paramref name="end"/> guaranteed to be appended.</returns>
	public static string EnsureEndsWith(this string s, char end)
	{
		return !s.EndsWith(end) ? s + end : s;
	}
#endif
	/// <summary>
	/// Appends <paramref name="s"/> with <paramref name="end"/>, if it doesn't end with <paramref name="end"/> already.
	/// </summary>
	/// <param name="s">The string.</param>
	/// <param name="end">The string to make sure <paramref name="s"/> ends with.</param>
	/// <returns><paramref name="s"/> with <paramref name="end"/> guaranteed to be appended.</returns>
	public static string EnsureEndsWith(this string s, string end)
	{
		return !s.EndsWith(end) ? s + end : s;
	}
	/// <summary>
	/// Truncates <paramref name="s"/> to <paramref name="length"/>.
	/// </summary>
	/// <param name="s">The string.</param>
	/// <param name="length">The max length</param>
	/// <returns>A substring of <paramref name="s"/> if it is longer than <paramref name="length"/>, otherwise returns <paramref name="s"/>.</returns>
	public static string Truncate(this string s, int length)
	{
		return s.Length > length ? s.Substring(0, length) : s;
	}
	/// <summary>
	/// Truncates <paramref name="s"/> to <paramref name="length"/>.
	/// </summary>
	/// <param name="s">The string.</param>
	/// <param name="length">The max length</param>
	/// <returns>A slice of <paramref name="s"/> if it is longer than <paramref name="length"/>, otherwise returns <paramref name="s"/>.</returns>
	public static Span<char> Truncate(this Span<char> s, int length)
	{
		return s.Length > length ? s.Slice(0, length) : s;
	}
	/// <summary>
	/// Truncates <paramref name="s"/> to <paramref name="length"/>.
	/// </summary>
	/// <param name="s">The string.</param>
	/// <param name="length">The max length</param>
	/// <returns>A slice of <paramref name="s"/> if it is longer than <paramref name="length"/>, otherwise returns <paramref name="s"/>.</returns>
	public static ReadOnlySpan<char> Truncate(this ReadOnlySpan<char> s, int length)
	{
		return s.Length > length ? s.Slice(0, length) : s;
	}
}
