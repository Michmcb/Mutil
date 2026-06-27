namespace MUtil;

using System;
using System.Diagnostics.CodeAnalysis;

/// <summary>
/// A way of indicating a value or absence of a value. Provides a method to safely get the value.
/// This can also be useful with deserializing JSON, to distinguish between not passing a property, passing null, or passing a value.
/// </summary>
/// <typeparam name="TVal">The type of the value.</typeparam>
public readonly struct Opt<TVal>
{
	private readonly TVal val;
	/// <summary>
	/// Creates a new instance with the provided value.
	/// </summary>
	/// <param name="val">The value.</param>
	public Opt(TVal val)
	{
		this.val = val;
		Ok = true;
	}
	/// <summary>
	/// True if a value is present, false otherwise.
	/// </summary>
	public bool Ok { get; }
	/// <summary>
	/// Returns the value of <see cref="Ok"/>. If <see langword="true"/>, then sets <paramref name="value"/> to the value.
	/// Otherwise, <paramref name="value"/> will be the default value for <typeparamref name="TVal"/>.
	/// </summary>
	/// <param name="value">The contained value, or the default value for <typeparamref name="TVal"/>.</param>
	/// <returns><see langword="true"/> if a value was contained, else <see langword="false"/></returns>
	public bool HasValue([NotNullWhen(true)] out TVal value)
	{
		value = val;
		return Ok;
	}
	/// <summary>
	/// Returns the value if one is present, otherwise returns <paramref name="ifNone"/>.
	/// </summary>
	/// <param name="ifNone">The default value.</param>
	/// <returns>The value or <paramref name="ifNone"/>.</returns>
	[return: NotNullIfNotNull(nameof(ifNone))]
	public TVal ValueOrDefault(TVal ifNone)
	{
		return Ok ? val : ifNone;
	}
	/// <summary>
	/// Gets the value, or throws the exception <paramref name="ex"/>.
	/// </summary>
	/// <param name="ex">The exception to throw.</param>
	public TVal ValueOrException(Exception ex)
	{
		return Ok ? val : throw ex;
	}
	/// <summary>
	/// Gets the value, or throws the exception returned by <paramref name="provider"/>.
	/// </summary>
	/// <param name="provider">Creates an exception to throw.</param>
	public TVal ValueOrException(Func<Exception> provider)
	{
		return Ok ? val : throw provider();
	}
	/// <summary>
	/// Equivalent to creating a new instance.
	/// </summary>
	/// <param name="val">The value.</param>
	public static implicit operator Opt<TVal>(TVal val) => new(val);
}