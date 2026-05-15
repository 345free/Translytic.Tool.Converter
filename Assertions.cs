namespace Translytic.Tool.Converter;

/// <summary>
///     文件断言工具类
/// </summary>
public static class Assertions
{
    /// <summary>
    ///     断言文件存在
    /// </summary>
    /// <param name="filename">文件路径</param>
    /// <exception cref="FileNotFoundException">文件不存在时抛出</exception>
    public static void IsExists(string filename)
    {
        if (!File.Exists(filename)) throw new FileNotFoundException($"文件不存在：{filename}");
    }

    /// <summary>
    ///     断言文件为 PDF 格式
    /// </summary>
    /// <param name="filename">文件路径</param>
    /// <param name="message">错误消息</param>
    /// <exception cref="ArgumentException">文件不是 PDF 格式时抛出</exception>
    public static void IsPdfFile(string filename, string message)
    {
        CheckFileType(filename, new List<string> { "pdf" }, message);
    }

    /// <summary>
    ///     断言文件为文本格式
    /// </summary>
    /// <param name="filename">文件路径</param>
    /// <param name="message">错误消息</param>
    /// <exception cref="ArgumentException">文件不是文本格式时抛出</exception>
    public static void IsTextFile(string filename, string message)
    {
        CheckFileType(filename, new List<string> { "txt" }, message);
    }

    /// <summary>
    ///     断言文件为 Word 格式
    /// </summary>
    /// <param name="filename">文件路径</param>
    /// <param name="message">错误消息</param>
    /// <exception cref="ArgumentException">文件不是 Word 格式时抛出</exception>
    public static void IsWordFile(string filename, string message)
    {
        var exts = new List<string> { ".doc", ".docx" };
        CheckFileType(filename, exts, message);
    }

    private static void CheckFileType(string filename, List<string> exts, string message)
    {
        if (string.IsNullOrEmpty(filename)) throw new ArgumentNullException(nameof(filename));

        if (!exts.Contains(Path.GetExtension(filename).ToLower())) throw new ArgumentException(message);
    }
}