//namespace MUtil.Test.Utf8String
//{
//	using MUtil;
//	public static class Creation
//	{
//		[Fact]
//		public static void Ctor()
//		{
//			Utf8String u8 = new("foobarbaz"u8);
//			Assert.Equal("foobarbaz"u8, u8.AsSpan());

//			Utf8String u82 = new("foobarbaz"u8.ToArray());
//			Assert.Equal("foobarbaz"u8, u82.AsSpan());

//			Utf8String u83 = new(0x20, 5);
//			Assert.Equal("     "u8, u83.AsSpan());
//		}
//		[Fact]
//		public static void Create()
//		{
//			Utf8String u8 = Utf8String.Create(10, (byte)0x41, (str, state) =>
//			{
//				for (int i = 0; i < 10; i++)
//				{
//					str[i] = state++;
//				}
//			});
//			Assert.Equal("ABCDEFGHIJ"u8, u8.AsSpan());
//		}
//		[Fact]
//		public static void Span()
//		{
//			Utf8String u8 = new("foobarbaz"u8);
//			Assert.Equal("foobarbaz"u8, u8.AsSpan());
//			Assert.Equal("foo"u8, u8.AsSpan(0, 3));
//			Assert.Equal("bar"u8, u8.AsSpan(3..6));
//			Assert.Equal("baz"u8, u8[6..9]);
//		}
//		[Fact]
//		public static void Empty()
//		{
//			Assert.Equal(""u8, Utf8String.Empty.AsSpan());
//		}
//	}
//}
