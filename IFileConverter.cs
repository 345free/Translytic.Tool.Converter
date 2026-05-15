namespace Translytic.Tool.Converter;

internal interface IFileConverter
{
    /// <summary>
    ///     转换
    /// </summary>
    /// <param name="context">参数</param>
    void Convert(ConversionRequest request);

    /// <summary>
    ///     支持原文文件类型
    /// </summary>
    List<SourceFileType> ListSupportSourceFileTypes();

    List<TargetFileType> ListSupportTargetFileTypes();
}