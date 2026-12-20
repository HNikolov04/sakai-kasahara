namespace SakaiKasahara.Models;

/// <summary>
/// Pairs a recipient's identity with the secret curve point used to decrypt messages.
/// </summary>
public record PrivateKey(string Identity, CurvePoint SecretPoint);
