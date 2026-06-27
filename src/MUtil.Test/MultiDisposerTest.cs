namespace MUtil.Test
{
	public static class MultiDisposerTest
	{
		[Fact]
		public static void Behaviour()
		{
			Disposable d1 = new();
			Disposable d2 = new();
			Disposable d3 = new();
			using (MultiDisposer md = new())
			{
				md.Push(d1);
				md.Push(d2);
				md.Push(d3);
			}
			Assert.True(d1.disposed && d3.disposed && d3.disposed);
			d1.disposed = d2.disposed = d3.disposed = false;
			using (MultiDisposer md = new([d1, d2, d3]))
			{
			}
			Assert.True(d1.disposed && d3.disposed && d3.disposed);
			d1.disposed = d2.disposed = d3.disposed = false;
			using (MultiDisposer md = new())
			{
				md.PushRange([d1, d2, d3]);
			}
			Assert.True(d1.disposed && d3.disposed && d3.disposed);
			d1.disposed = d2.disposed = d3.disposed = false;
		}
	}
}
