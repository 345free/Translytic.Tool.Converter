using NUnit.Framework;

namespace Translytic.Tool.Converter.Tests;

[TestFixture]
public class ConversionRequestTests
{
    [Test]
    public void Should_Carry_All_Request_Parameters()
    {
        var request = new ConversionRequest
        {
            Source = "input.pdf",
            Target = "output.docx",
            TargetFileType = TargetFileType.Docx,
            ExtraConfig = new ConvertExtraConfig { LangCode = "zh" }
        };

        Assert.That(request.Source, Is.EqualTo("input.pdf"));
        Assert.That(request.Target, Is.EqualTo("output.docx"));
        Assert.That(request.TargetFileType, Is.EqualTo(TargetFileType.Docx));
        Assert.That(request.ExtraConfig.LangCode, Is.EqualTo("zh"));
    }
}