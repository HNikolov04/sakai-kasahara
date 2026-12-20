# Sakai-Kasahara IBE

Cybersecurity course project · Hristo Rosenov Nikolov · 22 December 2026

This .NET 10 console app demonstrates identity-based encryption (IBE). The sender encrypts “Hello, Bob!” in Bulgarian using Bob’s email address (`bob@example.com`) and the system’s public parameters. The demo checks that Bob can recover the original message and that decryption fails with Alice’s private key.

> **For educational use only.** This implementation has not been audited. Use sample data and keep sensitive information out of the demo.

## Getting started

Install the .NET 10 SDK or a compatible newer SDK with the .NET 10 runtime. The project has no external NuGet dependencies.

Run these commands from the repository root.

```bash
dotnet build src/SakaiKasahara.slnx
dotnet run --project src/SakaiKasahara.csproj
```

In Visual Studio, open [SakaiKasahara.slnx](src/SakaiKasahara.slnx) and press **Ctrl+F5**.

## Expected output

The demo runs automatically. Each run generates fresh keys, so the ciphertext changes. The console displays messages in Bulgarian. A successful run ends with these three lines.

```text
Декриптирано съобщение: Здравей, Боб!
Съобщенията съвпадат: ДА
Грешен частен ключ е отхвърлен: ДА
```

Both checks should print `ДА` (yes). The app exits with code `0` if both checks pass and `1` if either fails.

To try a different message, edit `Message` in [Messages.cs](src/Constants/Messages.cs) and run the app again. The limit is **63 UTF-8 bytes**. Each Bulgarian letter takes two bytes.

## Project structure

The solution contains one console project targeting `net10.0`.

| File or directory | Purpose |
| --- | --- |
| [Program.cs](src/Program.cs) | Creates the algorithm, passes it to the `Engine` constructor, and calls `Run()`. |
| [Engine/](src/Engine/) | Contains `IEngine` and `Engine`, which runs the demo and prints the results. |
| [Algorithm/](src/Algorithm/) | Defines `ISakaiKasaharaAlgorithm` and implements the cryptographic operations. |
| [Constants/Messages.cs](src/Constants/Messages.cs) | Stores the sample identities, plaintext, and console messages. |
| [Mathematics/](src/Mathematics/) | Implements modular arithmetic, elliptic curve operations, and bilinear pairing. |
| [Models/CryptoModels.cs](src/Models/CryptoModels.cs) | Defines the types for curve points, public parameters, keys, and ciphertext. |

## How it works

A trusted private key generator (PKG) issues a private key for each identity. Senders can address recipients without looking up individual public key certificates. Everyone must trust the PKG because it can generate any recipient’s private key.

1. **Setup** — The PKG chooses a random master secret `s` and computes the master public key `MPK = sG`.
2. **Extract** — The PKG hashes the recipient’s identity to obtain `z = H1(ID)` and computes the private key `SK = (s + z)^(-1)G`. It calculates the inverse modulo `q`.
3. **Encrypt** — The sender chooses a random value `a` and computes `b = H2(a, M)` and `P = b(MPK + zG)`. The ciphertext consists of `P`, `v = M XOR H3(a)`, and `w = a XOR H4(e(G,G)^b)`.
4. **Decrypt** — The recipient uses the bilinear pairing `e(P, SK) = e(G,G)^b` to recover `a` and then the message `M`. The recipient recomputes `P` to check integrity.

## Limitations

This implementation follows the ETSI encryption scheme with project-specific SHA-256 hash expansion and message encoding. Its format is incompatible with SAKKE as defined in RFC 6508. The mathematical operations do not run in constant time.

## References

- [ETSI TR 103 719, sections D.3.2.2–D.3.2.5](https://www.etsi.org/deliver/etsi_tr/103700_103799/103719/01.01.01_60/tr_103719v010101p.pdf) covers Sakai-Kasahara encryption.
- [RFC 6508, section 3.2](https://www.rfc-editor.org/rfc/rfc6508#section-3.2) describes mathematical operations for the related SAKKE scheme.
- [RFC 6509, Appendix A](https://www.rfc-editor.org/rfc/rfc6509#appendix-A) lists the elliptic curve parameters.

## License

This project is distributed under the [MIT License](LICENSE.md).
