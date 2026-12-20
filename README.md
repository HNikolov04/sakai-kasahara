# Sakai-Kasahara IBE

Technical University of Sofia · Cybersecurity course project · Hristo Rosenov Nikolov

The sender encrypts a message for Bob using his email address and public system parameters. A trusted private key generator (PKG) can issue a key for any identity, so every recipient must trust it.

## Run

From the repository root with the .NET 10 SDK installed, run

```bash
dotnet run --project src/SakaiKasahara.csproj
```

## Follow the demo

[Engine.Run()](src/Startup/Engine/Engine.cs) calls the methods defined in [IExecutionSteps](src/Startup/Steps/Interfaces/IExecutionSteps.cs). [ExecutionSteps.cs](src/Startup/Steps/ExecutionSteps.cs) handles each step and the final checks.

1. **Setup** — The PKG creates a master secret and publishes the system parameters.
2. **Extract** — The PKG uses the master secret and `bob@example.com` to derive Bob’s private key.
3. **Encrypt** — The sender uses Bob’s email and the public parameters to encrypt “Здравей, Боб!”.
4. **Decrypt** — Bob uses his private key to recover the message.

The final two checks should both print `ДА` (yes). Bob recovers the original message and the app rejects Alice’s key.

**Educational use only.** Messages are limited to 63 UTF-8 bytes. The implementation is unaudited and does not run in constant time.

[ETSI TR 103 719, §§ D.3.2.2–D.3.2.5](https://www.etsi.org/deliver/etsi_tr/103700_103799/103719/01.01.01_60/tr_103719v010101p.pdf) · [MIT License](LICENSE.md)
