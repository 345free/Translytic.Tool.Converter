using FlaUI.Core.AutomationElements;
using FlaUI.Core.Tools;

namespace Translytic.Tool.Converter.Automator;

internal class FineReaderPdf2WordAutomator(string langCode) : AbstractFineReaderAutomator(langCode)
{
    protected override void OpenTaskWindow()
    {
        Logger.Info("正在查找转换为 Word 按钮...");

        var result = Retry.WhileNull(
            () => FineReader!.FindFirstDescendant(cf => cf.ByAutomationId(AutomationConstants.ConvertToWordButton))
                ?.AsButton(),
            DefaultTimeOut);

        if (!result.Success) throw new TimeoutException("无法找到转换为 Word 按钮");

        var convertButton = result.Result!;
        convertButton.Click();
        Logger.Info("成功点击转换为 Word 按钮");
    }

    protected override void SelectConvertOptions()
    {
        SelectMoreOptions(AutomationConstants.Pdf2WordMoreOptionsButton);
    }

    protected override void ClickConvert()
    {
        Logger.Info("查找转换为 Word 按钮");
        var result = Retry.WhileNull(
            () => FineReader!.FindFirstDescendant(cf => cf.ByAutomationId(AutomationConstants.Pdf2WordConvertButton))
                ?.AsButton(),
            DefaultTimeOut);

        if (!result.Success) throw new Exception($"未找到转换按钮 (AutomationId={AutomationConstants.Pdf2WordConvertButton})");

        var convertButton = result.Result!;
        convertButton.Click();
        Logger.Info("点击转换为 Word 按钮");
    }
}