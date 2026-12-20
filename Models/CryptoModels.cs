using System.Numerics;

namespace SakaiKasahara.Models;

// An affine curve point, or the neutral element O (point at infinity).
public readonly record struct CurvePoint(BigInteger X, BigInteger Y, bool Infinity = false)
{
    public static CurvePoint Zero => new(0, 0, true);
}

// The master public key is safe to share with senders.
// The fixed curve parameters are defined in EllipticCurve.
public sealed record PublicParameters(CurvePoint MasterPublicKey);

// Only the trusted Private Key Generator may hold this master secret.
public sealed class MasterKeyPair
{
    internal MasterKeyPair(BigInteger secret, PublicParameters publicParameters)
    {
        Secret = secret;
        PublicParameters = publicParameters;
    }

    internal BigInteger Secret { get; }

    public PublicParameters PublicParameters { get; }
}

// A private curve point derived for a particular recipient identity.
public sealed record PrivateKey(string Identity, CurvePoint SecretPoint);

// ETSI D.3.2 ciphertext C = (P, v, w).
public sealed record Ciphertext(CurvePoint Point, byte[] V, byte[] W);
