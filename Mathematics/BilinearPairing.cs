using System.Numerics;

using SakaiKasahara.Models;

namespace SakaiKasahara.Mathematics;

// Fp² = Fp[i], where i² = -1.
internal readonly record struct Fp2(BigInteger Real, BigInteger Imaginary)
{
    public static Fp2 One => new(1, 0);
    public static Fp2 operator *(Fp2 a, Fp2 b) => new(
        EllipticCurve.F(a.Real * b.Real - a.Imaginary * b.Imaginary),
        EllipticCurve.F(a.Real * b.Imaginary + a.Imaginary * b.Real));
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
    public BigInteger Representative() => EllipticCurve.F(Imaginary * ModularArithmetic.Inverse(Real, EllipticCurve.P));
}

// Tate–Lichtenbaum pairing, RFC 6508 §3.2. The distortion map is
// (x,y) -> (-x,iy). Base-field vertical-line factors cancel in PFp.
public static class BilinearPairing
{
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
        // Evaluate the tangent/secant at the distorted target point.
        Fp2 line = new(EllipticCurve.F(slope * (target.X + a.X) - a.Y), target.Y);
        a = EllipticCurve.AddWithSlope(a, b, slope);
        return line;
    }
    public static BigInteger Evaluate(CurvePoint r, CurvePoint target)
    {
        if (r.Infinity || target.Infinity) throw new ArgumentException("Nonzero points required.");
        Fp2 f = Fp2.One;
        CurvePoint running = r;
        // Miller loop: accumulate tangent and secant line evaluations.
        BigInteger order = EllipticCurve.Q - 1;
        for (int bit = (int)order.GetBitLength() - 2; bit >= 0; bit--)
        {
            CurvePoint previous = running;
            f = f * f * LineAndAdd(ref running, previous, target);
            if (((order >> bit) & 1) == 1)
                f *= LineAndAdd(ref running, r, target);
        }
        // Final exponentiation and canonical projective representative.
        return f.Pow((EllipticCurve.P + 1) / EllipticCurve.Q).Representative();
    }
    public static BigInteger GeneratorPower(BigInteger r) => new Fp2(1, EllipticCurve.G).Pow(r).Representative();
}
