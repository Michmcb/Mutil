namespace MUtil;

using System;

/// <summary>
/// Can be used instead of void to represent no return type.
/// </summary>
public readonly struct Nil : IComparable<Nil>, IEquatable<Nil>
{
	/// <summary>
	/// An instance.
	/// It's the same as new Nil();
	/// </summary>
	public static readonly Nil Inst = new();
	/// <summary>
	/// Always returns 0
	/// </summary>
	/// <returns>0</returns>
	public int CompareTo(Nil other)
	{
		return 0;
	}
	/// <summary>
	/// Returns true if <paramref name="obj"/> is <see cref="Nil"/>.
	/// </summary>
	public override bool Equals(object? obj)
	{
		return obj is Nil;
	}
	/// <summary>
	/// Always returns true.
	/// </summary>
	/// <returns>true</returns>
	public bool Equals(Nil other)
	{
		return true;
	}
	/// <summary>
	/// Always returns 0
	/// </summary>
	/// <returns>0</returns>
	public override int GetHashCode()
	{
		return 0;
	}
	/// <summary>
	/// Always returns <see langword="null"/>
	/// </summary>
	/// <returns><see langword="null"/></returns>
	public override string? ToString()
	{
		return null;
	}
#pragma warning disable IDE0060 // Remove unused parameter
	/// <summary>
	/// Always returns <see langword="true"/>.
	/// </summary>
	/// <returns><see langword="true"/></returns>
	public static bool operator ==(Nil left, Nil right) => true;
	/// <summary>
	/// Always returns <see langword="false"/>.
	/// </summary>
	/// <returns><see langword="false"/></returns>
	public static bool operator !=(Nil left, Nil right) => false;
	/// <summary>
	/// Always returns <see langword="false"/>.
	/// </summary>
	/// <returns><see langword="false"/></returns>
	public static bool operator >(Nil left, Nil right) => false;
	/// <summary>
	/// Always returns <see langword="true"/>.
	/// </summary>
	/// <returns><see langword="true"/></returns>
	public static bool operator >=(Nil left, Nil right) => true;
	/// <summary>
	/// Always returns <see langword="false"/>.
	/// </summary>
	/// <returns><see langword="false"/></returns>
	public static bool operator <(Nil left, Nil right) => false;
	/// <summary>
	/// Always returns <see langword="true"/>.
	/// </summary>
	/// <returns><see langword="true"/></returns>
	public static bool operator <=(Nil left, Nil right) => true;
#pragma warning restore IDE0060 // Remove unused parameter
}
