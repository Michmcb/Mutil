namespace MUtil.Test
{
	using System;
	public static class TestUtil
	{
		public static void ArgOutOfRange(ArgumentOutOfRangeException? ex, string message, string parameter)
		{
			Assert.NotNull(ex);
			Assert.StartsWith(message, ex.Message);
			Assert.Equal(parameter, ex.ParamName);
		}
	}
}
