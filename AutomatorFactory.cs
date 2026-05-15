using Translytic.Tool.Converter.Automator;

namespace Translytic.Tool.Converter;

/// <summary>
///     自动化器工厂，负责根据目标文件类型创建对应的 Automator 实例
/// </summary>
internal static class AutomatorFactory
{
    /// <summary>
    ///     根据目标文件类型创建对应的 Automator 实例
    /// </summary>
    /// <param name="targetFileType">目标文件类型</param>
    /// <param name="langCode">语言代码</param>
    /// <returns>对应的 Automator 实例</returns>
    /// <exception cref="NotImplementedException">当目标文件类型不支持时抛出</exception>
    public static AbstractFineReaderAutomator Create(TargetFileType targetFileType, string langCode)
    {
        return targetFileType switch
        {
            TargetFileType.Docx => new FineReaderPdf2WordAutomator(langCode),
            TargetFileType.Txt => new FineReaderImg2TxtAutomator(langCode),
            TargetFileType.Pptx => throw new NotImplementedException("Abbyy 不支持的输出类型: PPTX"),
            _ => throw new NotImplementedException($"Abbyy 不支持的输出类型: {targetFileType}")
        };
    }
}