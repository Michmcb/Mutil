namespace MUtil.Test
{
	public static class ExtensionsTest
	{
		[Fact]
		public static void TryGet()
		{
			int? x = 1;
			int? y = null;

			Assert.True(x.TryGet(out int valuex));
			Assert.False(y.TryGet(out int valuey));

			Assert.Equal(1, valuex);
			Assert.Equal(0, valuey);
		}
	}
}
