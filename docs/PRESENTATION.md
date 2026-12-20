# Sakai–Kasahara IBE · Project defense / Защита на проекта

Technical University of Sofia · Hristo Rosenov Nikolov

**EN** · Allow 10–12 minutes. Read only the English lines. Follow the links in order and point to each named expression as you speak. Keep the terminal beside the editor. For a five-minute version, use 1, 3, 5, 6, 8, 11 and 12.

**БГ** · Отдели 10–12 минути. Използвай само българските реплики. Следвай връзките по ред и посочвай съответния израз, докато говориш. Остави терминала до редактора. За пет минути използвай 1, 3, 5, 6, 8, 11 и 12.

**Before presenting / Преди защитата** · [Solution / Решение](../src/SakaiKasahara.slnx) · [Project / Проект](../src/SakaiKasahara.csproj)

Run from the repository root with .NET 10 / Изпълни от основната папка на проекта с .NET 10.

```bash
dotnet build src/SakaiKasahara.slnx
dotnet run --project src/SakaiKasahara.csproj --no-build
```

Keep one completed run visible. Run again at step 8. / Остави резултата от първото изпълнение на екрана. Стартирай отново на стъпка 8.

## 1 · The question / Задачата

**Show / Покажи** → [Messages.cs](../src/Constants/Messages.cs) → `Identity`, `OtherIdentity`, `Message` → terminal / терминал.

**EN** “How can I send Bob an encrypted message if all I know about him is his email address? In Sakai–Kasahara, I combine that address with the system’s public parameters. Today I’ll send ‘Hello, Bob!’ and check what happens when Alice tries to read it.”

**БГ** „Как да изпратя криптирано съобщение на Боб, ако за него знам само имейл адреса му? При Сакай–Касахара използвам този адрес заедно с публичните параметри на системата. Ще изпратя „Здравей, Боб!“ и ще проверя какво става, ако Алис се опита да го прочете.“

## 2 · Entry point / Начална точка

**Show / Покажи** → [Program.cs](../src/Program.cs) → [IEngine](../src/Startup/Engine/Interfaces/IEngine.cs) → [IExecutionSteps](../src/Startup/Steps/Interfaces/IExecutionSteps.cs) → [ISakaiKasaharaAlgorithm](../src/Algorithm/Interfaces/ISakaiKasaharaAlgorithm.cs).

**EN** “This is one .NET 10 console project. I create the algorithm, pass it to the demonstration steps, and pass those steps to the engine. The interfaces show what each component can call. For example, the engine can start encryption without knowing how to multiply curve points.”

**БГ** „Това е едно конзолно приложение на .NET 10. Създавам обект за алгоритъма, подавам го на класа за демонстрацията, а него подавам на Engine. Интерфейсите показват кои методи може да извика всеки компонент. Например Engine може да стартира криптирането, без да знае как се умножава точка по число.“

## 3 · Who knows what? / Кой с какво разполага?

**Show / Покажи** → [Engine.Run](../src/Startup/Engine/Engine.cs) → compare / сравни `Extract(masterKeys)` and / и `Encrypt(masterKeys.PublicParameters)`.

**EN** “This is the most important difference in the code. The trusted private key generator, or PKG, needs the master secret to issue Bob’s key. The sender only receives the public part. I simulate both roles and Bob in one process. In a real deployment, the PKG would have to verify Bob’s identity and deliver his key privately.”

**БГ** „Тук се вижда най-важната разлика. Довереният център за издаване на ключове, или PKG, използва главния таен ключ, за да издаде ключа на Боб. Подателят получава само публичната част. В приложението симулирам центъра, подателя и Боб в един процес. В реална система центърът трябва да установи самоличността на Боб и да му предаде ключа по защитен канал.“

## 4 · Data / Данни

**Show / Покажи** → [CryptoModels.cs](../src/Models/CryptoModels.cs) → `CurvePoint`, `MasterKeyPair`, `PublicParameters`, `PrivateKey`, `Ciphertext`.

**EN** “A curve point has two coordinates. The special point at infinity acts like zero in addition. The master key pair keeps the secret private and exposes the public point. Bob’s key contains his identity and a secret point. The ciphertext has three parts, a point and two byte arrays called V and W. Watch where those three parts come from.”

**БГ** „Точката върху кривата има две координати. Специалната точка в безкрайността играе ролята на нула при събиране. MasterKeyPair пази тайната стойност и предоставя публичната точка. Ключът на Боб съдържа неговата идентичност и тайна точка. Криптограмата се състои от точка и два масива от байтове, V и W. След малко ще видим как се получават.“

## 5 · Setup / Създаване на системните ключове

**Show / Покажи** → [SakaiKasaharaAlgorithm.Setup](../src/Algorithm/SakaiKasaharaAlgorithm.cs) → `RandomNumberGenerator` → `Multiply`. Keep this file open / Остави файла отворен.

```text
B = EllipticCurve.Generator
q = EllipticCurve.Q
MPK = s · B
```

**EN** “I call the generator point B. The PKG chooses a random secret number s between one and q minus one. Multiplying B by s gives the master public key. I can publish that point and keep s inside the PKG.”

**БГ** „Означавам пораждащата точка с B. Центърът избира случайно тайно число s между едно и q минус едно. Умножавам точката B по s и получавам главния публичен ключ. Мога да публикувам тази точка, а s остава в центъра.“

## 6 · Extract / Издаване на частен ключ

**Show / Покажи** → `Extract` → `HashIdentity` → [MasterKeyPair.DerivePrivateKeyPoint](../src/Models/CryptoModels.cs).

```text
z = H1("bob@example.com")
SK_Bob = ((s + z)⁻¹ mod q) · B
```

**EN** “I hash Bob’s email into a number z. The PKG adds z to the master secret and takes the modular inverse. That means the two numbers multiply to one modulo q. Multiplying B by that inverse gives Bob’s private point. The code checks for zero because zero has no inverse.”

**БГ** „Хеширам имейла на Боб и получавам число z. Центърът събира z с главната тайна стойност и намира обратния елемент по модул q. Произведението на сумата и обратния ѝ елемент дава остатък едно при деление на q. Умножавам B по този обратен елемент и получавам тайната точка на Боб. Проверявам за нула, защото тя няма обратен елемент.“

## 7 · Arithmetic / Математически операции

**Show / Покажи** → [ModularArithmetic.cs](../src/Mathematics/ModularArithmetic.cs) → `Mod`, `Inverse`, `ToFixedBytes` → [EllipticCurve.cs](../src/Mathematics/EllipticCurve.cs) → `Add`, `Multiply`, `InSubgroup`.

**EN** “Here’s a small example of the inverse. Three times five is fifteen, which leaves one modulo seven. The code uses the extended Euclidean algorithm for much larger numbers. P is the modulus for coordinates and Q is the order of the generator. To multiply a point by five, I double it twice and add the original point. The subgroup check tests the coordinates, the curve equation and the result of multiplying by Q.”

**БГ** „Ето малък пример за обратен елемент. Три по пет е петнадесет, което дава остатък едно при деление на седем. В кода използвам разширения алгоритъм на Евклид за много по-големи числа. P е модулът за координатите, а Q е редът на пораждащата точка. За да умножа точка по пет, я удвоявам два пъти и добавям първоначалната точка. Проверката за принадлежност към подгрупата обхваща координатите, уравнението на кривата и резултата от умножението по Q.“

**If asked / При въпрос** · `Hex` reads constants / чете константите. `F` reduces modulo P / свежда по модул P. `Slope` and `AddWithSlope` compute the slope and resulting point / изчисляват наклона и получената точка. `Bytes` → `ToFixedBytes` writes 128 bytes, most significant first / записва 128 байта, като започва от старшия. `Encode` serializes a point and is unused in the demo / кодира точка и не се извиква в демонстрацията.

## 8 · Encrypt / Криптиране

**Show / Покажи** → [ExecutionSteps.Encrypt](../src/Startup/Steps/ExecutionSteps.cs) → [SakaiKasaharaAlgorithm.Encrypt](../src/Algorithm/SakaiKasaharaAlgorithm.cs) → `IdentityPoint`, `EncryptionScalar`, `GeneratorPower`, `new Ciphertext`.

```text
D = MPK + z · B
b = H2(a, M)
C = b · D
R = e(B, B)ᵇ
V = M XOR H3(a)
W = a XOR H4(R)
```

**EN** “M is the encoded message. The sender builds Bob’s public point D from the master public key and his identity. I generate a fresh random block a and hash it with M to get b. That gives me the ciphertext point C and a pairing value R. V masks the message. W masks the random block. Bob needs all three parts to recover and check the message.”

**БГ** „M е кодираното съобщение. Подателят получава публичната точка D на Боб от главния публичен ключ и идентичността му. Генерирам нов случаен блок a и го хеширам заедно с M, за да получа b. С него изчислявам точката C от криптограмата и стойността R. V маскира съобщението, а W маскира случайния блок. На Боб му трябват и трите части, за да възстанови и провери съобщението.“

**Run again / Стартирай отново** → `dotnet run --project src/SakaiKasahara.csproj --no-build` → compare / сравни `Криптограма (начало на V)`.

**EN** “The first eight bytes of V changed even though the text stayed the same. Each run creates fresh system keys and encryption randomness. The program keeps the entire ciphertext in memory.”

**БГ** „Първите осем байта на V се промениха, въпреки че текстът е същият. При всяко стартиране се създават нови системни ключове и нов случаен блок за криптиране. Програмата пази цялата криптограма в паметта.“

## 9 · Encoding and hashing / Кодиране и хеширане

**Show / Покажи** → `EncodeMessage`, `DecodeMessage` → `HashScalar`, `ExpandHash`, `MessageMask`, `RandomMask`, `Xor`.

**EN** “One byte stores the length, leaving 63 bytes for UTF-8 text. Decoding checks the length and zero padding. I use SHA-256 with a counter to produce enough bytes. A prefix from one to four separates the four hash functions. The first two produce numbers modulo Q. The last two produce masks. Applying the same XOR mask twice restores the input.”

**БГ** „Един байт пази дължината и остават 63 байта за текста в UTF-8. При декодиране проверявам дължината и запълването с нули. Използвам SHA-256 с брояч, за да получа достатъчно байтове. Начален байт от едно до четири разграничава четирите хеш функции. Първите две дават числа по модул Q, а другите две дават маски. Ако приложа една и съща маска два пъти с XOR, възстановявам входните данни.“

## 10 · Why Bob gets the same value / Защо Боб получава същата стойност

**Show / Покажи** → [BilinearPairing.cs](../src/Mathematics/BilinearPairing.cs) → `GeneratorPower` beside / до `Evaluate`. Point to the matching factors / Посочи взаимно обратните множители.

```text
D = (s + z) · B
C = b · (s + z) · B
e(C, SK_Bob) = e(B, B)^[b · (s + z) · (s + z)⁻¹] = e(B, B)ᵇ
```

**EN** “This is the key idea. Bilinearity lets me move the factors from the two points into the exponent. Bob’s private key supplies the inverse of the factor in his public point. Their product is one modulo q, leaving b. So Bob reconstructs the sender’s pairing value without knowing the master secret.”

**БГ** „Това е основната идея. Благодарение на билинейността пренасям множителите от двете точки в показателя на степента. Частният ключ на Боб съдържа обратния елемент на множителя от публичната му точка. Произведението им е едно по модул q и в показателя остава b. Така Боб получава същата стойност като подателя, без да знае главния таен ключ.“

**Show / Покажи** → `Fp2` → `LineAndAdd` → last line of / последния ред на `Evaluate`.

**EN** “The sender starts from a precomputed pairing represented by EllipticCurve.G. The generator point itself is called Generator. On Bob’s side, Evaluate accumulates line values as it doubles and adds points. Fp2 handles two-component arithmetic. Pow and Representative produce the final value used for the mask.”

**БГ** „Подателят използва предварително изчислена стойност на сдвояването, представена чрез EllipticCurve.G. Самата пораждаща точка се казва Generator. При Боб методът Evaluate натрупва стойности на прави при удвояване и събиране на точки. Fp2 извършва операции с двукомпонентни числа. Pow и Representative дават крайната стойност за маската.“

## 11 · Decrypt and validate / Декриптиране и проверка

**Show / Покажи** → [Decrypt](../src/Algorithm/SakaiKasaharaAlgorithm.cs) → `InSubgroup` → `Evaluate` → `expected != ciphertext.Point` → `finally`.

**EN** “I check the block sizes and curve points first. Using the pairing result, Bob unmasks W to recover the random block, then unmasks V to recover the message. He recomputes the ciphertext point. If it differs, the method throws an exception before returning text. The finally block clears the two recovered byte arrays.”

**БГ** „Първо проверявам размерите на блоковете и точките върху кривата. С резултата от сдвояването Боб премахва маската от W и възстановява случайния блок. С него премахва маската от V и възстановява съобщението. Изчислява отново точката от криптограмата. Ако тя е различна, методът хвърля изключение, преди да върне текст. Във finally изчиствам двата възстановени масива от байтове.“

**Show / Покажи** → [ExecutionSteps.Validate](../src/Startup/Steps/ExecutionSteps.cs) → `OtherIdentity` → `catch` → terminal / терминал.

```text
Декриптирано съобщение: Здравей, Боб!
Съобщенията съвпадат: ДА
Ключът на alice@example.com е отхвърлен: ДА
```

**EN** “The first yes means Bob recovered exactly what I sent. For the second test, I issue Alice a valid key under the same master key and reuse Bob’s ciphertext. The second yes means decryption failed as expected. The process exits with zero only when both checks pass.”

**БГ** „Първото „ДА“ означава, че Боб е получил точно изпратения текст. За втората проверка издавам валиден ключ на Алис със същия главен ключ и използвам същата криптограма за Боб. Второто „ДА“ означава, че декриптирането е отказано, както очаквах. Програмата завършва с код нула само ако и двете проверки са успешни.“

## 12 · Closing / Заключение

**Show / Покажи** → [README](../README.md) → educational limits / ограничения.

**EN** “The sender can address Bob using his email and shared public parameters. The trade-off is trust. The PKG can issue anyone’s key. This demo illustrates the four operations, with its own message format and hash expansion. It has no identity verification service, independent audit or constant-time implementation. I would use it for teaching only.”

**БГ** „Подателят може да криптира за Боб чрез имейла му и общите публични параметри. Цената на това удобство е доверието в центъра, който може да издаде ключ за всеки. Демонстрацията показва четирите операции със собствен формат на съобщението и собствен начин за разширяване на хеша. Липсват услуга за проверка на самоличността и независим одит. Операциите не се изпълняват за константно време. Бих използвал приложението само за обучение.“

## Questions / Въпроси

**Does this prove who sent the message? / Доказва ли се кой е подателят?**

EN · “No. Anyone with the public parameters and Bob’s identity can encrypt for him. The demo has no digital signature.”

БГ · „Не. Всеки с публичните параметри и идентичността на Боб може да криптира за него. В демонстрацията няма цифров подпис.“

**What does VerifyKey do? / Какво прави VerifyKey?** → [VerifyKey](../src/Algorithm/SakaiKasaharaAlgorithm.cs)

EN · “It checks whether the private point matches the identity under these public parameters. The pairing should equal the precomputed generator pairing. The normal demo tests decryption instead of calling this helper.”

БГ · „Проверява дали тайната точка съответства на идентичността при тези публични параметри. Резултатът от сдвояването трябва да съвпадне с предварително изчислената стойност за генератора. При обичайното изпълнение проверявам декриптирането, без да извиквам този помощен метод.“

**Why 63 bytes? / Защо 63 байта?**

EN · “That limit comes from my 64-byte block format. A Bulgarian letter takes two UTF-8 bytes, so 32 such letters exceed the limit.”

БГ · „Ограничението идва от избрания формат с блок от 64 байта. Една българска буква заема два байта в UTF-8, така че 32 такива букви надхвърлят лимита.“

**Reference / Източник** · [ETSI TR 103 719, D.3.2.2–D.3.2.5](https://www.etsi.org/deliver/etsi_tr/103700_103799/103719/01.01.01_60/tr_103719v010101p.pdf)
