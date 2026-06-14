namespace UnitConverterApi.Converters;

public static class LengthConverter
{
    private static readonly Dictionary<string, double> Units =
        new()
        {
            { "meter", 1 },
            { "kilometer", 1000 },
            { "feet", 0.3048 },
            { "inch", 0.0254 }
        };

    public static bool CanHandle(string unit)
    {
        return Units.ContainsKey(unit.ToLower());
    }

    public static double Convert(
        double value,
        string from,
        string to)
    {
        var meters = value * Units[from.ToLower()];

        return meters / Units[to.ToLower()];
    }
}