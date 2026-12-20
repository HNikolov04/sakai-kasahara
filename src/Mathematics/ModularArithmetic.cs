using System.Numerics;

namespace SakaiKasahara.Mathematics;

public static class ModularArithmetic
{
    // Return the canonical non-negative residue.
    public static BigInteger Mod(BigInteger value, BigInteger modulus)
    {
        if (modulus <= 0)
            throw new ArgumentOutOfRangeException(nameof(modulus));
        return (value % modulus + modulus) % modulus;
    }

    // Extended Euclidean algorithm: find x such that value * x = 1 (mod modulus).
    public static BigInteger Inverse(BigInteger value, BigInteger modulus)
    {
        if (modulus <= 1)
            throw new ArgumentOutOfRangeException(nameof(modulus));

        BigInteger r = modulus, nextR = Mod(value, modulus), t = 0, nextT = 1;
        while (nextR != 0)
        {
            BigInteger k = r / nextR;
            (r, nextR) = (nextR, r - k * nextR);
            (t, nextT) = (nextT, t - k * nextT);
        }

        if (r != 1)
            throw new ArithmeticException("No modular inverse exists.");

        return Mod(t, modulus);
    }

    public static byte[] ToFixedBytes(BigInteger value, int size)
    {
        byte[] raw = value.ToByteArray(isUnsigned: true, isBigEndian: true);
        if (raw.Length > size)
            throw new ArgumentOutOfRangeException(nameof(value));

        byte[] result = new byte[size];
        raw.CopyTo(result, size - raw.Length);
        return result;
    }
}
