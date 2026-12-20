using System.Buffers.Binary;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using SakaiKasahara.Algorithm.Interfaces;
using SakaiKasahara.Mathematics;
using SakaiKasahara.Models;

namespace SakaiKasahara.Algorithm;

// Full Sakai–Kasahara encryption: ETSI TR 103 719, D.3.2.2–D.3.2.5.
// This teaching implementation uses a fixed 64-byte message block.
public sealed class SakaiKasaharaAlgorithm : ISakaiKasaharaAlgorithm
{
    public const int BlockSize = 64;
    public const int MaxMessageBytes = BlockSize - 1;

    private static readonly UTF8Encoding Utf8 = new(false, true);

    // STEP 1: Setup. Pick s in [1, Q-1] and calculate MPK = sG.
    public MasterKeyPair Setup()
    {
        BigInteger secret;
        do
        {
            secret = new BigInteger(RandomNumberGenerator.GetBytes(EllipticCurve.FieldBytes),
                isUnsigned: true, isBigEndian: true);
        }
        while (secret <= 0 || secret >= EllipticCurve.Q);

        return new MasterKeyPair(secret,
            new PublicParameters(EllipticCurve.Multiply(secret, EllipticCurve.Generator)));
    }

    // STEP 2: Extract. z = H1(ID); SK = (s + z)^(-1) G.
    public PrivateKey Extract(string identity, MasterKeyPair masterKeys)
    {
        BigInteger z = HashIdentity(identity);
        BigInteger denominator = ModularArithmetic.Mod(masterKeys.Secret + z, EllipticCurve.Q);
        if (denominator == 0)
            throw new CryptographicException("Degenerate identity; regenerate system keys.");

        BigInteger inverse = ModularArithmetic.Inverse(denominator, EllipticCurve.Q);
        return new PrivateKey(identity, EllipticCurve.Multiply(inverse, EllipticCurve.Generator));
    }

    // Verify that e(MPK + zG, SK) = e(G, G).
    public bool VerifyKey(PrivateKey key, PublicParameters parameters)
    {
        if (!EllipticCurve.InSubgroup(key.SecretPoint) || !EllipticCurve.InSubgroup(parameters.MasterPublicKey))
            return false;

        CurvePoint identityPoint = IdentityPoint(key.Identity, parameters);
        return !identityPoint.Infinity && BilinearPairing.Evaluate(identityPoint, key.SecretPoint) == EllipticCurve.G;
    }

    // STEP 3: Encrypt. Only the identity and public parameters are needed.
    public Ciphertext Encrypt(string message, string identity, PublicParameters parameters)
    {
        byte[] block = EncodeMessage(message);
        if (!EllipticCurve.InSubgroup(parameters.MasterPublicKey))
            throw new CryptographicException("Invalid master public key.");

        CurvePoint identityPoint = IdentityPoint(identity, parameters);
        if (identityPoint.Infinity)
            throw new CryptographicException("Degenerate recipient identity.");

        byte[] random;
        do
        {
            random = RandomNumberGenerator.GetBytes(BlockSize);
        }
        while (HashScalar(2, [.. random, .. block]) == 0);

        return EncryptBlock(block, random, identityPoint);
    }

    private static Ciphertext EncryptBlock(byte[] message, byte[] random, CurvePoint identityPoint)
    {
        if (random.Length != BlockSize)
            throw new ArgumentException("Incorrect random block size.", nameof(random));

        // b = H2(a, M); P = b(MPK + H1(ID)G).
        BigInteger b = HashScalar(2, [.. random, .. message]);
        if (b == 0 || identityPoint.Infinity)
            throw new CryptographicException("Degenerate encryption parameters.");

        CurvePoint point = EllipticCurve.Multiply(b, identityPoint);

        // R = e(G, G) is a public precomputed constant. Compute R^b.
        BigInteger pairingPower = BilinearPairing.GeneratorPower(b);

        // v = M XOR H3(a); w = a XOR H4(R^b).
        byte[] v = Xor(message, ExpandHash(3, random, BlockSize));
        byte[] w = Xor(random, ExpandHash(4, EllipticCurve.Bytes(pairingPower), BlockSize));
        return new Ciphertext(point, v, w);
    }

    // STEP 4: Decrypt. Recover a, recover M, then verify the ciphertext point.
    public string Decrypt(Ciphertext ciphertext, PrivateKey key, PublicParameters parameters)
    {
        if (ciphertext.V.Length != BlockSize || ciphertext.W.Length != BlockSize ||
            !EllipticCurve.InSubgroup(ciphertext.Point) || !EllipticCurve.InSubgroup(key.SecretPoint) ||
            !EllipticCurve.InSubgroup(parameters.MasterPublicKey))
            throw new CryptographicException("Invalid ciphertext or key.");

        // e(P, SK) = e(G,G)^b by bilinearity.
        BigInteger pairing = BilinearPairing.Evaluate(ciphertext.Point, key.SecretPoint);
        byte[] random = Xor(ciphertext.W, ExpandHash(4, EllipticCurve.Bytes(pairing), BlockSize));
        byte[] message = Xor(ciphertext.V, ExpandHash(3, random, BlockSize));

        try
        {
            // Recompute b and P. Never return plaintext before this check succeeds.
            BigInteger b = HashScalar(2, [.. random, .. message]);
            CurvePoint expected = EllipticCurve.Multiply(b, IdentityPoint(key.Identity, parameters));
            if (b == 0 || expected != ciphertext.Point)
                throw new CryptographicException("Decryption failed: wrong key or modified ciphertext.");

            return DecodeMessage(message);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(random);
            CryptographicOperations.ZeroMemory(message);
        }
    }

    private static CurvePoint IdentityPoint(string identity, PublicParameters parameters) =>
        EllipticCurve.Add(parameters.MasterPublicKey,
            EllipticCurve.Multiply(HashIdentity(identity), EllipticCurve.Generator));

    private static BigInteger HashIdentity(string identity)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(identity);
        return HashScalar(1, Utf8.GetBytes(identity));
    }

    // H1 and H2 map into Z_Q. 256 expanded bytes before reduction keep bias negligible.
    private static BigInteger HashScalar(byte domain, byte[] input) =>
        new BigInteger(ExpandHash(domain, input, 256), isUnsigned: true, isBigEndian: true) % EllipticCurve.Q;

    // Independent SHA-256 domains H1, H2, H3, H4 using a domain byte and BE counter.
    private static byte[] ExpandHash(byte domain, byte[] input, int length)
    {
        byte[] result = new byte[length];
        byte[] buffer = new byte[5 + input.Length];
        buffer[0] = domain;
        input.CopyTo(buffer, 5);
        for (int offset = 0; offset < length; offset += 32)
        {
            BinaryPrimitives.WriteInt32BigEndian(buffer.AsSpan(1, 4), offset / 32);
            byte[] hash = SHA256.HashData(buffer);
            hash.AsSpan(0, Math.Min(32, length - offset)).CopyTo(result.AsSpan(offset));
        }
        return result;
    }

    private static byte[] Xor(byte[] left, byte[] right) =>
        left.Zip(right, (a, b) => (byte)(a ^ b)).ToArray();

    // A one-byte UTF-8 length followed by the message and zero padding.
    private static byte[] EncodeMessage(string message)
    {
        byte[] text = Utf8.GetBytes(message);
        if (text.Length > MaxMessageBytes)
            throw new ArgumentException($"Maximum message length is {MaxMessageBytes} UTF-8 bytes.", nameof(message));

        byte[] block = new byte[BlockSize];
        block[0] = (byte)text.Length;
        text.CopyTo(block, 1);
        return block;
    }

    private static string DecodeMessage(byte[] block)
    {
        int length = block[0];
        if (length > MaxMessageBytes || block.Skip(length + 1).Any(value => value != 0))
            throw new CryptographicException("Invalid plaintext encoding.");

        return Utf8.GetString(block, 1, length);
    }
}
