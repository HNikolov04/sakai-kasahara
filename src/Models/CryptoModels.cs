using System.Security.Cryptography;
using SakaiKasahara.Mathematics;
using System.Numerics;

namespace SakaiKasahara.Models;

/// <summary>
/// Represents a point by its coordinates or marks it as the point at infinity, which acts as zero in point addition.
/// </summary>
public readonly record struct CurvePoint(BigInteger X, BigInteger Y, bool Infinity = false)
{
    public static CurvePoint Zero => new(0, 0, true);
}

/// <summary>
/// Holds the master public key that senders use together with the recipient's identity.
/// </summary>
public record PublicParameters(CurvePoint MasterPublicKey);

/// <summary>
/// Keeps the master secret private and uses it with an identity hash to derive the recipient's private key point.
/// </summary>
public class MasterKeyPair
{
    public MasterKeyPair(BigInteger secret, PublicParameters publicParameters)
    {
        Secret = secret;
        PublicParameters = publicParameters;
    }

    private BigInteger Secret { get; }

    public PublicParameters PublicParameters { get; }

    public CurvePoint DerivePrivateKeyPoint(BigInteger identityHash)
    {
        BigInteger denominator = ModularArithmetic.Mod(Secret + identityHash, EllipticCurve.Q);
        if (denominator == 0)
            throw new CryptographicException("Degenerate identity; regenerate system keys.");

        BigInteger inverse = ModularArithmetic.Inverse(denominator, EllipticCurve.Q);
        return EllipticCurve.Multiply(inverse, EllipticCurve.Generator);
    }
}

/// <summary>
/// Pairs a recipient's identity with the secret curve point used to decrypt messages.
/// </summary>
public record PrivateKey(string Identity, CurvePoint SecretPoint);

/// <summary>
/// Carries the curve point and two masked values.
/// V hides the message and W hides the random value needed to recover it.
/// </summary>
public record Ciphertext(CurvePoint Point, byte[] V, byte[] W);
