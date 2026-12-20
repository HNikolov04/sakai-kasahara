namespace SakaiKasahara.Constants;

/// <summary>
/// Stores the sample identities, plaintext, and Bulgarian console messages used in the demo.
/// </summary>
public static class Messages
{
    public const string Identity = "bob@example.com";
    public const string OtherIdentity = "alice@example.com";
    public const string Message = "Здравей, Боб!";
    public const string Yes = "ДА";
    public const string No = "НЕ";
    public const string Title = "Sakai-Kasahara IBE";
    public const string Author = "Христо Росенов Николов | Киберсигурност | 22.12.2026";
    public const string SetupHeading = "\n1. Setup – генериране на главните ключове";
    public const string MasterKeysGenerated = "Главните ключове са генерирани: MPK = sG.";
    public const string ExtractHeading = "\n2. Extract – извличане на частен ключ";
    public const string IdentityFormat = "Идентичност: {0}";
    public const string PrivateKeyGenerated = "Частният ключ е генериран: SK = (s + H1(ID))^(-1) G.";
    public const string EncryptHeading = "\n3. Encrypt – криптиране";
    public const string OriginalMessageFormat = "Оригинално съобщение: {0}";
    public const string PointFormat = "P = {0}";
    public const string VFormat = "v = {0}";
    public const string WFormat = "w = {0}";
    public const string DecryptHeading = "\n4. Decrypt – декриптиране";
    public const string DecryptedMessageFormat = "Декриптирано съобщение: {0}";
    public const string MatchFormat = "Съобщенията съвпадат: {0}";
    public const string WrongKeyFormat = "Грешен частен ключ е отхвърлен: {0}";
}
