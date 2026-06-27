namespace MUtil.Test
{
	public static class ErrMsgTest
	{
		[Fact]
		public static void Behaviour()
		{
			ErrMsg<int> e = new(10, "blah");
			Assert.Equal(10, e.Code);
			Assert.Equal("blah", e.Message);
			Assert.Equal("blah", e.ToString());
		}
	}
}
