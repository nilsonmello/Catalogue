using System.Globalization;

public static class InfoFormat
{
    public const string LabelColor = "#9b8fb3";

    public static string Line(string label, string value) =>
        $"<color={LabelColor}>{label}</color>  {value}";

    public static string Num(float v, string format = "0.0") =>
        v.ToString(format, CultureInfo.InvariantCulture);

    public static string Km(int km) =>
        km.ToString("N0", CultureInfo.InvariantCulture) + " km";
}