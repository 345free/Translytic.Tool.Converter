namespace Translytic.Tool.Converter.Automator;

/// <summary>
///     FineReader 自动化参数上下文
/// </summary>
internal class FineReaderAutomatorContext
{
    /// <summary>
    ///     FineReader exe 路径
    /// </summary>
    public string FineReaderPath { get; set; } = null!;

    /// <summary>
    ///     源文件路径
    /// </summary>
    public string SourceFile { get; set; } = null!;

    /// <summary>
    ///     目标文件路径
    /// </summary>
    public string TargetFile { get; set; } = null!;
}