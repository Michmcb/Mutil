//namespace MUtil;

//using System;
//using System.Buffers;
//using System.Runtime.CompilerServices;

///// <summary>
///// Currently, this is just a wrapper class that encapsulates a <see cref="byte"/> array.
///// </summary>
//public sealed class Utf8String
//{
//	public static readonly Utf8String Empty = new(Array.Empty<byte>());
//	private readonly byte[] chars;
//	private Utf8String(byte[] value, byte _)
//	{
//		chars = value;
//	}
//	/// <summary>
//	/// Creates a new string from the provided byte array as-is, copying the characters.
//	/// </summary>
//	/// <param name="value">The characters to copy.</param>
//	public Utf8String(byte[] value)
//	{
//		chars = new byte[value.Length];
//		value.CopyTo(chars, 0);
//	}
//	/// <summary>
//	/// Creates a new string from the provided span as-is, copying the characters.
//	/// </summary>
//	/// <param name="value">The characters to copy.</param>
//	public Utf8String(ReadOnlySpan<byte> value)
//	{
//		chars = new byte[value.Length];
//		value.CopyTo(chars.AsSpan());
//	}
//	/// <summary>
//	/// Creates a new string from the provided span as-is, copying the characters.
//	/// </summary>
//	/// <param name="value">The characters to copy.</param>
//	public Utf8String(byte c, int count)
//	{
//		chars = new byte[count];
//		chars.AsSpan().Fill(c);
//	}
//#if NET9_0_OR_GREATER
//	/// <summary>
//	/// Creates a <see cref="ReadOnlySpan{T}"/> over this string.
//	/// </summary>
//	/// <returns>A <see cref="ReadOnlySpan{T}"/> that represents this string in its entirety.</returns>
//	public ReadOnlySpan<byte> this[Range range] => AsSpan(range);
//#endif
//	/// <summary>
//	/// Creates a <see cref="ReadOnlySpan{T}"/> over this string.
//	/// </summary>
//	/// <returns>A <see cref="ReadOnlySpan{T}"/> that represents this string in its entirety.</returns>
//	[MethodImpl(MethodImplOptions.AggressiveInlining)]
//	public ReadOnlySpan<byte> AsSpan()
//	{
//		return chars;
//	}
//	/// <summary>
//	/// Creates a <see cref="ReadOnlySpan{T}"/> over this string.
//	/// </summary>
//	/// <returns>A <see cref="ReadOnlySpan{T}"/> that represents this string in its entirety.</returns>
//	[MethodImpl(MethodImplOptions.AggressiveInlining)]
//	public ReadOnlySpan<byte> AsSpan(int start, int length)
//	{
//		return chars.AsSpan(start, length);
//	}
//#if NET9_0_OR_GREATER
//	/// <summary>
//	/// Creates a <see cref="ReadOnlySpan{T}"/> over this string.
//	/// </summary>
//	/// <returns>A <see cref="ReadOnlySpan{T}"/> that represents this string in its entirety.</returns>
//	[MethodImpl(MethodImplOptions.AggressiveInlining)]
//	public ReadOnlySpan<byte> AsSpan(Range range)
//	{
//		(int offset, int length) = range.GetOffsetAndLength(chars.Length);
//		return chars.AsSpan(offset, length);
//	}
//#endif
//	/// <summary>
//	/// 
//	/// </summary>
//	/// <param name="array"></param>
//	/// <returns></returns>
//	public static Utf8String From(byte[] array)
//	{
//		byte[] oursNow = array;
//		return new Utf8String(oursNow);
//	}
//	/// <summary>
//	/// Creates a new <see cref="Utf8String"/> of length <paramref name="length"/> and initializes it after creation, using <paramref name="action"/>.
//	/// </summary>
//	/// <typeparam name="TState">The type of object to pass to <paramref name="action"/>.</typeparam>
//	/// <param name="length">The length of the <see cref="Utf8String"/> to create.</param>
//	/// <param name="state">The object to pass to <paramref name="action"/>.</param>
//	/// <param name="action">The callback that must initialize the string.</param>
//	/// <returns>The created string.</returns>
//	public static Utf8String Create<TState>(int length, TState state, SpanAction<byte, TState> action)
//	{
//		byte[] bytes = new byte[length];
//		action(bytes.AsSpan(), state);
//		return new Utf8String(bytes, default);
//	}
//}
