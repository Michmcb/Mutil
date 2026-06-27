namespace MUtil.Test
{
	using System;
	public sealed class Disposable : IDisposable
	{
		public bool disposed;
		public void Dispose()
		{
			disposed = true;
		}
	}
}
