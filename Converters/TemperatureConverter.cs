namespace UnitConverterApi.Converters;

public static class TemperatureConverter
{
    public static bool CanHandle(string unit)
    {
        string[] units =
        {
            "celsius",
            "fahrenheit",
            "kelvin"
        };

        return units.Contains(unit.ToLower());
    }

    public static double Convert(
        double value,
        string from,
        string to)
    {
        double celsius = from.ToLower() switch
        {
            "fahrenheit" => (value - 32) * 5 / 9,
            "kelvin" => value - 273.15,
            _ => value
        };

        return to.ToLower() switch
        {
            "fahrenheit" => celsius * 9 / 5 + 32,
            "kelvin" => celsius + 273.15,
            _ => celsius
        };
    }
}