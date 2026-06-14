namespace UnitConverterApi.Services;

public interface IConversionService
{
    double Convert(
        double value,
        string fromUnit,
        string toUnit);
}