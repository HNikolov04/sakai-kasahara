using System.Security.Cryptography;
using System.Text;
using SakaiKasahara.Algorithm.Interfaces;
using SakaiKasahara.Constants;
using SakaiKasahara.Engine.Interfaces;
using SakaiKasahara.Mathematics;

namespace SakaiKasahara.Engine;

internal sealed class Engine(ISakaiKasaharaAlgorithm algorithm) : IEngine
{
    public void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine(Messages.Title);
        Console.WriteLine(Messages.Author);

        // 1. Довереният център (PKG) създава главен таен и публичен ключ.
        Console.WriteLine(Messages.SetupHeading);
        var masterKeys = algorithm.Setup();
        var parameters = masterKeys.PublicParameters;
        Console.WriteLine(Messages.MasterKeysGenerated);

        // 2. Центърът издава частен ключ на Боб според неговата идентичност.
        Console.WriteLine(Messages.ExtractHeading);
        Console.WriteLine(Messages.IdentityFormat, Messages.Identity);
        var privateKey = algorithm.Extract(Messages.Identity, masterKeys);
        Console.WriteLine(Messages.PrivateKeyGenerated);

        // 3. Изпращачът знае само идентичността и публичните параметри.
        Console.WriteLine(Messages.EncryptHeading);
        Console.WriteLine(Messages.OriginalMessageFormat, Messages.Message);
        var ciphertext = algorithm.Encrypt(Messages.Message, Messages.Identity, parameters);
        Console.WriteLine(Messages.PointFormat, Convert.ToHexString(EllipticCurve.Encode(ciphertext.Point)));
        Console.WriteLine(Messages.VFormat, Convert.ToHexString(ciphertext.V));
        Console.WriteLine(Messages.WFormat, Convert.ToHexString(ciphertext.W));

        // 4. Получателят използва частния си ключ и билинейно сдвояване.
        Console.WriteLine(Messages.DecryptHeading);
        var decrypted = algorithm.Decrypt(ciphertext, privateKey, parameters);
        Console.WriteLine(Messages.DecryptedMessageFormat, decrypted);
        bool success = Messages.Message == decrypted;
        Console.WriteLine(Messages.MatchFormat, (success ? Messages.Yes : Messages.No));

        // Допълнителна проверка: ключ за друга идентичност не може да декриптира.
        var wrongKey = algorithm.Extract(Messages.OtherIdentity, masterKeys);
        bool wrongKeyRejected = false;
        try
        {
            algorithm.Decrypt(ciphertext, wrongKey, parameters);
        }
        catch (CryptographicException)
        {
            wrongKeyRejected = true;
        }
        Console.WriteLine(Messages.WrongKeyFormat, (wrongKeyRejected ? Messages.Yes : Messages.No));

        Environment.ExitCode = success && wrongKeyRejected ? 0 : 1;
    }
}
