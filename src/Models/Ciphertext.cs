namespace SakaiKasahara.Models;

/// <summary>
/// Carries the curve point and two masked values.
/// V hides the message and W hides the random value needed to recover it.
/// </summary>
public record Ciphertext(CurvePoint Point, byte[] V, byte[] W);
