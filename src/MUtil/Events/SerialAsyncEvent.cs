namespace MUtil.Events;

using System.Collections.Generic;
using System.Threading.Tasks;

/// <summary>
/// Invokes the registered event handlers in serial, waiting for each one to complete before moving onto the next one.
/// </summary>
/// <typeparam name="TArgs">The type of the event args.</typeparam>
public sealed class SerialAsyncEvent<TArgs> : IAsyncEvent<TArgs>
{
	private readonly List<AsyncEventHandler<TArgs>> handlers;
	/// <summary>
	/// Creates a new event with no handlers.
	/// </summary>
	public SerialAsyncEvent()
	{
		handlers = new();
	}
	/// <summary>
	/// All registered handlers.
	/// </summary>
	public IReadOnlyCollection<AsyncEventHandler<TArgs>> Handlers => handlers;
	/// <summary>
	/// Adds a handler.
	/// </summary>
	/// <param name="handler">The handler to add.</param>
	public void AddHandler(AsyncEventHandler<TArgs> handler)
	{
		handlers.Add(handler);
	}
	/// <summary>
	/// Removes a handler. Returns true if the handler was found and removed, false otherwise.
	/// </summary>
	/// <param name="handler">The handler to remove.</param>
	public bool RemoveHandler(AsyncEventHandler<TArgs> handler)
	{
		return handlers.Remove(handler);
	}
	/// <summary>
	/// Removes all registered handlers.
	/// </summary>
	public void Clear()
	{
		handlers.Clear();
	}
	/// <summary>
	/// Invokes all handlers. Handlers are executed in serial; this will wait for one handler to complete before moving on to the next.
	/// </summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="args">The event data.</param>
	/// <returns>A task which completes once all handlers have completed.</returns>
	public async Task Invoke(object? sender, TArgs args)
	{
		foreach (AsyncEventHandler<TArgs> handler in handlers)
		{
			await handler(sender, args);
		}
	}
}
