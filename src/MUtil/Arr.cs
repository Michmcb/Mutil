//namespace MUtil;

//using System;
//using System.Collections;
//using System.Collections.Generic;
//using System.Collections.ObjectModel;
//using System.Linq;
//using System.Runtime.CompilerServices;
//public static class Arr
//{
//	private static class EmptyArr<T>
//	{
//		internal static readonly Arr<T> Val = new(Array.Empty<T>());
//	}
//	public static Arr<T> Empty<T>()
//	{
//		return EmptyArr<T>.Val;
//	}
//}
//// TODO try to achieve as much feature parity with List<T> as we can, so in most cases we can just swap them out.
//#if NET9_0_OR_GREATER
//[CollectionBuilder(typeof(ArrCreator), nameof(ArrCreator.Create))]
//#endif
//public sealed class Arr<T> : IList<T>, IReadOnlyList<T>
//{
//	private const int initCapacity = 8;
//	private T[] array;
//	/// <summary>
//	/// The current index target for insertion, and also the count of elements added to our array.
//	/// </summary>
//	private int idx;
//	internal Arr(T[] array)
//	{
//		this.array = array;
//		idx = array.Length;
//	}
//	/// <summary>
//	/// Creates an empty array, with a default initial capacity.
//	/// </summary>
//	public Arr()
//	{
//		array = new T[initCapacity];
//	}
//	/// <summary>
//	/// Creates an empty array with the specified <paramref name="capacity"/>.
//	/// </summary>
//	/// <param name="capacity">The capacity of the array.</param>
//	public Arr(int capacity)
//	{
//		array = new T[capacity];
//	}
//	/// <summary>
//	/// Creates an array which contains all elements copied from <paramref name="items"/>.
//	/// </summary>
//	/// <param name="items">The items to copy into this array.</param>
//	public Arr(Arr<T> items)
//	{
//		array = new T[items.array.Length];
//		Array.Copy(items.array, array, items.array.Length);
//		idx = items.array.Length;
//	}
//	/// <summary>
//	/// Creates an array which contains all elements copied from <paramref name="items"/>.
//	/// </summary>
//	/// <param name="items">The items to copy into this array.</param>
//	public Arr(List<T> items)
//	{
//		array = new T[items.Count];
//		items.CopyTo(array);
//		idx = items.Count;
//	}
//	/// <summary>
//	/// Creates an array which contains all elements copied from <paramref name="items"/>.
//	/// </summary>
//	/// <param name="items">The items to copy into this array.</param>
//	public Arr(IEnumerable<T> items)
//	{
//		if (items is ICollection<T> c)
//		{
//			array = new T[c.Count];
//			c.CopyTo(array, 0);
//			idx = c.Count;
//		}
//		else
//		{
//#if NETSTANDARD2_0
//			array = (new T[initCapacity]);
//#else
//			array = items.TryGetNonEnumeratedCount(out int count)
//				? (new T[count])
//				: (new T[initCapacity]);
//#endif
//			using IEnumerator<T> iter = items.GetEnumerator();
//			while (iter.MoveNext())
//			{
//				Add(iter.Current);
//			}
//		}
//	}
//	/// <summary>
//	/// Creates an array which contains all elements copied from <paramref name="items"/>.
//	/// </summary>
//	/// <param name="items">The items to copy into this array.</param>
//	public Arr(scoped ref ReadOnlySpan<T> items)
//	{
//		// IEnumerable
//		array = new T[items.Length];
//		items.CopyTo(array);
//		idx = items.Length;
//	}
//	/// <summary>
//	/// Creates an array filled with <paramref name="count"/> number of <paramref name="item"/> elements.
//	/// </summary>
//	/// <param name="item">The item to fill the array with.</param>
//	/// <param name="count">The number of items to fill the array with.</param>
//	public Arr(T item, int count)
//	{
//		array = new T[count];
//#if NET9_0_OR_GREATER
//		Array.Fill(array, item);
//#else
//		if (!typeof(T).IsValueType && array.GetType() != typeof(T[]))
//		{
//			for (int i = 0; i < array.Length; i++)
//			{
//				array[i] = item;
//			}
//		}
//		else
//		{
//			new Span<T>(array).Fill(item);
//		}
//#endif
//		idx = count;
//	}
//	/// <summary>
//	/// Gets or sets the element at the specified index.
//	/// </summary>
//	/// <param name="index">The zero-based index of the element to get or set.</param>
//	/// <returns>The element at <paramref name="index"/>.</returns>
//	/// <exception cref="IndexOutOfRangeException"/>
//	public T this[int index] { get => array[index]; set => array[index] = value; }
//#if NET9_0_OR_GREATER
//	/// <summary>
//	/// Gets or sets the element at the specified index.
//	/// </summary>
//	/// <param name="index">The index of the element to get or set.</param>
//	/// <returns>The element at <paramref name="index"/>.</returns>
//	/// <exception cref="IndexOutOfRangeException"/>
//	public T this[Index index] { get => array[index]; set => array[index] = value; }
//	/// <summary>
//	/// Gets the elements within the specified range.
//	/// </summary>
//	/// <param name="range">The range of elements to get.</param>
//	/// <returns>The elements within <paramref name="range"/>.</returns>
//	/// <exception cref="IndexOutOfRangeException"/>
//	public Span<T> this[Range range] => array[range];
//#endif
//	/// <summary>
//	/// The number of elements.
//	/// </summary>
//	public int Count => idx;
//	/// <summary>
//	/// The capacity of the underlying array.
//	/// </summary>
//	public int Capacity => array.Length;
//	/// <summary>
//	/// Always <see langword="false"/>.
//	/// </summary>
//	public bool IsReadOnly => false;
//	/// <summary>
//	/// Ensures that the capacity of this array is at least <paramref name="capacity"/>.
//	/// If this array is smaller than <paramref name="capacity"/>, then it will be grown
//	/// to be at least the specified <paramref name="capacity"/>.
//	/// </summary>
//	/// <param name="capacity">The minimum capacity to ensure.</param>
//	/// <returns>The new capacity of this array; it may be more than requested.</returns>
//	public int EnsureCapacity(int capacity)
//	{
//		//Array.Sort() - Key/Value overloads exist

//		// Can't have more than array's max length
//		// Asking for way too many elements...just let Resize throw an exception
//		if (array.Length < capacity)
//		{
//			Grow(capacity);
//		}
//		return array.Length;
//	}
//	private void Grow(int capacity)
//	{
//		int cap = GetCapacity(capacity);
//		Array.Resize(ref array, cap);
//	}
//	private int GetCapacity(int capacity)
//	{
//		int newCapacity = array.Length <= initCapacity ? initCapacity : array.Length * 2;
//		// Can't have more than array's max length
//#if NETSTANDARD2_0
//		if ((uint)newCapacity > 0x7FFFFFC7) newCapacity = 0x7FFFFFC7;
//#else
//		if ((uint)newCapacity > Array.MaxLength) newCapacity = Array.MaxLength;
//#endif
//		// Requested capacity is larger than an Array's max length
//		// Just return the capacity, and the caller will get an array length exception
//		if (newCapacity < capacity) newCapacity = capacity;
//		return newCapacity;
//	}
//	/// <summary>
//	/// Adds <paramref name="item"/> to the end of this array.
//	/// </summary>
//	/// <param name="item">The item to add.</param>
//	public void Add(T item)
//	{
//		if (idx >= array.Length)
//		{
//			Grow(array.Length + 1);
//		}
//		array[idx++] = item;
//	}
//	/// <summary>
//	/// Adds <paramref name="items"/> to the end of this array.
//	/// </summary>
//	/// <param name="items">The items to add.</param>
//	public void AddRange(Arr<T> items)
//	{
//		if (array.Length - idx < items.Count)
//		{
//			Grow(checked(idx + items.Count));
//		}
//		Array.Copy(items.array, 0, array, idx, items.Count);
//		idx += items.Count;
//	}
//	/// <summary>
//	/// Adds <paramref name="items"/> to the end of this array.
//	/// </summary>
//	/// <param name="items">The items to add.</param>
//	public void AddRange(List<T> items)
//	{
//		if (array.Length - idx < items.Count)
//		{
//			Grow(checked(idx + items.Count));
//		}
//		items.CopyTo(array, idx);
//		idx += items.Count;
//	}
//	/// <summary>
//	/// Adds <paramref name="items"/> to the end of this array.
//	/// </summary>
//	/// <param name="items">The items to add.</param>
//	public void AddRange(IEnumerable<T> items)
//	{
//		if (items is ICollection<T> c)
//		{
//			int len = c.Count;
//			if (len > 0)
//			{
//				if (array.Length - idx < len)
//				{
//					Grow(checked(len + idx));
//				}
//				c.CopyTo(array, idx);
//				idx += len;
//			}
//		}
//		else
//		{
//			using IEnumerator<T> iter = items.GetEnumerator();
//			while (iter.MoveNext())
//			{
//				Add(iter.Current);
//			}
//		}
//	}
//	/// <summary>
//	/// Adds <paramref name="items"/> to the end of this array.
//	/// </summary>
//	/// <param name="items">The items to add.</param>
//	public void AddRange(scoped ReadOnlySpan<T> items)
//	{
//		if (array.Length - idx < items.Length)
//		{
//			Grow(array.Length + items.Length);
//		}
//		items.CopyTo(array.AsSpan(idx));
//		idx += items.Length;
//	}
//	/// <summary>
//	/// Adds <paramref name="items"/> to the end of this array.
//	/// </summary>
//	/// <param name="items">The items to add.</param>
//	public void AddRange(params T[] items)
//	{
//		if (array.Length - idx < items.Length)
//		{
//			Grow(array.Length + items.Length);
//		}
//		Array.Copy(items, 0, array, idx, items.Length);
//		idx += items.Length;
//	}
//	/// <summary>
//	/// Inserts <paramref name="item"/> into the array at the specified index.
//	/// </summary>
//	/// <param name="index">The index at which to insert the item.</param>
//	/// <param name="item">The item to insert.</param>
//	public void Insert(int index, T item)
//	{
//		CheckIndex(index);
//		if (idx >= array.Length)
//		{
//			Grow(array.Length + 1);
//		}
//		// push elements forwards
//		// 012345 (length 6, current elements 4)
//		// Insert at element 2, that means we copy elements 2, 3, 4 forwards by 1.
//		// 4 - 2 + 1 = 3; elements 2, 3, 4.
//		int len = idx - index + 1;
//		Array.Copy(array, index, array, index + 1, len);
//		array[index] = item;
//		idx++;
//	}
//	// TODO InsertRange()
//	/// <summary>
//	/// Reverses the elements in this array.
//	/// </summary>
//	public void Reverse()
//	{
//		Array.Reverse(array);
//	}
//	/// <summary>
//	/// Reverses a subset of elements in this array.
//	/// </summary>
//	/// <param name="index"></param>
//	/// <param name="length"></param>
//	/// <exception cref="ArgumentOutOfRangeException"/>
//	/// <exception cref="ArgumentException"/>
//	public void Reverse(int index, int length)
//	{
//		Array.Reverse(array, index, length);
//	}
//	/// <summary>
//	/// Removes the first occurence of <paramref name="item"/> from this array.
//	/// </summary>
//	/// <param name="item">The item to remove.</param>
//	/// <returns><see langword="true"/> if the item was successfully removed, otherwise <see langword="false"/>.</returns>
//	public bool Remove(T item)
//	{
//		int index = IndexOf(item);
//		if (index == -1) return false;
//		RemoveAt(index);
//		return true;
//	}
//	/// <summary>
//	/// Removes the element at <paramref name="index"/>.
//	/// </summary>
//	/// <param name="index">The index of the element to remove.</param>
//	public void RemoveAt(int index)
//	{
//		CheckIndex(index);
//		// Push elements backwards
//		// 012345 (length 6, current elements 4)
//		// Remove at element 2, that means we copy elements 3, 4 backwards by 1.
//		int len = idx - index - 1;
//		Array.Copy(array, index + 1, array, index, len);
//		--idx;
//	}
//	// TODO RemoveRange
//	///// <summary>
//	///// Removes all the elements that match the conditions defined by the specified predicate.
//	///// </summary>
//	///// <param name="match">The predicate delegate to use for matching.</param>
//	///// <returns>The number of elements removed.</returns>
//	//public int RemoveAll(Predicate<T> match)
//	//{
//	//	throw new NotImplementedException();
//	//}
//	/// <summary>
//	/// Shrinks the array if needed, so it exactly fits the number of elements added.
//	/// </summary>
//	public void TrimExcess()
//	{
//		if (idx > array.Length)
//		{
//			Array.Resize(ref array, idx);
//		}
//	}
//	/// <summary>
//	/// Removes all elements from the array.
//	/// </summary>
//	public void Clear()
//	{
//		Array.Clear(array, 0, array.Length);
//		idx = 0;
//	}
//	// Copying
//	/// <summary>
//	/// Copies the entire array to another <paramref name="array"/>, starting at index <paramref name="arrayIndex"/>.
//	/// </summary>
//	/// <param name="array">The destination array.</param>
//	/// <param name="arrayIndex">The index in the destination <paramref name="array"/> at which copying begins.</param>
//	public void CopyTo(T[] array, int arrayIndex)
//	{
//		this.array.CopyTo(array, arrayIndex);
//	}
//	/// <summary>
//	/// Copies the entire array to <paramref name="destination"/>.
//	/// </summary>
//	/// <param name="destination">The desination span.</param>
//	public void CopyTo(Span<T> destination)
//	{
//		array.CopyTo(destination);
//	}
//	/// <summary>
//	/// Copies the entire array to <paramref name="destination"/>.
//	/// </summary>
//	/// <param name="destination">The desination memory.</param>
//	public void CopyTo(Memory<T> destination)
//	{
//		array.CopyTo(destination);
//	}
//	// Finding things
//	/// <summary>
//	/// Determines if <paramref name="item"/> is in this array.
//	/// </summary>
//	/// <param name="item">The object to find.</param>
//	/// <returns><see langword="true"/> if found, otherwise <see langword="false"/>.</returns>
//	public bool Contains(T item)
//	{
//		return idx != 0 && Array.IndexOf(array, item) != -1;
//	}
//	/// <summary>
//	/// Searches for <paramref name="item"/>, and returns the index of the first occurence.
//	/// </summary>
//	/// <param name="item">The item to search for.</param>
//	/// <returns>The index of the first occurence of this item, or -1 if not found.</returns>
//	public int IndexOf(T item)
//	{
//		return Array.IndexOf(array, item);
//	}
//	/// <summary>
//	/// Searches for <paramref name="item"/>, and returns the index of the first occurence.
//	/// </summary>
//	/// <param name="item">The item to search for.</param>
//	/// <param name="index">The index to start searching at.</param>
//	/// <returns>The index of the first occurence of this item, or -1 if not found.</returns>
//	public int IndexOf(T item, int index)
//	{
//		return Array.IndexOf(array, item, index);
//	}
//	/// <summary>
//	/// Searches for <paramref name="item"/>, and returns the index of the first occurence.
//	/// </summary>
//	/// <param name="item">The item to search for.</param>
//	/// <param name="index">The index to start searching at.</param>
//	/// <param name="count">The number of elements to search.</param>
//	/// <returns>The index of the first occurence of this item, or -1 if not found.</returns>
//	public int IndexOf(T item, int index, int count)
//	{
//		return Array.IndexOf(array, item, index, count);
//	}
//	/// <summary>
//	/// Searches for <paramref name="item"/>, and returns the index of the last occurence.
//	/// </summary>
//	/// <param name="item">The item to search for.</param>
//	/// <returns>The index of the last occurence of this item, or -1 if not found.</returns>
//	public int LastIndexOf(T item)
//	{
//		return Array.LastIndexOf(array, item);
//	}
//	/// <summary>
//	/// Searches for <paramref name="item"/>, and returns the index of the last occurence.
//	/// </summary>
//	/// <param name="item">The item to search for.</param>
//	/// <param name="index">The index to start searching backwards at.</param>
//	/// <returns>The index of the last occurence of this item, or -1 if not found.</returns>
//	public int LastIndexOf(T item, int index)
//	{
//		return Array.LastIndexOf(array, item, index);
//	}
//	/// <summary>
//	/// Searches for <paramref name="item"/>, and returns the index of the last occurence.
//	/// </summary>
//	/// <param name="item">The item to search for.</param>
//	/// <param name="index">The index to start searching backwards at.</param>
//	/// <param name="count">The number of elements to search.</param>
//	/// <returns>The index of the last occurence of this item, or -1 if not found.</returns>
//	public int LastIndexOf(T item, int index, int count)
//	{
//		return Array.LastIndexOf(array, item, index, count);
//	}
//	/// <summary>
//	/// Determines if any elements in this array match the specified predicate.
//	/// </summary>
//	/// <param name="match">The predicate delegate to use for matching.</param>
//	/// <returns><see langword="true"/> if this array contains one or more matching elements, otherwise <see langword="false"/>.</returns>
//	public bool Exists(Predicate<T> match)
//	{
//		return Array.Exists(array, match);
//	}
//	/// <summary>
//	/// Searches for the first element that matches the specified predicate, and returns that element.
//	/// </summary>
//	/// <param name="match">The predicate delegate to use for matching.</param>
//	/// <returns>The first match found, otherwise the default value for <typeparamref name="T"/>.</returns>
//	public T? Find(Predicate<T> match)
//	{
//		return Array.Find(array, match);
//	}
//	/// <summary>
//	/// Searches for the last element that matches the specified predicate, and returns that element.
//	/// </summary>
//	/// <param name="match">The predicate delegate to use for matching.</param>
//	/// <returns>The last match found, otherwise the default value for <typeparamref name="T"/>.</returns>
//	public T? FindLast(Predicate<T> match)
//	{
//		return Array.FindLast(array, match);
//	}
//	/// <summary>
//	/// Gets all elements that match the specified predicate.
//	/// </summary>
//	/// <param name="match">The predicate delegate to use for matching.</param>
//	/// <returns>An <see cref="Arr{T}"/> that contains all matches found.</returns>
//	public Arr<T> FindAll(Predicate<T> match)
//	{
//		return new(Array.FindAll(array, match));
//	}
//	/// <summary>
//	/// Searches for an element that matches the predicate, and returns the index of the first match.
//	/// </summary>
//	/// <param name="match">The predicate delegate to use for matching.</param>
//	/// <returns>The index of the first occurence of this item, or -1 if not found.</returns>
//	public int FindIndex(Predicate<T> match)
//	{
//		return Array.FindIndex(array, match);
//	}
//	/// <summary>
//	/// Searches for an element that matches the predicate, and returns the index of the first match.
//	/// </summary>
//	/// <param name="match">The predicate delegate to use for matching.</param>
//	/// <param name="index">The index to start searching backwards at.</param>
//	/// <returns>The index of the first occurence of this item, or -1 if not found.</returns>
//	public int FindIndex(int index, Predicate<T> match)
//	{
//		return Array.FindIndex(array, index, match);
//	}
//	/// <summary>
//	/// Searches for an element that matches the predicate, and returns the index of the first match.
//	/// </summary>
//	/// <param name="match">The predicate delegate to use for matching.</param>
//	/// <param name="index">The index to start searching backwards at.</param>
//	/// <param name="count">The number of elements to search.</param>
//	/// <returns>The index of the first occurence of this item, or -1 if not found.</returns>
//	public int FindIndex(int index, int count, Predicate<T> match)
//	{
//		return Array.FindIndex(array, index, count, match);
//	}
//	/// <summary>
//	/// Searches for an element that matches the predicate, and returns the index of the last match.
//	/// </summary>
//	/// <param name="match">The predicate delegate to use for matching.</param>
//	/// <returns>The index of the last occurence of this item, or -1 if not found.</returns>
//	public int FindLastIndex(Predicate<T> match)
//	{
//		return Array.FindLastIndex(array, match);
//	}
//	/// <summary>
//	/// Searches for an element that matches the predicate, and returns the index of the last match.
//	/// </summary>
//	/// <param name="match">The predicate delegate to use for matching.</param>
//	/// <param name="index">The index to start searching backwards at.</param>
//	/// <returns>The index of the last occurence of this item, or -1 if not found.</returns>
//	public int FindLastIndex(int index, Predicate<T> match)
//	{
//		return Array.FindLastIndex(array, index, match);
//	}
//	/// <summary>
//	/// Searches for an element that matches the predicate, and returns the index of the last match.
//	/// </summary>
//	/// <param name="match">The predicate delegate to use for matching.</param>
//	/// <param name="index">The index to start searching backwards at.</param>
//	/// <param name="count">The number of elements to search.</param>
//	/// <returns>The index of the last occurence of this item, or -1 if not found.</returns>
//	public int FindLastIndex(int index, int count, Predicate<T> match)
//	{
//		return Array.FindLastIndex(array, index, count, match);
//	}
//	/// <summary>
//	/// 
//	/// </summary>
//	/// <param name="value"></param>
//	/// <returns></returns>
//	public int BinarySearch(T value)
//	{
//		return Array.BinarySearch(array, value);
//	}
//	public int BinarySearch(T value, IComparer<T>? comparer)
//	{
//		return Array.BinarySearch(array, value, comparer);
//	}
//	public int BinarySearch(T value, int index, int length)
//	{
//		return Array.BinarySearch(array, index, length, value);
//	}
//	public int BinarySearch(T value, int index, int length, IComparer<T>? comparer)
//	{
//		return Array.BinarySearch(array, index, length, value, comparer);
//	}
//	// Sorting things
//	/// <summary>
//	/// Sorts the elements in this array using the default comparer.
//	/// </summary>
//	public void Sort()
//	{
//		Array.Sort(array);
//	}
//	/// <summary>
//	/// Sorts the elements in this array using <paramref name="comparison"/>.
//	/// </summary>
//	/// <param name="comparison">The comparison to use when comparing elements.</param>
//	public void Sort(Comparison<T> comparison)
//	{
//		Array.Sort(array, comparison);
//	}
//	/// <summary>
//	/// Sorts the elements in this array using <paramref name="comparer"/>.
//	/// </summary>
//	/// <param name="comparer">The comparer to use when comparing elements.</param>
//	public void Sort(IComparer<T> comparer)
//	{
//		Array.Sort(array, comparer);
//	}
//	/// <summary>
//	/// Sorts a range of elements in this array using the default comparer.
//	/// </summary>
//	/// <param name="index">The starting index of the range to sort.</param>
//	/// <param name="length">The length of the range to sort.</param>
//	public void Sort(int index, int length)
//	{
//		Array.Sort(array, index, length);
//	}
//	/// <summary>
//	/// Sorts a range of elements in this array using <paramref name="comparer"/>.
//	/// </summary>
//	/// <param name="index">The starting index of the range to sort.</param>
//	/// <param name="length">The length of the range to sort.</param>
//	/// <param name="comparer">The comparer to use when comparing elements.</param>
//	public void Sort(int index, int length, IComparer<T> comparer)
//	{
//		Array.Sort(array, index, length, comparer);
//	}
//	// Conversion
//	/// <summary>
//	/// Returns a <see cref="ReadOnlyCollection{T}"/> that wraps this array.
//	/// </summary>
//	/// <returns>A <see cref="ReadOnlyCollection{T}"/> that wraps this array.</returns>
//	public ReadOnlyCollection<T> AsReadOnly()
//	{
//		return new ReadOnlyCollection<T>(array);
//	}
//	/// <summary>
//	/// Converts the elements to another type, and returns a new array with the converted elements.
//	/// </summary>
//	/// <typeparam name="TOutput">The type of converted elements.</typeparam>
//	/// <param name="converter">The converter delegate.</param>
//	/// <returns>An array of converted elements.</returns>
//	public Arr<TOutput> ConvertAll<TOutput>(Converter<T, TOutput> converter)
//	{
//		TOutput[] outputs = new TOutput[array.Length];
//		for (int i = 0; i < outputs.Length; i++)
//		{
//			outputs[i] = converter(array[i]);
//		}
//		return new Arr<TOutput>(outputs);
//	}
//	[MethodImpl(MethodImplOptions.AggressiveInlining)]
//	public ArraySegment<T> AsSegment() { return new ArraySegment<T>(array); }
//	[MethodImpl(MethodImplOptions.AggressiveInlining)]
//	public ArraySegment<T> AsSegment(int offset, int count) { return new ArraySegment<T>(array, offset, count); }
//	[MethodImpl(MethodImplOptions.AggressiveInlining)]
//	public Span<T> AsSpan() { return array.AsSpan(); }
//	[MethodImpl(MethodImplOptions.AggressiveInlining)]
//	public Span<T> AsSpan(int start) { return array.AsSpan(start); }
//	[MethodImpl(MethodImplOptions.AggressiveInlining)]
//	public Span<T> AsSpan(int start, int length) { return array.AsSpan(start, length); }
//	[MethodImpl(MethodImplOptions.AggressiveInlining)]
//	public Memory<T> AsMemory() { return array.AsMemory(); }
//	[MethodImpl(MethodImplOptions.AggressiveInlining)]
//	public Memory<T> AsMemory(int start) { return array.AsMemory(start); }
//	[MethodImpl(MethodImplOptions.AggressiveInlining)]
//	public Memory<T> AsMemory(int start, int length) { return array.AsMemory(start, length); }
//	[MethodImpl(MethodImplOptions.AggressiveInlining)]
//	public ReadOnlySpan<T> AsReadOnlySpan() { return array.AsSpan(); }
//	[MethodImpl(MethodImplOptions.AggressiveInlining)]
//	public ReadOnlySpan<T> AsReadOnlySpan(int start) { return array.AsSpan(start); }
//	[MethodImpl(MethodImplOptions.AggressiveInlining)]
//	public ReadOnlySpan<T> AsReadOnlySpan(int start, int length) { return array.AsSpan(start, length); }
//	[MethodImpl(MethodImplOptions.AggressiveInlining)]
//	public ReadOnlyMemory<T> AsReadOnlyMemory() { return array.AsMemory(); }
//	[MethodImpl(MethodImplOptions.AggressiveInlining)]
//	public ReadOnlyMemory<T> AsReadOnlyMemory(int start) { return array.AsMemory(start); }
//	[MethodImpl(MethodImplOptions.AggressiveInlining)]
//	public ReadOnlyMemory<T> AsReadOnlyMemory(int start, int length) { return array.AsMemory(start, length); }
//#if NET9_0_OR_GREATER
//	[MethodImpl(MethodImplOptions.AggressiveInlining)]
//	public Span<T> AsSpan(Index startIndex) { return array.AsSpan(startIndex); }
//	[MethodImpl(MethodImplOptions.AggressiveInlining)]
//	public Span<T> AsSpan(Range range) { return array.AsSpan(range); }
//	[MethodImpl(MethodImplOptions.AggressiveInlining)]
//	public Memory<T> AsMemory(Index startIndex) { return array.AsMemory(startIndex); }
//	[MethodImpl(MethodImplOptions.AggressiveInlining)]
//	public Memory<T> AsMemory(Range range) { return array.AsMemory(range); }
//	[MethodImpl(MethodImplOptions.AggressiveInlining)]
//	public ReadOnlySpan<T> AsReadOnlySpan(Index startIndex) { return array.AsSpan(startIndex); }
//	[MethodImpl(MethodImplOptions.AggressiveInlining)]
//	public ReadOnlySpan<T> AsReadOnlySpan(Range range) { return array.AsSpan(range); }
//	[MethodImpl(MethodImplOptions.AggressiveInlining)]
//	public ReadOnlyMemory<T> AsReadOnlyMemory(Index startIndex) { return array.AsMemory(startIndex); }
//	[MethodImpl(MethodImplOptions.AggressiveInlining)]
//	public ReadOnlyMemory<T> AsReadOnlyMemory(Range range) { return array.AsMemory(range); }
//#endif
//	// Iteration
//	public IEnumerator<T> GetEnumerator()
//	{
//		return new ArrIter(array, idx == 0 ? -1 : idx);
//	}
//	IEnumerator IEnumerable.GetEnumerator()
//	{
//		return GetEnumerator();
//	}
//	private void CheckIndex(int index)
//	{
//		if ((uint)index > idx)
//		{
//			throw new ArgumentOutOfRangeException(nameof(index), string.Concat("Index ", index.ToString(), " is out of range; length is ", idx.ToString()));
//		}
//	}
//#pragma warning disable CS8601 // Possible null reference assignment.
//#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
//#pragma warning disable CS8603 // Possible null reference return.
//	private struct ArrIter : IEnumerator<T>
//	{
//		private readonly T[] array;
//		private readonly int max;
//		private int idx;
//		private T current;
//		public ArrIter(T[] array, int max)
//		{
//			this.array = array;
//			this.max = max;
//			current = default;
//		}
//		public readonly T Current => current;
//		readonly object IEnumerator.Current => current;
//		public bool MoveNext()
//		{
//			// How this method is supposed to work is...
//			// #1 If the collection is empty, always return false (i.e. if idx >= max)
//			// #2 First call sets position to index 0
//			// #3 Calling this when at end of collection returns false (so length 3 means MoveNext at 2 returns false)
//			// #4 Current is supposed to return default if MoveNext() just returned false
//			if (idx < max)
//			{
//				current = array[idx++];
//				return true;
//			}
//			else
//			{
//				current = default;
//				return false;
//			}
//		}
//		public void Reset()
//		{
//			idx = 0;
//		}
//		public readonly void Dispose() { }
//	}
//#pragma warning restore CS8603 // Possible null reference return.
//#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
//#pragma warning restore CS8601 // Possible null reference assignment.
//}
