using System.Reflection;
using Acrobat;
using log4net;

namespace Translytic.Tool.Converter;

/// <summary>
///     Adobe Acrobat PDF 转换器
/// </summary>
internal class AcrobatConverter : IFileConverter
{
    private static readonly ILog Logger = LogManager.GetLogger(typeof(AcrobatConverter));

    #region 文件导出信息

    private static readonly IDictionary<TargetFileType, string> Mappings =
        new Dictionary<TargetFileType, string>
        {
            { TargetFileType.Docx, "com.adobe.acrobat.docx" },
            { TargetFileType.Txt, "com.adobe.acrobat.plain-text" }
        };

    #endregion


    /// <summary>
    ///     转换文件
    /// </summary>
    /// <param name="context">转换上下文</param>
    public void Convert(ConversionRequest context)
    {
        var doc = new AcroPDDoc();
        doc.Open(context.Source);
        var obj = doc.GetJSObject();
        var type = obj.GetType();

        var fileType = Mappings[context.TargetFileType];

        object[] param =
        [
            context.Target, fileType, "", false, false
        ];

        type.InvokeMember(
            "saveAs",
            BindingFlags.InvokeMethod | BindingFlags.Public | BindingFlags.Instance,
            null, obj, param);

        doc.Close();

        Logger.Info($"Successfully converted {context.Source} to {context.Target}");
    }

    /// <summary>
    ///     列出支持的源文件类型
    /// </summary>
    /// <returns>支持的源文件类型列表</returns>
    public List<SourceFileType> ListSupportSourceFileTypes()
    {
        return [SourceFileType.Pdf];
    }

    /// <summary>
    ///     列出支持的目标文件类型
    /// </summary>
    /// <returns>支持的目标文件类型列表</returns>
    public List<TargetFileType> ListSupportTargetFileTypes()
    {
        return [TargetFileType.Docx, TargetFileType.Txt];
    }
}