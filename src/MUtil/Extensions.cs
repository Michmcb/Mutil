namespace MUtil;

using System;

/// <summary>
/// Extension methods.
/// </summary>
public static class Extensions
{
	/// <summary>
	/// Returns <typeparamref name="TVal"/> if successful, otherwise throws <typeparamref name="TErr"/>.
	/// </summary>
	/// <typeparam name="TVal">The success value.</typeparam>
	/// <typeparam name="TErr">The failure exception.</typeparam>
	/// <param name="m"></param>
	/// <returns>Returns <typeparamref name="TVal"/> if successful.</returns>
	public static TVal ValueOrException<TVal, TErr>(this Maybe<TVal, TErr> m) where TErr : Exception
	{
		return m.Success(out var val, out var ex) ? val : throw ex;
	}
	/// <summary>
	/// Returns <see cref="Nullable{T}.HasValue"/>, and sets <paramref name="value"/> to <paramref name="nullableValue"/>, coalescing to <see langword="default"/>.
	/// </summary>
	/// <typeparam name="T"></typeparam>
	/// <param name="nullableValue"></param>
	/// <param name="value"></param>
	/// <returns></returns>
	public static bool TryGet<T>(this T? nullableValue, out T value) where T : struct
	{
		value = nullableValue ?? default;
		return nullableValue.HasValue;
	}
}
