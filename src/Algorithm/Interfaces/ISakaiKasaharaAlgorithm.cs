using SakaiKasahara.Models;

namespace SakaiKasahara.Algorithm.Interfaces;

public interface ISakaiKasaharaAlgorithm
{
    MasterKeyPair Setup();
    PrivateKey Extract(string identity, MasterKeyPair masterKeys);
    bool VerifyKey(PrivateKey key, PublicParameters parameters);
    Ciphertext Encrypt(string message, string identity, PublicParameters parameters);
    string Decrypt(Ciphertext ciphertext, PrivateKey key, PublicParameters parameters);
}
