using UnitConverterApi.Converters;

namespace UnitConverterApi.Services;

public class ConversionService : IConversionService
{
    public double Convert(
        double value,
        string fromUnit,
        string toUnit)
    {
        if (LengthConverter.CanHandle(fromUnit) &&
            LengthConverter.CanHandle(toUnit))
        {
            return LengthConverter.Convert(
                value,
                fromUnit,
                toUnit);
        }

        if (WeightConverter.CanHandle(fromUnit) &&
            WeightConverter.CanHandle(toUnit))
        {
            return WeightConverter.Convert(
                value,
                fromUnit,
                toUnit);
        }

        if (TemperatureConverter.CanHandle(fromUnit) &&
            TemperatureConverter.CanHandle(toUnit))
        {
            return TemperatureConverter.Convert(
                value,
                fromUnit,
                toUnit);
        }

        throw new ArgumentException(
            "Unsupported conversion.");
    }
}