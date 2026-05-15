using System.Diagnostics.CodeAnalysis;
using System.Text;
using log4net;
using McMaster.Extensions.CommandLineUtils;
using Newtonsoft.Json;
using static System.String;

namespace Translytic.Tool.Converter;

[SuppressMessage("ReSharper", "UnassignedGetOnlyAutoProperty")]
[SuppressMessage("ReSharper", "ClassNeverInstantiated.Global")]
internal class Runner
{
    private static readonly ILog Logger = LogManager.GetLogger(typeof(Runner));

    [Option(ShortName = "i", Description = "输入文件")]
    public string Input { get; } = null!;

    [Option(ShortName = "o", Description = "输出文件")]
    public string Output { get; } = null!;

    [Option(ShortName = "c", Description = "支持的转换器")]
    [AllowedValues("acrobat", "solid", "aspose", "abbyy", IgnoreCase = true)]
    public ConverterType Converter { get; }

    [Option(ShortName = "t", Description = "转换后文件类型")]
    [AllowedValues("docx", "pptx", "txt", IgnoreCase = true)]
    public TargetFileType FileType { get; }

    [Option(ShortName = "ex", Description = "附加配置数据")]
    public string Extras { get; } = null!;

    public void OnExecute()
    {
        if (IsNullOrEmpty(Input) || IsNullOrEmpty(Output))
        {
            Logger.Error(">> 输入或输出文件不能为空！");
            return;
        }

        var extraConfig = new ConvertExtraConfig { LangCode = "zh" };
        if (!IsNullOrEmpty(Extras))
        {
            var base64 = Convert.FromBase64String(Extras);
            extraConfig = JsonConvert.DeserializeObject<ConvertExtraConfig>(Encoding.UTF8.GetString(base64))!;
        }

        Assertions.IsExists(Input);

        // ensure output directory
        var outDir = Path.GetDirectoryName(Output);
        if (!Directory.Exists(outDir))
            if (outDir != null)
                Directory.CreateDirectory(outDir);

        var opts = new ConversionRequest
        {
            TargetFileType = FileType, Source = Input, Target = Output, ExtraConfig = extraConfig
        };

        var converter = FileConverterFactory.Create(Converter);
        // 验证类型支持
        converter.Convert(opts);
    }
}