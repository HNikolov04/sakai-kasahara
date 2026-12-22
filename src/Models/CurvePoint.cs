using System.Numerics;

namespace SakaiKasahara.Models;

/// <summary>
/// Represents a point by its coordinates or marks it as the point at infinity, which acts as zero in point addition.
/// </summary>
public readonly record struct CurvePoint(BigInteger X, BigInteger Y, bool Infinity = false)
{
    // Неутрален елемент при събиране на точки.
    // Multiply започва да натрупва сумата от тази точка.
    public static CurvePoint Zero => new(0, 0, true);
}
