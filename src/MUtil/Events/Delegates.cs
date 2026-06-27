namespace MUtil.Events;
using System.Threading.Tasks;

/// <summary>
/// An asynchronous event handler.
/// </summary>
/// <typeparam name="TArgs">The arguments type that the handler accepts.</typeparam>
/// <param name="sender">The sender of the event.</param>
/// <param name="args">The arguments.</param>
/// <returns>A task which can be awaited.</returns>
public delegate Task AsyncEventHandler<TArgs>(object? sender, TArgs args);