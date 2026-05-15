namespace Translytic.Tool.Converter;

internal class ConversionRequest
{
    /// <summary>
    ///     源文件
    /// </summary>
    public string Source { get; set; } = null!;

    /// <summary>
    ///     目标文件
    /// </summary>
    public string Target { get; set; } = null!;

    /// <summary>
    ///     转换后文件类型
    /// </summary>
    public TargetFileType TargetFileType { get; set; }

    public ConvertExtraConfig ExtraConfig { get; set; } = null!;
}