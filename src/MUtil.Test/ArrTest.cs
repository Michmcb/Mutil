//namespace MUtil.Test
//{
//	using MUtil;
//	using System;

//	public static class ArrTest
//	{
//		private static void ArrEqual<T>(T[] expected, Arr<T> actual)
//		{
//			Assert.Equal(expected.Length, actual.Count);
//			for (int i = 0; i < expected.Length; i++)
//			{
//				Assert.Equal(expected[i], actual[i]);
//			}
//		}
//		[Fact]
//		public static void Properties()
//		{
//			Arr<int> a = new();
//			Assert.False(a.IsReadOnly);
//		}
//		[Fact]
//		public static void Adding()
//		{
//			Arr<int> a = new(2);
//			Assert.False(a.IsReadOnly);
//			Assert.Empty(a);
//			Assert.Equal(0, a.Count);

//			var iter = a.GetEnumerator();
//			Assert.False(iter.MoveNext());
//			Assert.Equal(default, iter.Current);

//			a.Add(1);
//			Assert.Equal(1, a.Count);
//			Assert.Equal(1, a[0]);
//			Assert.Equal(1, Assert.Single(a));

//			a.Add(2);
//			Assert.Equal(2, a.Count);
//			a.Add(3);
//			Assert.Equal(3, a.Count);

//			Assert.Equal(1, a[0]);
//			Assert.Equal(2, a[1]);
//			Assert.Equal(3, a[2]);

//			iter = a.GetEnumerator();
//			Assert.True(iter.MoveNext());
//			Assert.Equal(1, iter.Current);
//			Assert.True(iter.MoveNext());
//			Assert.Equal(2, iter.Current);
//			Assert.True(iter.MoveNext());
//			Assert.Equal(3, iter.Current);
//			Assert.False(iter.MoveNext());
//			Assert.Equal(default, iter.Current);

//			a.Clear();
//			Assert.Empty(a);
//			Assert.Equal(0, a.Count);

//			Arr<int> huge = new(1, Array.MaxLength);
//			Assert.Throws<OutOfMemoryException>(() => huge.Add(1));
//		}
//		[Fact]
//		public static void Contains()
//		{
//			Arr<int> a = [1, 2, 3];
//			Assert.True(a.Contains(1));
//			Assert.False(a.Contains(4));

//			Arr<int> empty = [];
//			Assert.False(empty.Contains(1));
//		}
//		[Fact]
//		public static void Removing()
//		{
//			Arr<int> a = [1, 2, 3];
//			a.RemoveAt(0);
//			ArrEqual([2, 3], a);

//			a = [1, 2, 3];
//			a.RemoveAt(1);
//			ArrEqual([1, 3], a);

//			a = [1, 2, 3];
//			a.RemoveAt(2);
//			ArrEqual([1, 2], a);

//			a = [1, 2, 3];
//			Assert.True(a.Remove(1));
//			ArrEqual([2, 3], a);

//			a = [1, 2, 3];
//			Assert.False(a.Remove(4));
//			ArrEqual([1, 2, 3], a);

//			Assert.Throws<ArgumentOutOfRangeException>(() => a.RemoveAt(-1));
//			Assert.Throws<ArgumentOutOfRangeException>(() => a.RemoveAt(99));

//			a = [];
//			Assert.Throws<ArgumentOutOfRangeException>(() => a.RemoveAt(0));
//		}
//		[Fact]
//		public static void Inserting()
//		{
//			Arr<int> a = [1, 2, 3];
//			a.Insert(0, 4);
//			ArrEqual([4, 1, 2, 3], a);

//			a.Insert(1, 5);
//			ArrEqual([4, 5, 1, 2, 3], a);

//			a.Insert(4, 9);
//			ArrEqual([4, 5, 1, 2, 9, 3], a);

//			a.Insert(6, 10);
//			ArrEqual([4, 5, 1, 2, 9, 3, 10], a);

//			a = new(8);
//			Assert.Throws<ArgumentOutOfRangeException>(() => a.Insert(a.Capacity, 1));

//			Arr<int> empty = [];
//			empty.Insert(0, 1);
//			ArrEqual([1], empty);

//			Arr<int> huge = new(1, Array.MaxLength);
//			Assert.Throws<OutOfMemoryException>(() => huge.Insert(0, 1));
//		}
//		[Fact]
//		public static void Capacity()
//		{
//			Arr<int> collectionInitializer = [1, 2, 3];
//			Assert.Equal(3, collectionInitializer.Capacity);

//			Arr<int> empty = [];
//			Assert.Equal(0, empty.Capacity);

//			Arr<int> requested = new(5);
//			Assert.Equal(5, requested.Capacity);

//			Arr<int> max = new(Array.MaxLength);
//			Assert.Equal(Array.MaxLength, max.Capacity);

//			Assert.Throws<OutOfMemoryException>(() => new Arr<int>(Array.MaxLength + 1));
//		}
//		[Fact]
//		public static void CopyTo()
//		{
//			Arr<int> a = [1, 2, 3];
//			int[] array = new int[3];
//			a.CopyTo(array, 0);
//			Assert.Equal(1, array[0]);
//			Assert.Equal(2, array[1]);
//			Assert.Equal(3, array[2]);

//			array = new int[5];
//			a.CopyTo(array, 0);
//			Assert.Equal(1, array[0]);
//			Assert.Equal(2, array[1]);
//			Assert.Equal(3, array[2]);
//			Assert.Equal(0, array[3]);
//			Assert.Equal(0, array[4]);

//			array = new int[2];
//			Assert.Throws<ArgumentException>(() => a.CopyTo(array, 0));
//		}
//	}
//}
