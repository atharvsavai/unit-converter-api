namespace UnitConverterApi.Converters;

public static class WeightConverter
{
    private static readonly Dictionary<string, double> Units =
        new()
        {
            { "gram", 1 },
            { "kilogram", 1000 },
            { "pound", 453.592 }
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
        var grams = value * Units[from.ToLower()];

        return grams / Units[to.ToLower()];
    }
}