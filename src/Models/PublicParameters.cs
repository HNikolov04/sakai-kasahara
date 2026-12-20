namespace SakaiKasahara.Models;

/// <summary>
/// Holds the master public key that senders use together with the recipient's identity.
/// </summary>
public record PublicParameters(CurvePoint MasterPublicKey);
