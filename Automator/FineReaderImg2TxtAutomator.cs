using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using FlaUI.Core.Tools;

namespace Translytic.Tool.Converter.Automator;

internal class FineReaderImg2TxtAutomator(string langCode) : AbstractFineReaderAutomator(langCode)
{
    private static readonly IDictionary<string, int> OutFormatItems = new Dictionary<string, int> { { "TXT", 6 } };

    protected override void OpenTaskWindow()
    {
        Logger.Info("正在查找转换为其他格式按钮...");

        var result = Retry.WhileNull(
            () => FineReader!
                .FindFirstDescendant(cf => cf.ByAutomationId(AutomationConstants.ConvertToOtherFormatsButton))
                ?.AsButton(),
            DefaultTimeOut);

        if (!result.Success) throw new TimeoutException("无法找到转换为其他格式按钮");

        var convertButton = result.Result!;
        convertButton.Click();
        Logger.Info("成功点击转换为其他格式按钮");
    }

    protected override void SelectConvertOptions()
    {
        SelectOutputFormat();
        SelectMoreOptions(AutomationConstants.Img2TxtMoreOptionsButton);
    }

    /// <summary>
    ///     选择输出格式
    /// </summary>
    /// <exception cref="TimeoutException"></exception>
    private void SelectOutputFormat()
    {
        Logger.Info("图片转换为 TXT 开始配置");
        var formatComboBoxResult = Retry.WhileNull(
            () => FineReader!.FindFirstDescendant(cf => cf.ByAutomationId(AutomationConstants.OutputFormatComboBox))
                ?.AsComboBox(),
            DefaultTimeOut);
        if (!formatComboBoxResult.Success) throw new TimeoutException("没有找到选择输出格式下拉框");

        var formatComboBox = formatComboBoxResult.Result!;
        formatComboBox.Expand();
        var formats = formatComboBox.FindAllDescendants(cf => cf.ByControlType(ControlType.ListItem));
        // 输出格式为 TXT
        formats[OutFormatItems["TXT"]].Click();
        formatComboBox.Collapse();
        Logger.Info("图片转换为 TXT 配置完成");
    }

    protected override void ClickConvert()
    {
        Logger.Info("查找转换为 X 格式按钮");
        var result = Retry.WhileNull(
            () => FineReader!.FindFirstDescendant(cf => cf.ByAutomationId(AutomationConstants.Img2TxtConvertButton))
                ?.AsButton(),
            DefaultTimeOut);

        if (!result.Success) throw new Exception($"未找到转换按钮 (AutomationId={AutomationConstants.Img2TxtConvertButton})");

        var convertButton = result.Result!;
        convertButton.WaitUntilClickable();
        convertButton.Click();
        Logger.Info("点击转换为 X 格式按钮");
    }
}