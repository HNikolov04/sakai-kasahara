using System.Buffers.Binary;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using SakaiKasahara.Algorithm.Interfaces;
using SakaiKasahara.Mathematics;
using SakaiKasahara.Models;

namespace SakaiKasahara.Algorithm;

/// <summary>
/// Creates master keys and derives a private key for each identity.
/// Senders encrypt using the identity and public parameters.
/// Decryption checks the ciphertext before returning the message.
/// </summary>
public class SakaiKasaharaAlgorithm : ISakaiKasaharaAlgorithm
{
    public const int BlockSize = 64;
    public const int MaxMessageBytes = BlockSize - 1;

    private static readonly UTF8Encoding Utf8 = new(false, true);

    // Създава главните ключове на PKG.
    // Extract използва тайната, а Encrypt получава публичните параметри.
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

    // Издава частен ключ за идентичността.
    // В демото издава отделни ключове за Боб и Алис.
    public PrivateKey Extract(string identity, MasterKeyPair masterKeys)
    {
        BigInteger z = HashIdentity(identity);
        return new PrivateKey(identity, masterKeys.DerivePrivateKeyPoint(z));
    }

    // Проверява дали ключът съответства на идентичността.
    // Позволява проверка без криптограма, но демото я пропуска.
    public bool VerifyKey(PrivateKey key, PublicParameters parameters)
    {
        if (!EllipticCurve.InSubgroup(key.SecretPoint) || !EllipticCurve.InSubgroup(parameters.MasterPublicKey))
            return false;

        CurvePoint identityPoint = IdentityPoint(key.Identity, parameters);
        return !identityPoint.Infinity && BilinearPairing.Evaluate(identityPoint, key.SecretPoint) == EllipticCurve.G;
    }

    // Криптира за посочения получател.
    // В демото създава криптограмата за Боб.
    public Ciphertext Encrypt(string message, string identity, PublicParameters parameters)
    {
        byte[] block = EncodeMessage(message);
        if (!EllipticCurve.InSubgroup(parameters.MasterPublicKey))
            throw new CryptographicException("Invalid master public key.");

        CurvePoint identityPoint = IdentityPoint(identity, parameters);
        if (identityPoint.Infinity)
            throw new CryptographicException("Degenerate recipient identity.");

        byte[] random;
        BigInteger scalar;
        do
        {
            random = RandomNumberGenerator.GetBytes(BlockSize);
            scalar = EncryptionScalar(random, block);
        }
        while (scalar.IsZero);

        CurvePoint point = EllipticCurve.Multiply(scalar, identityPoint);
        BigInteger pairing = BilinearPairing.GeneratorPower(scalar);
        byte[] v = Xor(block, MessageMask(random));
        byte[] w = Xor(random, RandomMask(pairing));

        return new Ciphertext(point, v, w);
    }

    // Възстановява и проверява съобщението.
    // Validate го извиква повторно с ключа на Алис.
    public string Decrypt(Ciphertext ciphertext, PrivateKey key, PublicParameters parameters)
    {
        if (ciphertext.V.Length != BlockSize || ciphertext.W.Length != BlockSize ||
            !EllipticCurve.InSubgroup(ciphertext.Point) || !EllipticCurve.InSubgroup(key.SecretPoint) ||
            !EllipticCurve.InSubgroup(parameters.MasterPublicKey))
            throw new CryptographicException("Invalid ciphertext or key.");

        BigInteger pairing = BilinearPairing.Evaluate(ciphertext.Point, key.SecretPoint);
        byte[] random = Xor(ciphertext.W, RandomMask(pairing));
        byte[] message = Xor(ciphertext.V, MessageMask(random));

        try
        {
            BigInteger scalar = EncryptionScalar(random, message);
            CurvePoint expected = EllipticCurve.Multiply(scalar, IdentityPoint(key.Identity, parameters));
            if (scalar.IsZero || expected != ciphertext.Point)
                throw new CryptographicException("Decryption failed: wrong key or modified ciphertext.");

            return DecodeMessage(message);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(random);
            CryptographicOperations.ZeroMemory(message);
        }
    }

    // Изчислява публичната точка на получателя.
    // Encrypt я използва за Point, а Decrypt за проверката му.
    private static CurvePoint IdentityPoint(string identity, PublicParameters parameters) =>
        EllipticCurve.Add(parameters.MasterPublicKey,
            EllipticCurve.Multiply(HashIdentity(identity), EllipticCurve.Generator));

    // Преобразува идентичността в скалар.
    // Extract и IdentityPoint използват един и същ скалар за даден имейл.
    private static BigInteger HashIdentity(string identity)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(identity);
        return HashScalar(1, Utf8.GetBytes(identity));
    }

    // Извежда скалара от случайните байтове и блока.
    // Decrypt го пресмята отново, за да провери Point.
    private static BigInteger EncryptionScalar(byte[] random, byte[] block) =>
        HashScalar(2, [.. random, .. block]);

    // Създава маската за съобщението.
    // Encrypt скрива блока във V, а Decrypt го възстановява.
    private static byte[] MessageMask(byte[] random) =>
        ExpandHash(3, random, BlockSize);

    // Създава маската за случайните байтове.
    // Encrypt скрива тези байтове в W, а Decrypt ги възстановява.
    private static byte[] RandomMask(BigInteger pairing) =>
        ExpandHash(4, EllipticCurve.Bytes(pairing), BlockSize);

    // Свежда хеша по модул Q.
    // Използва се за скаларите на идентичността и криптирането.
    private static BigInteger HashScalar(byte domain, byte[] input) =>
        new BigInteger(ExpandHash(domain, input, 256), isUnsigned: true, isBigEndian: true) % EllipticCurve.Q;

    // Генерира нужните байтове със SHA-256 и брояч.
    // Осигурява нужната дължина за маските и входа на HashScalar.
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

    // Прилага XOR по двойки байтове.
    // Служи за поставяне и премахване на маските на V и W.
    private static byte[] Xor(byte[] left, byte[] right) =>
        left.Zip(right, (a, b) => (byte)(a ^ b)).ToArray();

    // Записва дължината и UTF-8 текста в блок.
    // Подготвя 64 байта за хеширане и маскиране.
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

    // Проверява блока и извлича текста.
    // Decrypt го извиква след проверката на Point.
    private static string DecodeMessage(byte[] block)
    {
        int length = block[0];
        if (length > MaxMessageBytes || block.Skip(length + 1).Any(value => value != 0))
            throw new CryptographicException("Invalid plaintext encoding.");

        return Utf8.GetString(block, 1, length);
    }
}
