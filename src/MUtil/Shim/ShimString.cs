#if NETSTANDARD2_0
namespace MUtil;

using MUtil.Dates;
using System;
using System.Buffers;

internal static class ShimString
{
	internal static string Concat(scoped ReadOnlySpan<char> str0, scoped ReadOnlySpan<char> str1)
	{
		int length = checked(str0.Length + str1.Length);
		if (length == 0)
		{
			return string.Empty;
		}

		Span<char> resultSpan = length <= 512 ? stackalloc char[length] : new char[length];

		str0.CopyTo(resultSpan);
		resultSpan = resultSpan.Slice(str0.Length);

		str1.CopyTo(resultSpan);
		resultSpan = resultSpan.Slice(str1.Length);

		return resultSpan.ToString();
	}
	internal static string Concat(scoped ReadOnlySpan<char> str0, scoped ReadOnlySpan<char> str1, scoped ReadOnlySpan<char> str2, scoped ReadOnlySpan<char> str3)
	{
		int length = checked(str0.Length + str1.Length + str2.Length + str3.Length);
		if (length == 0)
		{
			return string.Empty;
		}

		Span<char> resultSpan = length <= 512 ? stackalloc char[length] : new char[length];

		str0.CopyTo(resultSpan);
		resultSpan = resultSpan.Slice(str0.Length);

		str1.CopyTo(resultSpan);
		resultSpan = resultSpan.Slice(str1.Length);

		str2.CopyTo(resultSpan);
		resultSpan = resultSpan.Slice(str2.Length);

		str3.CopyTo(resultSpan);
		resultSpan = resultSpan.Slice(str3.Length);

		return resultSpan.ToString();
	}
	internal static string Create<TState>(int length, TState state, SpanAction<char, TState> action)
	{
		Span<char> str = length <= 512 ? stackalloc char[length] : new char[length];
		action(str, state);
		return str.ToString();
	}
}
#endif