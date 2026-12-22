using SakaiKasahara.Models;

namespace SakaiKasahara.Startup.Steps.Interfaces;

/// <summary>
/// Defines the inputs and outputs of each demonstration step and the final validation.
/// </summary>
public interface IExecutionSteps
{
    MasterKeyPair Setup();
    PrivateKey Extract(MasterKeyPair masterKeys);
    (string Message, Ciphertext Ciphertext) Encrypt(PublicParameters parameters);
    string Decrypt(Ciphertext ciphertext, PrivateKey privateKey, PublicParameters parameters);
    void Validate(MasterKeyPair masterKeys, Ciphertext ciphertext, string message, string decrypted);
}
