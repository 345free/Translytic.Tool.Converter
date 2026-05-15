using log4net;
using Newtonsoft.Json.Linq;
using Translytic.Tool.Converter.Automator;

namespace Translytic.Tool.Converter;

internal class AbbyyConverter : IFileConverter
{
    private static readonly ILog Logger = LogManager.GetLogger(typeof(AbbyyConverter));

    private readonly string _fineReaderPath;

    private AbstractFineReaderAutomator? _automator;

    internal AbbyyConverter()
    {
        _fineReaderPath = AppSettings.FineReaderPath;
    }

    public void Convert(ConversionRequest ctx)
    {
        if (!File.Exists(_fineReaderPath)) throw new FileNotFoundException("未找到 FineReader.exe 文件", _fineReaderPath);

        _automator = AutomatorFactory.Create(ctx.TargetFileType, ctx.ExtraConfig.LangCode);

        var automatorCtx = new FineReaderAutomatorContext
        {
            SourceFile = ctx.Source, TargetFile = ctx.Target, FineReaderPath = _fineReaderPath
        };

        try
        {
            _automator.Automate(automatorCtx);

            if (File.Exists(ctx.Target))
            {
                Logger.Info($"转换成功! 输出文件: {ctx.Target}");
                Logger.Info($"文件大小: {new FileInfo(ctx.Target).Length} 字节");
            }
            else
            {
                const string errorMsg = "转换失败，输出文件不存在";
                Logger.Error(errorMsg);
                throw new InvalidOperationException(errorMsg);
            }
        }
        catch (Exception e)
        {
            Logger.Error("转换过程中发生异常", e);
            throw;
        }
        finally
        {
            _automator?.Dispose();
            _automator = null;
        }
    }

    public List<SourceFileType> ListSupportSourceFileTypes()
    {
        return [SourceFileType.Pdf, SourceFileType.Jpg];
    }

    public List<TargetFileType> ListSupportTargetFileTypes()
    {
        return [TargetFileType.Docx, TargetFileType.Txt];
    }
}

internal static class AppSettings
{
    public static string FineReaderPath { get; } = Load();

    private static string Load()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        var json = File.ReadAllText(path);
        var config = JObject.Parse(json);
        return config["FineReader"]?["Path"]?.Value<string>()
               ?? throw new InvalidOperationException("未找到 FineReader:Path 配置");
    }
}