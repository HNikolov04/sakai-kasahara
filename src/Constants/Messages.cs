namespace SakaiKasahara.Constants;

/// <summary>
/// Stores the sample identities and Bulgarian console messages used in the demo.
/// </summary>
public static class Messages
{
    public const string Identity = "bob@example.com";
    public const string OtherIdentity = "alice@example.com";
    public const string DefaultMessage = "Здравей, Боб!";
    public const string Prompt = "Въведете съобщение (до {0} байта в UTF-8, Enter за „{1}“): ";
    public const string TooLong = "Въведеният текст е {0} байта. Опитайте с по-кратко съобщение.";
    public const string Yes = "ДА";
    public const string No = "НЕ";
    public const string Title = "Sakai-Kasahara IBE";
    public const string Author = "Христо Росенов Николов | Киберсигурност | 22.12.2026";
    public const string SetupHeading = "\n1. Setup – генериране на главните ключове";
    public const string ExtractHeading = "\n2. Extract – извличане на частен ключ";
    public const string IdentityFormat = "Идентичност: {0}";
    public const string EncryptHeading = "\n3. Encrypt – криптиране";
    public const string OriginalMessageFormat = "Оригинално съобщение: {0}";
    public const string CiphertextPreviewFormat = "Криптограма (начало на V): {0}…";
    public const string DecryptHeading = "\n4. Decrypt – декриптиране";
    public const string DecryptedMessageFormat = "Декриптирано съобщение: {0}";
    public const string MatchFormat = "Съобщенията съвпадат: {0}";
    public const string WrongKeyFormat = "Ключът на {0} е отхвърлен: {1}";
}
