using System.Security.Cryptography;
using System.Text;
using SakaiKasahara.Algorithm;
using SakaiKasahara.Mathematics;

Console.OutputEncoding = Encoding.UTF8;

const string identity = "bob@example.com";
const string message = "Здравей, Боб!";

Console.WriteLine("Sakai-Kasahara IBE");
Console.WriteLine("Христо Росенов Николов | Киберсигурност | 22.12.2026");

// 1. Довереният център (PKG) създава главен таен и публичен ключ.
Console.WriteLine("\n1. Setup – генериране на главните ключове");
var masterKeys = SakaiKasaharaAlgorithm.Setup();
var parameters = masterKeys.PublicParameters;
Console.WriteLine("Главните ключове са генерирани: MPK = sG.");

// 2. Центърът издава частен ключ на Боб според неговата идентичност.
Console.WriteLine("\n2. Extract – извличане на частен ключ");
Console.WriteLine($"Идентичност: {identity}");
var privateKey = SakaiKasaharaAlgorithm.Extract(identity, masterKeys);
Console.WriteLine("Частният ключ е генериран: SK = (s + H1(ID))^(-1) G.");

// 3. Изпращачът знае само идентичността и публичните параметри.
Console.WriteLine("\n3. Encrypt – криптиране");
Console.WriteLine($"Оригинално съобщение: {message}");
var ciphertext = SakaiKasaharaAlgorithm.Encrypt(message, identity, parameters);
Console.WriteLine($"P = {Convert.ToHexString(EllipticCurve.Encode(ciphertext.Point))}");
Console.WriteLine($"v = {Convert.ToHexString(ciphertext.V)}");
Console.WriteLine($"w = {Convert.ToHexString(ciphertext.W)}");

// 4. Получателят използва частния си ключ и билинейно сдвояване.
Console.WriteLine("\n4. Decrypt – декриптиране");
var decrypted = SakaiKasaharaAlgorithm.Decrypt(ciphertext, privateKey, parameters);
Console.WriteLine($"Декриптирано съобщение: {decrypted}");
bool success = message == decrypted;
Console.WriteLine($"Съобщенията съвпадат: {(success ? "ДА" : "НЕ")}");

// Допълнителна проверка: ключ за друга идентичност не може да декриптира.
var wrongKey = SakaiKasaharaAlgorithm.Extract("alice@example.com", masterKeys);
bool wrongKeyRejected = false;
try
{
    SakaiKasaharaAlgorithm.Decrypt(ciphertext, wrongKey, parameters);
}
catch (CryptographicException)
{
    wrongKeyRejected = true;
}
Console.WriteLine($"Грешен частен ключ е отхвърлен: {(wrongKeyRejected ? "ДА" : "НЕ")}");

return success && wrongKeyRejected ? 0 : 1;
