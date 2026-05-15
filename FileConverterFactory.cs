namespace Translytic.Tool.Converter;

internal static class FileConverterFactory
{
    private static readonly IDictionary<ConverterType, IFileConverter> Convertors =
        new Dictionary<ConverterType, IFileConverter>
        {
            { ConverterType.Acrobat, new AcrobatConverter() }, { ConverterType.Abbyy, new AbbyyConverter() }
        };

    public static IFileConverter Create(ConverterType converter)
    {
        if (Convertors.TryGetValue(converter, out var value)) return value;

        throw new NotImplementedException($"[{converter}] 没有实现转换器");
    }
}