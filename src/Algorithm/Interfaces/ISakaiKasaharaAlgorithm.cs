using SakaiKasahara.Models;

namespace SakaiKasahara.Algorithm.Interfaces;

/// <summary>
/// Defines the four Sakai-Kasahara operations and a check that a private key matches its identity.
/// </summary>
public interface ISakaiKasaharaAlgorithm
{
    // Създава главните ключове на PKG.
    // Extract използва тайната, а Encrypt получава публичните параметри.
    MasterKeyPair Setup();
    // Издава частен ключ за идентичността.
    // В демото издава отделни ключове за Боб и Алис.
    PrivateKey Extract(string identity, MasterKeyPair masterKeys);
    // Проверява дали ключът съответства на идентичността.
    // Позволява проверка без криптограма, но демото я пропуска.
    bool VerifyKey(PrivateKey key, PublicParameters parameters);
    // Криптира за посочения получател.
    // В демото създава криптограмата за Боб.
    Ciphertext Encrypt(string message, string identity, PublicParameters parameters);
    // Възстановява и проверява съобщението.
    // Validate го извиква повторно с ключа на Алис.
    string Decrypt(Ciphertext ciphertext, PrivateKey key, PublicParameters parameters);
}
