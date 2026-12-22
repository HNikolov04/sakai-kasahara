# Sakai-Kasahara IBE

Technical University of Sofia · Cybersecurity course project · Hristo Rosenov Nikolov

The sender encrypts a message for Bob using his email address and public system parameters. A trusted private key generator (PKG) can issue a key for any identity, so every recipient must trust it.

## Run

From the repository root with the .NET 10 SDK installed, run

```bash
dotnet run --project src/SakaiKasahara.csproj
```

## Follow the demo

[English guide](docs/DOCUMENTATION_EN.md) · [Ръководство на български](docs/DOCUMENTATION_BG.md)

[Engine.Run()](src/Startup/Engine/Engine.cs) calls the methods defined in [IExecutionSteps](src/Startup/Steps/Interfaces/IExecutionSteps.cs). [ExecutionSteps.cs](src/Startup/Steps/ExecutionSteps.cs) handles each step and the final checks.

1. **Setup** — The PKG creates a master secret and publishes the system parameters.
2. **Extract** — The PKG uses the master secret and `bob@example.com` to derive Bob’s private key.
3. **Encrypt** — Enter a message of up to 63 UTF-8 bytes or press Enter for “Здравей, Боб!” The sender encrypts it using Bob’s email and the public parameters. The console shows the first 8 bytes of the masked message (`V`).
4. **Decrypt** — Bob uses his private key to recover the message. The app recomputes the ciphertext point and rejects a mismatch before displaying the plaintext.

The final two checks should both print `ДА` (yes). Bob recovers the original message and the app rejects Alice’s key.

**Educational use only.** Messages are limited to 63 UTF-8 bytes. The hash expansion and message encoding are specific to this demo. The implementation is unaudited and does not run in constant time.

[ETSI TR 103 719, §§ D.3.2.2–D.3.2.5](https://www.etsi.org/deliver/etsi_tr/103700_103799/103719/01.01.01_60/tr_103719v010101p.pdf) · [MIT License](LICENSE.md)
