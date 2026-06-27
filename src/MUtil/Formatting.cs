namespace MUtil;

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

/// <summary>
/// Fast methods for formatting small numbers.
/// </summary>
public static class Formatting
{
	/// <summary>
	/// All numbers from "00" to "99". Used to write two-digit numbers by indexing into the string.
	/// </summary>
	public const string ZeroToNinetyNine = "00010203040506070809101112131415161718192021222324252627282930313233343536373839404142434445464748495051525354555657585960616263646566676869707172737475767778798081828384858687888990919293949596979899";
	/// <summary>
	/// Writes a two-digit value to <paramref name="dest"/>. Parameter <paramref name="val"/> must be within range 0 to 99.
	/// This is a private method in corefx, taken from here: <see href="https://github.com/dotnet/corefx/blob/master/src/Common/src/CoreLib/System/Globalization/DateTimeFormat.cs"/> 
	/// </summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Write2Digits(int val, Span<char> dest, int offset = 0)
	{
		Debug.Assert(val >= 0 && val <= 99);

		ZeroToNinetyNine.AsSpan(val * 2, 2).CopyTo(dest.Slice(offset));
	}
	/// <summary>
	/// Writes a two-digit value to <paramref name="dest"/>. Parameter <paramref name="val"/> must be within range 0 to 99.
	/// This is a private method in corefx, taken from here: <see href="https://github.com/dotnet/corefx/blob/master/src/Common/src/CoreLib/System/Globalization/DateTimeFormat.cs"/> 
	/// </summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Write2Digits(uint val, Span<char> dest, int offset = 0)
	{
		Debug.Assert(val <= 99);

		ZeroToNinetyNine.AsSpan((int)val * 2, 2).CopyTo(dest.Slice(offset));
	}

	/// <summary>
	/// Writes a two-digit value to <paramref name="dest"/>. Parameter <paramref name="val"/> must be within range 0 to 999.
	/// This is a private method in corefx, taken from here: <see href="https://github.com/dotnet/corefx/blob/master/src/Common/src/CoreLib/System/Globalization/DateTimeFormat.cs"/> 
	/// </summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Write3Digits(int val, Span<char> dest, int offset = 0)
	{
		Debug.Assert(val >= 0 && val <= 999);

		int q = Math.DivRem(val, 100, out int r);

		dest[offset] = (char)('0' + q);
		ZeroToNinetyNine.AsSpan(r * 2, 2).CopyTo(dest.Slice(offset + 1));
	}
	/// <summary>
	/// Writes a two-digit value to <paramref name="dest"/>. Parameter <paramref name="val"/> must be within range 0 to 999.
	/// This is a private method in corefx, taken from here: <see href="https://github.com/dotnet/corefx/blob/master/src/Common/src/CoreLib/System/Globalization/DateTimeFormat.cs"/> 
	/// </summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Write3Digits(uint val, Span<char> dest, int offset = 0)
	{
		Debug.Assert(val >= 0 && val <= 999);

		int q = Math.DivRem((int)val, 100, out int r);

		dest[offset] = (char)('0' + q);
		ZeroToNinetyNine.AsSpan(r * 2, 2).CopyTo(dest.Slice(offset + 1));
	}

	/// <summary>
	/// Writes a two-digit value to <paramref name="dest"/>. Parameter <paramref name="val"/> must be within range 0 to 9999.
	/// This is a private method in corefx, taken from here: <see href="https://github.com/dotnet/corefx/blob/master/src/Common/src/CoreLib/System/Globalization/DateTimeFormat.cs"/> 
	/// </summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Write4Digits(int val, Span<char> dest, int offset = 0)
	{
		Debug.Assert(val >= 0 && val <= 9999);

		int q = Math.DivRem(val, 100, out int r);
		ZeroToNinetyNine.AsSpan(q * 2, 2).CopyTo(dest.Slice(offset));
		ZeroToNinetyNine.AsSpan(r * 2, 2).CopyTo(dest.Slice(offset + 2));
	}
	/// <summary>
	/// Writes a two-digit value to <paramref name="dest"/>. Parameter <paramref name="val"/> must be within range 0 to 9999.
	/// This is a private method in corefx, taken from here: <see href="https://github.com/dotnet/corefx/blob/master/src/Common/src/CoreLib/System/Globalization/DateTimeFormat.cs"/> 
	/// </summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Write4Digits(uint val, Span<char> dest, int offset = 0)
	{
		Debug.Assert(val <= 9999);

		int q = Math.DivRem((int)val, 100, out int r);
		ZeroToNinetyNine.AsSpan(q * 2, 2).CopyTo(dest.Slice(offset));
		ZeroToNinetyNine.AsSpan(r * 2, 2).CopyTo(dest.Slice(offset + 2));
	}

	/// <summary>
	/// Writes a two-digit value to <paramref name="dest"/>. Parameter <paramref name="val"/> must be within range 0 to 99999.
	/// This is a private method in corefx, taken from here: <see href="https://github.com/dotnet/corefx/blob/master/src/Common/src/CoreLib/System/Globalization/DateTimeFormat.cs"/> 
	/// </summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Write5Digits(int val, Span<char> dest, int offset = 0)
	{
		Debug.Assert(val >= 0 && val <= 99999);

		int q = Math.DivRem(val, 100, out int bottom);
		int top = Math.DivRem(q, 100, out int middle);

		dest[offset] = (char)('0' + top);
		ZeroToNinetyNine.AsSpan(middle * 2, 2).CopyTo(dest.Slice(offset + 1));
		ZeroToNinetyNine.AsSpan(bottom * 2, 2).CopyTo(dest.Slice(offset + 3));
	}
	/// <summary>
	/// Writes a two-digit value to <paramref name="dest"/>. Parameter <paramref name="val"/> must be within range 0 to 99999.
	/// This is a private method in corefx, taken from here: <see href="https://github.com/dotnet/corefx/blob/master/src/Common/src/CoreLib/System/Globalization/DateTimeFormat.cs"/> 
	/// </summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Write5Digits(uint val, Span<char> dest, int offset = 0)
	{
		Debug.Assert(val >= 0 && val <= 99999);

		int q = Math.DivRem((int)val, 100, out int bottom);
		int top = Math.DivRem(q, 100, out int middle);

		dest[offset] = (char)('0' + top);
		ZeroToNinetyNine.AsSpan(middle * 2, 2).CopyTo(dest.Slice(offset + 1));
		ZeroToNinetyNine.AsSpan(bottom * 2, 2).CopyTo(dest.Slice(offset + 3));
	}

	/// <summary>
	/// Writes a two-digit value to <paramref name="dest"/>. Parameter <paramref name="val"/> must be within range 0 to 999999.
	/// This is a private method in corefx, taken from here: <see href="https://github.com/dotnet/corefx/blob/master/src/Common/src/CoreLib/System/Globalization/DateTimeFormat.cs"/> 
	/// </summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Write6Digits(int val, Span<char> dest, int offset = 0)
	{
		Debug.Assert(val >= 0 && val <= 999999);

		int q = Math.DivRem(val, 100, out int bottom);
		int top = Math.DivRem(q, 100, out int middle);

		ZeroToNinetyNine.AsSpan(top * 2, 2).CopyTo(dest.Slice(offset));
		ZeroToNinetyNine.AsSpan(middle * 2, 2).CopyTo(dest.Slice(offset + 2));
		ZeroToNinetyNine.AsSpan(bottom * 2, 2).CopyTo(dest.Slice(offset + 4));
	}
	/// <summary>
	/// Writes a two-digit value to <paramref name="dest"/>. Parameter <paramref name="val"/> must be within range 0 to 999999.
	/// This is a private method in corefx, taken from here: <see href="https://github.com/dotnet/corefx/blob/master/src/Common/src/CoreLib/System/Globalization/DateTimeFormat.cs"/> 
	/// </summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Write6Digits(uint val, Span<char> dest, int offset = 0)
	{
		Debug.Assert(val <= 999999);

		int q = Math.DivRem((int)val, 100, out int bottom);
		int top = Math.DivRem(q, 100, out int middle);

		ZeroToNinetyNine.AsSpan(top * 2, 2).CopyTo(dest.Slice(offset));
		ZeroToNinetyNine.AsSpan(middle * 2, 2).CopyTo(dest.Slice(offset + 2));
		ZeroToNinetyNine.AsSpan(bottom * 2, 2).CopyTo(dest.Slice(offset + 4));
	}

	/// <summary>
	/// Writes a two-digit value to <paramref name="dest"/>. Parameter <paramref name="val"/> must be within range 0 to 9999999.
	/// This is a private method in corefx, taken from here: <see href="https://github.com/dotnet/corefx/blob/master/src/Common/src/CoreLib/System/Globalization/DateTimeFormat.cs"/> 
	/// </summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Write7Digits(int val, Span<char> dest, int offset = 0)
	{
		Debug.Assert(val >= 0 && val <= 9999999);

		int q = Math.DivRem(val, 100, out int bottom);
		q = Math.DivRem(q, 100, out int middle2);
		int top = Math.DivRem(q, 100, out int middle1);

		dest[offset] = (char)('0' + top);
		ZeroToNinetyNine.AsSpan(middle1 * 2, 2).CopyTo(dest.Slice(offset + 1));
		ZeroToNinetyNine.AsSpan(middle2 * 2, 2).CopyTo(dest.Slice(offset + 3));
		ZeroToNinetyNine.AsSpan(bottom * 2, 2).CopyTo(dest.Slice(offset + 5));
	}
	/// <summary>
	/// Writes a two-digit value to <paramref name="dest"/>. Parameter <paramref name="val"/> must be within range 0 to 9999999.
	/// This is a private method in corefx, taken from here: <see href="https://github.com/dotnet/corefx/blob/master/src/Common/src/CoreLib/System/Globalization/DateTimeFormat.cs"/> 
	/// </summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Write7Digits(uint val, Span<char> dest, int offset = 0)
	{
		Debug.Assert(val >= 0 && val <= 9999999);

		int q = Math.DivRem((int)val, 100, out int bottom);
		q = Math.DivRem(q, 100, out int middle2);
		int top = Math.DivRem(q, 100, out int middle1);

		dest[offset] = (char)('0' + top);
		ZeroToNinetyNine.AsSpan(middle1 * 2, 2).CopyTo(dest.Slice(offset + 1));
		ZeroToNinetyNine.AsSpan(middle2 * 2, 2).CopyTo(dest.Slice(offset + 3));
		ZeroToNinetyNine.AsSpan(bottom * 2, 2).CopyTo(dest.Slice(offset + 5));
	}
}