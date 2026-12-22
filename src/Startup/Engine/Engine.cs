using System.Text;
using SakaiKasahara.Constants;
using SakaiKasahara.Startup.Engine.Interfaces;
using SakaiKasahara.Startup.Steps.Interfaces;

namespace SakaiKasahara.Startup.Engine;

/// <summary>
/// Runs setup, key extraction, encryption, and decryption in order, then asks the demo to validate the results.
/// </summary>
public class Engine : IEngine
{
    private readonly IExecutionSteps _steps;

    public Engine(IExecutionSteps steps)
    {
        _steps = steps;
    }

    public void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Console.WriteLine(Messages.Title);
        Console.WriteLine(Messages.Author);

        var masterKeys = _steps.Setup();
        var privateKey = _steps.Extract(masterKeys);
        var (message, ciphertext) = _steps.Encrypt(masterKeys.PublicParameters);
        var decrypted = _steps.Decrypt(ciphertext, privateKey, masterKeys.PublicParameters);

        _steps.Validate(masterKeys, ciphertext, message, decrypted);
    }
}
