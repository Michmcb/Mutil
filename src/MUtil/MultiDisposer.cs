namespace MUtil;

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

/// <summary>
/// A class which disposes multiple things when it itself is disposed of, and then clears its collection of disposables.
/// The order in which the objects are disposed is the reverse of the order in which they are added.
/// That is, this is essentially a Stack of <see cref="IDisposable"/>.
/// You can dispose of this object multiple times.
/// </summary>
public sealed class MultiDisposer : IDisposable
{
	/// <summary>
	/// Creates a new instance with an empty stack
	/// </summary>
	public MultiDisposer()
	{
		Disposables = new Stack<IDisposable>();
	}
	/// <summary>
	/// Creates a new instance which disposes of all <paramref name="disposables"/> in reverse order.
	/// </summary>
	/// <param name="disposables">The objects to dispose of once this instance is disposed of.</param>
	public MultiDisposer(IEnumerable<IDisposable> disposables)
	{
		Disposables = new Stack<IDisposable>(disposables);
	}
	/// <summary>
	/// The objects which will be disposed of when this object is disposed
	/// </summary>
	public Stack<IDisposable> Disposables { get; }
	/// <summary>
	/// Adds <paramref name="disposable"/> to the top of the stack of disposables. It will be the first one disposed of.
	/// </summary>
	/// <param name="disposable">The object to dispose of once this instance is disposed of.</param>
	/// <returns>This instance.</returns>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Push(IDisposable disposable)
	{
		Disposables.Push(disposable);
	}
	/// <summary>
	/// Adds <paramref name="disposables"/> to the top of the stack of disposables, in order.
	/// </summary>
	/// <param name="disposables">The objects to dispose of once this instance is disposed of.</param>
	/// <returns>This instance.</returns>
	public void PushRange(IEnumerable<IDisposable> disposables)
	{
		foreach (IDisposable d in disposables)
		{
			Disposables.Push(d);
		}
	}
	/// <summary>
	/// Disposes of all <see cref="Disposables"/>, and empties the stack.
	/// Not thread safe.
	/// </summary>
	public void Dispose()
	{
#if NET9_0_OR_GREATER
		while (Disposables.TryPop(out IDisposable? d))
		{
			d.Dispose();
		}
#else
		while (Disposables.Count > 0)
		{
			Disposables.Pop().Dispose();
		}
#endif

	}
}
