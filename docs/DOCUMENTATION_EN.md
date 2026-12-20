# Sakai–Kasahara IBE · Project defense

Technical University of Sofia · Hristo Rosenov Nikolov

Allow 10–12 minutes. Follow the links in order and point to each named expression as you speak. Keep the terminal beside the editor. For a five-minute version, use 1, 3, 5, 6, 8, 11 and 12.

**Before presenting** · [Solution](../src/SakaiKasahara.slnx) · [Project](../src/SakaiKasahara.csproj)

Run from the repository root with .NET 10.

```bash
dotnet build src/SakaiKasahara.slnx
dotnet run --project src/SakaiKasahara.csproj --no-build
```

Keep one completed run visible. Run again at step 8.

## 1 · The question

**Show** → [Messages.cs](../src/Constants/Messages.cs) → `Identity`, `OtherIdentity`, `Message` → terminal.

“How can I send Bob an encrypted message if all I know about him is his email address? In Sakai–Kasahara, I combine that address with the system’s public parameters. Today I’ll send ‘Hello, Bob!’ and check what happens when Alice tries to read it.”

## 2 · Entry point

**Show** → [Program.cs](../src/Program.cs) → [IEngine](../src/Startup/Engine/Interfaces/IEngine.cs) → [IExecutionSteps](../src/Startup/Steps/Interfaces/IExecutionSteps.cs) → [ISakaiKasaharaAlgorithm](../src/Algorithm/Interfaces/ISakaiKasaharaAlgorithm.cs).

“This is one .NET 10 console project. I create the algorithm, pass it to the demonstration steps, and pass those steps to the engine. The interfaces show what each component can call. For example, the engine can start encryption without knowing how to multiply curve points.”

## 3 · Who knows what?

**Show** → [Engine.Run](../src/Startup/Engine/Engine.cs) → compare `Extract(masterKeys)` and `Encrypt(masterKeys.PublicParameters)`.

“This is the most important difference in the code. The trusted private key generator, or PKG, needs the master secret to issue Bob’s key. The sender only receives the public part. I simulate both roles and Bob in one process. In a real deployment, the PKG would have to verify Bob’s identity and deliver his key privately.”

## 4 · Data

**Show** → [CurvePoint](../src/Models/CurvePoint.cs) → [MasterKeyPair](../src/Models/MasterKeyPair.cs) → [PublicParameters](../src/Models/PublicParameters.cs) → [PrivateKey](../src/Models/PrivateKey.cs) → [Ciphertext](../src/Models/Ciphertext.cs).

“A curve point has two coordinates. The special point at infinity acts like zero in addition. The master key pair keeps the secret private and exposes the public point. Bob’s key contains his identity and a secret point. The ciphertext has three parts, a point and two byte arrays called V and W. Watch where those three parts come from.”

## 5 · Setup

**Show** → [SakaiKasaharaAlgorithm.Setup](../src/Algorithm/SakaiKasaharaAlgorithm.cs) → `RandomNumberGenerator` → `Multiply`. Keep this file open.

```text
B = EllipticCurve.Generator
q = EllipticCurve.Q
MPK = s · B
```

“I call the generator point B. The PKG chooses a random secret number s between one and q minus one. Multiplying B by s gives the master public key. I can publish that point and keep s inside the PKG.”

## 6 · Extract

**Show** → `Extract` → `HashIdentity` → [MasterKeyPair.DerivePrivateKeyPoint](../src/Models/MasterKeyPair.cs).

```text
z = H1("bob@example.com")
SK_Bob = ((s + z)⁻¹ mod q) · B
```

“I hash Bob’s email into a number z. The PKG adds z to the master secret and takes the modular inverse. That means the two numbers multiply to one modulo q. Multiplying B by that inverse gives Bob’s private point. The code checks for zero because zero has no inverse.”

## 7 · Arithmetic

**Show** → [ModularArithmetic.cs](../src/Mathematics/ModularArithmetic.cs) → `Mod`, `Inverse`, `ToFixedBytes` → [EllipticCurve.cs](../src/Mathematics/EllipticCurve.cs) → `Add`, `Multiply`, `InSubgroup`.

“Here’s a small example of the inverse. Three times five is fifteen, which leaves one modulo seven. The code uses the extended Euclidean algorithm for much larger numbers. P is the modulus for coordinates and Q is the order of the generator. To multiply a point by five, I double it twice and add the original point. The subgroup check tests the coordinates, the curve equation and the result of multiplying by Q.”

**If asked** · `Hex` reads constants. `F` reduces modulo P. `Slope` and `AddWithSlope` compute the slope and resulting point. `Bytes` → `ToFixedBytes` writes 128 bytes, most significant first. `Encode` serializes a point and is unused in the demo.

## 8 · Encrypt

**Show** → [ExecutionSteps.Encrypt](../src/Startup/Steps/ExecutionSteps.cs) → [SakaiKasaharaAlgorithm.Encrypt](../src/Algorithm/SakaiKasaharaAlgorithm.cs) → `IdentityPoint`, `EncryptionScalar`, `GeneratorPower`, `new Ciphertext`.

```text
D = MPK + z · B
b = H2(a, M)
C = b · D
R = e(B, B)ᵇ
V = M XOR H3(a)
W = a XOR H4(R)
```

“M is the encoded message. The sender builds Bob’s public point D from the master public key and his identity. I generate a fresh random block a and hash it with M to get b. That gives me the ciphertext point C and a pairing value R. V masks the message. W masks the random block. Bob needs all three parts to recover and check the message.”

**Run again** → `dotnet run --project src/SakaiKasahara.csproj --no-build` → compare `Криптограма (начало на V)`.

“The first eight bytes of V changed even though the text stayed the same. Each run creates fresh system keys and encryption randomness. The program keeps the entire ciphertext in memory.”

## 9 · Encoding and hashing

**Show** → `EncodeMessage`, `DecodeMessage` → `HashScalar`, `ExpandHash`, `MessageMask`, `RandomMask`, `Xor`.

“One byte stores the length, leaving 63 bytes for UTF-8 text. Decoding checks the length and zero padding. I use SHA-256 with a counter to produce enough bytes. A prefix from one to four separates the four hash functions. The first two produce numbers modulo Q. The last two produce masks. Applying the same XOR mask twice restores the input.”

## 10 · Why Bob gets the same value

**Show** → [BilinearPairing.cs](../src/Mathematics/BilinearPairing.cs) → `GeneratorPower` beside `Evaluate`. Point to the matching factors.

```text
D = (s + z) · B
C = b · (s + z) · B
e(C, SK_Bob) = e(B, B)^[b · (s + z) · (s + z)⁻¹] = e(B, B)ᵇ
```

“This is the key idea. Bilinearity lets me move the factors from the two points into the exponent. Bob’s private key supplies the inverse of the factor in his public point. Their product is one modulo q, leaving b. So Bob reconstructs the sender’s pairing value without knowing the master secret.”

**Show** → `Fp2` → `LineAndAdd` → last line of `Evaluate`.

“The sender starts from a precomputed pairing represented by EllipticCurve.G. The generator point itself is called Generator. On Bob’s side, Evaluate accumulates line values as it doubles and adds points. Fp2 handles two-component arithmetic. Pow and Representative produce the final value used for the mask.”

## 11 · Decrypt and validate

**Show** → [Decrypt](../src/Algorithm/SakaiKasaharaAlgorithm.cs) → `InSubgroup` → `Evaluate` → `expected != ciphertext.Point` → `finally`.

“I check the block sizes and curve points first. Using the pairing result, Bob unmasks W to recover the random block, then unmasks V to recover the message. He recomputes the ciphertext point. If it differs, the method throws an exception before returning text. The finally block clears the two recovered byte arrays.”

**Show** → [ExecutionSteps.Validate](../src/Startup/Steps/ExecutionSteps.cs) → `OtherIdentity` → `catch` → terminal.

```text
Декриптирано съобщение: Здравей, Боб!
Съобщенията съвпадат: ДА
Ключът на alice@example.com е отхвърлен: ДА
```

“The first yes means Bob recovered exactly what I sent. For the second test, I issue Alice a valid key under the same master key and reuse Bob’s ciphertext. The second yes means decryption failed as expected. The process exits with zero only when both checks pass.”

## 12 · Closing

**Show** → [README](../README.md) → educational limits.

“The sender can address Bob using his email and shared public parameters. The trade-off is trust. The PKG can issue anyone’s key. This demo illustrates the four operations, with its own message format and hash expansion. It has no identity verification service, independent audit or constant-time implementation. I would use it for teaching only.”

## Questions

**Does this prove who sent the message?**

“No. Anyone with the public parameters and Bob’s identity can encrypt for him. The demo has no digital signature.”

**What does VerifyKey do?** → [VerifyKey](../src/Algorithm/SakaiKasaharaAlgorithm.cs)

“It checks whether the private point matches the identity under these public parameters. The pairing should equal the precomputed generator pairing. The normal demo tests decryption instead of calling this helper.”

**Why 63 bytes?**

“That limit comes from my 64-byte block format. A Bulgarian letter takes two UTF-8 bytes, so 32 such letters exceed the limit.”

**Reference** · [ETSI TR 103 719, D.3.2.2–D.3.2.5](https://www.etsi.org/deliver/etsi_tr/103700_103799/103719/01.01.01_60/tr_103719v010101p.pdf)
