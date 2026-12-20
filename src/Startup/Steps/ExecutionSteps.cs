using System.Security.Cryptography;
using SakaiKasahara.Algorithm.Interfaces;
using SakaiKasahara.Constants;
using SakaiKasahara.Mathematics;
using SakaiKasahara.Models;
using SakaiKasahara.Startup.Steps.Interfaces;

namespace SakaiKasahara.Startup.Steps;

/// <summary>
/// Runs each cryptographic operation and prints the result.
/// It checks that Bob recovers the message and that Alice's key is rejected.
/// </summary>
public class ExecutionSteps : IExecutionSteps
{
    private readonly ISakaiKasaharaAlgorithm _algorithm;

    public ExecutionSteps(ISakaiKasaharaAlgorithm algorithm)
    {
        _algorithm = algorithm;
    }

    public MasterKeyPair Setup()
    {
        Console.WriteLine(Messages.SetupHeading);
        var masterKeys = _algorithm.Setup();
        Console.WriteLine(Messages.MasterKeysGenerated);

        return masterKeys;
    }

    public PrivateKey Extract(MasterKeyPair masterKeys)
    {
        Console.WriteLine(Messages.ExtractHeading);
        Console.WriteLine(Messages.IdentityFormat, Messages.Identity);
        var privateKey = _algorithm.Extract(Messages.Identity, masterKeys);
        Console.WriteLine(Messages.PrivateKeyGenerated);

        return privateKey;
    }

    public Ciphertext Encrypt(PublicParameters parameters)
    {
        Console.WriteLine(Messages.EncryptHeading);
        Console.WriteLine(Messages.OriginalMessageFormat, Messages.Message);
        var ciphertext = _algorithm.Encrypt(Messages.Message, Messages.Identity, parameters);
        Console.WriteLine(Messages.PointFormat, Convert.ToHexString(EllipticCurve.Encode(ciphertext.Point)));
        Console.WriteLine(Messages.VFormat, Convert.ToHexString(ciphertext.V));
        Console.WriteLine(Messages.WFormat, Convert.ToHexString(ciphertext.W));

        return ciphertext;
    }

    public string Decrypt(Ciphertext ciphertext, PrivateKey privateKey, PublicParameters parameters)
    {
        Console.WriteLine(Messages.DecryptHeading);
        var decrypted = _algorithm.Decrypt(ciphertext, privateKey, parameters);
        Console.WriteLine(Messages.DecryptedMessageFormat, decrypted);

        return decrypted;
    }

    public void Validate(MasterKeyPair masterKeys, Ciphertext ciphertext, string decrypted)
    {
        bool success = Messages.Message == decrypted;
        Console.WriteLine(Messages.MatchFormat, (success ? Messages.Yes : Messages.No));

        var wrongKey = _algorithm.Extract(Messages.OtherIdentity, masterKeys);
        bool wrongKeyRejected = false;
        try
        {
            _algorithm.Decrypt(ciphertext, wrongKey, masterKeys.PublicParameters);
        }
        catch (CryptographicException)
        {
            wrongKeyRejected = true;
        }
        Console.WriteLine(Messages.WrongKeyFormat, (wrongKeyRejected ? Messages.Yes : Messages.No));

        Environment.ExitCode = success && wrongKeyRejected ? 0 : 1;
    }
}
