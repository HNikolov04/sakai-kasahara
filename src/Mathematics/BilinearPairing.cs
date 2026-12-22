using System.Numerics;

using SakaiKasahara.Models;

namespace SakaiKasahara.Mathematics;

/// <summary>
/// Represents a value as a real and an imaginary component modulo P.
/// The pairing uses these values to multiply and raise intermediate results to powers.
/// </summary>
public readonly record struct Fp2(BigInteger Real, BigInteger Imaginary)
{
    // Неутрален елемент при умножение.
    // Pow и Evaluate започват произведението от единица.
    public static Fp2 One => new(1, 0);
    // Умножава два елемента на Fp2.
    // Evaluate натрупва така стойностите на правите.
    public static Fp2 operator *(Fp2 a, Fp2 b) => new(
        EllipticCurve.F(a.Real * b.Real - a.Imaginary * b.Imaginary),
        EllipticCurve.F(a.Real * b.Imaginary + a.Imaginary * b.Real));
    // Повдига на степен чрез последователно квадратиране.
    // Използва се в GeneratorPower и в края на Evaluate.
    public Fp2 Pow(BigInteger exponent)
    {
        Fp2 result = One, factor = this;
        while (exponent > 0)
        {
            if (!exponent.IsEven) result *= factor;
            factor *= factor;
            exponent >>= 1;
        }
        return result;
    }
    // Връща отношението на имагинерната към реалната част по модул P.
    // Позволява на двете страни да получат еднакъв вход за RandomMask.
    public BigInteger Representative() => EllipticCurve.F(Imaginary * ModularArithmetic.Inverse(Real, EllipticCurve.P));
}

/// <summary>
/// Combines two curve points into a value.
/// Pairing the ciphertext point with the recipient's private key reproduces the value used by the sender.
/// </summary>
public static class BilinearPairing
{
    // Оценява правата и обновява текущата точка.
    // Evaluate го извиква при удвояване и събиране на точки.
    private static Fp2 LineAndAdd(ref CurvePoint a, CurvePoint b, CurvePoint target)
    {
        if (a.Infinity) { a = b; return Fp2.One; }
        if (b.Infinity) return Fp2.One;
        if (a.X == b.X && EllipticCurve.F(a.Y + b.Y) == 0)
        {
            a = CurvePoint.Zero;
            return Fp2.One;
        }
        BigInteger slope = EllipticCurve.Slope(a, b);
        Fp2 line = new(EllipticCurve.F(slope * (target.X + a.X) - a.Y), target.Y);
        a = EllipticCurve.AddWithSlope(a, b, slope);
        return line;
    }
    // Изчислява сдвояването на две точки.
    // Decrypt получава така стойността за маската на W.
    public static BigInteger Evaluate(CurvePoint r, CurvePoint target)
    {
        if (r.Infinity || target.Infinity) throw new ArgumentException("Nonzero points required.");
        Fp2 f = Fp2.One;
        CurvePoint running = r;
        BigInteger order = EllipticCurve.Q - 1;
        for (int bit = (int)order.GetBitLength() - 2; bit >= 0; bit--)
        {
            CurvePoint previous = running;
            f = f * f * LineAndAdd(ref running, previous, target);
            if (((order >> bit) & 1) == 1)
                f *= LineAndAdd(ref running, r, target);
        }
        return f.Pow((EllipticCurve.P + 1) / EllipticCurve.Q).Representative();
    }
    // Връща числовия представител на Gʳ.
    // Encrypt го използва за маската на W.
    public static BigInteger GeneratorPower(BigInteger r) => new Fp2(1, EllipticCurve.G).Pow(r).Representative();
}
