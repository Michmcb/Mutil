namespace MUtil;

using System;

/// <summary>
/// Removes a set of characters from strings.
/// </summary>
public sealed class CharRemover
{
	//public CharRemover(IEnumerable<char> chars)
	//{
	//	this.chars = [..chars];
	//}
#if NET9_0_OR_GREATER
	private readonly System.Buffers.SearchValues<char> chars;
	/// <summary>
	/// Creates a new instance that will remove all instances of <paramref name="chars"/>.
	/// </summary>
	/// <param name="chars">All characters to remove.</param>
	public CharRemover(params char[] chars)
	{
		this.chars = System.Buffers.SearchValues.Create(chars);
	}
#else
	private readonly System.Collections.Generic.HashSet<char> chars;
	/// <summary>
	/// Creates a new instance that will remove all instances of <paramref name="chars"/>.
	/// </summary>
	/// <param name="chars">All characters to remove.</param>
	public CharRemover(params char[] chars)
	{
		this.chars = [.. chars];
	}
#endif
#if NET9_0_OR_GREATER
	/// <summary>
	/// Removes all occurences of the characters to remove from <paramref name="str"/>.
	/// </summary>
	/// <param name="str">The string to remove characters from.</param>
	/// <returns>The new string.</returns>
	public string Remove(scoped ReadOnlySpan<char> str)
	{
		Span<char> newStr = str.Length <= 512 ? stackalloc char[str.Length] : new char[str.Length];
		int w = Remove(str, newStr);
		return new string(newStr[..w]);
	}
	/// <summary>
	/// Removes all occurences of the characters to remove from <paramref name="str"/>,
	/// and writes the new string to <paramref name="dest"/>.
	/// </summary>
	/// <param name="str">The string to remove characters from.</param>
	/// <param name="dest">The destination to write the resultant string.</param>
	/// <returns>The number of characters written to <paramref name="dest"/>.</returns>
	public int Remove(scoped ReadOnlySpan<char> str, scoped Span<char> dest)
	{
		ReadOnlySpan<char> oldStr = str;
		int newIdx = 0;
		while (true)
		{
			int idx = oldStr.IndexOfAny(chars);
			if (idx == -1)
			{
				oldStr.CopyTo(dest[newIdx..]);
				newIdx += oldStr.Length;
				break;
			}
			else
			{
				var copy = oldStr[..idx];
				copy.CopyTo(dest[newIdx..]);
				newIdx += copy.Length;
				if (idx + 1 > oldStr.Length) break;
				oldStr = oldStr[(idx + 1)..];
			}
		}
		return newIdx;
	}
#else
	/// <summary>
	/// Removes all occurences of the characters to remove from <paramref name="str"/>.
	/// </summary>
	/// <param name="str">The string to remove characters from.</param>
	/// <returns>The new string.</returns>
	public string Remove(scoped ReadOnlySpan<char> str)
	{
		char[] newStr = new char[str.Length];
		int i = 0;
		foreach (char c in str)
		{
			if (!chars.Contains(c))
			{
				newStr[i++] = c;
			}
		}
		return new string(newStr, 0, i);
	}
#endif
}
