using SakaiKasahara.Models;

namespace SakaiKasahara.Algorithm.Interfaces;

/// <summary>
/// Defines the four Sakai-Kasahara operations and a check that a private key matches its identity.
/// </summary>
public interface ISakaiKasaharaAlgorithm
{
    MasterKeyPair Setup();
    PrivateKey Extract(string identity, MasterKeyPair masterKeys);
    bool VerifyKey(PrivateKey key, PublicParameters parameters);
    Ciphertext Encrypt(string message, string identity, PublicParameters parameters);
    string Decrypt(Ciphertext ciphertext, PrivateKey key, PublicParameters parameters);
}
