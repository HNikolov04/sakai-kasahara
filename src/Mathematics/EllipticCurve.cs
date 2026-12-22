using System.Numerics;
using SakaiKasahara.Models;

namespace SakaiKasahara.Mathematics;

/// <summary>
/// Adds points on the curve and multiplies them by integers using repeated doubling and addition.
/// These operations produce keys and ciphertext points.
/// </summary>
public static class EllipticCurve
{
    // Модул за координатите на точките.
    // F го използва при изчисляване на нови координати.
    public static readonly BigInteger P = Hex("""
        997ABB1F 0A563FDA 65C61198 DAD0657A
        416C0CE1 9CB48261 BE9AE358 B3E01A2E
        F40AAB27 E2FC0F1B 228730D5 31A59CB0
        E791B39F F7C88A19 356D27F4 A666A6D0
        E26C6487 326B4CD4 512AC5CD 65681CE1
        B6AFF4A8 31852A82 A7CF3C52 1C3C09AA
        9F94D6AF 56971F1F FCE3E823 89857DB0
        80C5DF10 AC7ACE87 666D807A FEA85FEB
        """);
    // Ред на подгрупата и модул за скаларите.
    // Setup избира главната тайна между 1 и Q−1.
    public static readonly BigInteger Q = Hex("""
        265EAEC7 C2958FF6 99718466 36B4195E
        905B0338 672D2098 6FA6B8D6 2CF8068B
        BD02AAC9 F8BF03C6 C8A1CC35 4C69672C
        39E46CE7 FDF22286 4D5B49FD 2999A9B4
        389B1921 CC9AD335 144AB173 595A0738
        6DABFD2A 0C614AA0 A9F3CF14 870F026A
        A7E535AB D5A5C7C7 FF38FA08 E2615F6C
        203177C4 2B1EB3A1 D99B601E BFAA17FB
        """);
    // Базова точка на подгрупата.
    // Setup я умножава по тайната на PKG за публичния ключ.
    public static readonly CurvePoint Generator = new(Hex("""
        53FC09EE 332C29AD 0A799005 3ED9B52A
        2B1A2FD6 0AEC69C6 98B2F204 B6FF7CBF
        B5EDB6C0 F6CE2308 AB10DB90 30B09E10
        43D5F22C DB9DFA55 718BD9E7 406CE890
        9760AF76 5DD5BCCB 337C8654 8B72F2E1
        A702C339 7A60DE74 A7C1514D BA66910D
        D5CFB4CC 80728D87 EE9163A5 B63F73EC
        80EC46C4 967E0979 880DC8AB EAE63895
        """), Hex("""
        0A824906 3F6009F1 F9F1F053 3634A135
        D3E82016 02990696 3D778D82 1E141178
        F5EA69F4 654EC2B9 E7F7F5E5 F0DE55F6
        6B598CCF 9A140B2E 416CFF0C A9E032B9
        70DAE117 AD547C6C CAD696B5 B7652FE0
        AC6F1E80 164AA989 492D979F C5A4D5F2
        13515AD7 E9CB99A9 80BDAD5A D5BB4636
        ADB9B570 6A67DCDE 75573FD7 1BEF16D7
        """));
    // Числов представител на сдвояването на базовата точка със себе си.
    // GeneratorPower го използва при криптиране.
    public static readonly BigInteger G = Hex("""
        66FC2A43 2B6EA392 148F1586 7D623068
        C6A87BD1 FB94C41E 27FABE65 8E015A87
        371E9474 4C96FEDA 449AE956 3F8BC446
        CBFDA85D 5D00EF57 7072DA8F 541721BE
        EE0FAED1 828EAB90 B99DFB01 38C78433
        55DF0460 B4A9FD74 B4F1A32B CAFA1FFA
        D682C033 A7942BCC E3720F20 B9B7B040
        3C8CAE87 B7A0042A CDE0FAB3 6461EA46
        """);
    public const int FieldBytes = 128;

    // Чете число в шестнадесетичен формат.
    // Зарежда P, Q, координатите на Generator и G.
    public static BigInteger Hex(string value) => new(
        Convert.FromHexString(string.Concat(value.Where(c => !char.IsWhiteSpace(c)))),
        isUnsigned: true, isBigEndian: true);

    // Записва числото в 128 байта.
    // RandomMask използва байтовете като вход за хеширане.
    public static byte[] Bytes(BigInteger value) => ModularArithmetic.ToFixedBytes(value, FieldBytes);

    // Свежда координата по модул P.
    // AddWithSlope го използва за двете нови координати.
    public static BigInteger F(BigInteger value) => ModularArithmetic.Mod(value, P);

    // Намира наклона на правата или допирателната.
    // Add и LineAndAdd го използват за изчисляване на новата точка.
    public static BigInteger Slope(CurvePoint a, CurvePoint b) => a == b
        ? F(3 * (a.X * a.X - 1) * ModularArithmetic.Inverse(2 * a.Y, P))
        : F((b.Y - a.Y) * ModularArithmetic.Inverse(b.X - a.X, P));
    // Изчислява новата точка по даден наклон.
    // LineAndAdd използва повторно наклона на правата.
    public static CurvePoint AddWithSlope(CurvePoint a, CurvePoint b, BigInteger slope)
    {
        BigInteger x = F(slope * slope - a.X - b.X);
        return new(x, F(slope * (a.X - x) - a.Y));
    }
    // Събира две точки, включително специалните случаи.
    // Multiply го използва за удвояване и натрупване на точки.
    public static CurvePoint Add(CurvePoint a, CurvePoint b)
    {
        if (a.Infinity) return b;
        if (b.Infinity) return a;
        if (a.X == b.X && F(a.Y + b.Y) == 0) return CurvePoint.Zero;
        return AddWithSlope(a, b, Slope(a, b));
    }
    // Умножава точка по скалар чрез удвояване и събиране.
    // Setup изчислява така публичния ключ на PKG.
    public static CurvePoint Multiply(BigInteger k, CurvePoint point)
    {
        if (k < 0) throw new ArgumentOutOfRangeException(nameof(k));
        CurvePoint result = CurvePoint.Zero;
        while (k > 0)
        {
            if (!k.IsEven) result = Add(result, point);
            k >>= 1;
            if (k > 0) point = Add(point, point);
        }
        return result;
    }
    // Проверява за крайна точка в подгрупата.
    // Decrypt проверява така точките на ключовете и криптограмата.
    public static bool InSubgroup(CurvePoint a) => !a.Infinity && a.X >= 0 && a.X < P && a.Y >= 0 && a.Y < P
        && F(a.Y * a.Y - a.X * a.X * a.X + 3 * a.X) == 0 && Multiply(Q, a).Infinity;
    // Кодира точката без компресия.
    // Подготвя байтове за пренос, но демото подава точката директно.
    public static byte[] Encode(CurvePoint point)
    {
        if (point.Infinity) throw new ArgumentException("Point at infinity.", nameof(point));
        return [4, .. Bytes(point.X), .. Bytes(point.Y)];
    }

}
