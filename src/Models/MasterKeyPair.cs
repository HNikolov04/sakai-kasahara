using System.Numerics;
using System.Security.Cryptography;
using SakaiKasahara.Mathematics;

namespace SakaiKasahara.Models;

/// <summary>
/// Keeps the master secret private and uses it with an identity hash to derive the recipient's private key point.
/// </summary>
public class MasterKeyPair
{
    // Съхранява главната тайна и публичните параметри.
    // Setup ги обединява в един обект за доверения център.
    public MasterKeyPair(BigInteger secret, PublicParameters publicParameters)
    {
        Secret = secret;
        PublicParameters = publicParameters;
    }

    private BigInteger Secret { get; }

    public PublicParameters PublicParameters { get; }

    // Изчислява тайната точка на получателя.
    // Extract я записва в PrivateKey.SecretPoint.
    public CurvePoint DerivePrivateKeyPoint(BigInteger identityHash)
    {
        BigInteger denominator = ModularArithmetic.Mod(Secret + identityHash, EllipticCurve.Q);
        if (denominator == 0)
            throw new CryptographicException("Degenerate identity; regenerate system keys.");

        BigInteger inverse = ModularArithmetic.Inverse(denominator, EllipticCurve.Q);
        return EllipticCurve.Multiply(inverse, EllipticCurve.Generator);
    }
}
