using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using FlaUI.Core.Tools;
using log4net;

namespace Translytic.Tool.Converter.Automator;

/// <summary>
///     处理 FineReader "更多选项" 对话框的自动化操作
///     在 Options 窗口的语言选项卡中配置 OCR 语言
/// </summary>
public class MoreOptionsHandler
{
    private static readonly ILog Logger = LogManager.GetLogger(typeof(MoreOptionsHandler));
    private readonly Window _fineReader;
    private readonly ILangRepository _langRepository;

    /// <summary>
    ///     构造函数，使用默认的 LangRepository
    /// </summary>
    public MoreOptionsHandler(Window fineReader) : this(fineReader, new JsonLangRepository())
    {
    }

    /// <summary>
    ///     构造函数，支持依赖注入
    /// </summary>
    /// <param name="fineReader">FineReader 主窗口</param>
    /// <param name="langRepository">语言仓库</param>
    public MoreOptionsHandler(Window fineReader, ILangRepository langRepository)
    {
        _fineReader = fineReader;
        _langRepository = langRepository;
    }

    public string AutomationId { get; set; } = null!;

    public string LangCode { get; set; } = null!;

    /// <summary>
    ///     执行完整的"更多选项"处理流程
    /// </summary>
    /// <returns>是否成功处理</returns>
    public void Handle()
    {
        if (!ClickMoreOptionsButton()) return;

        var optionWindow = WaitForOptionsWindow();
        if (optionWindow == null) return;

        // 切换到语言选项卡并配置语言
        SelectLanguageTabAndConfigure(optionWindow);
    }

    /// <summary>
    ///     点击"更多选项"按钮
    /// </summary>
    /// <returns>是否成功点击</returns>
    private bool ClickMoreOptionsButton()
    {
        var moreOptsButton = Retry.WhileNull(
            () => _fineReader
                .FindFirstDescendant(cf => cf.ByAutomationId(AutomationId))?.AsButton(),
            AutomationConstants.DefaultTimeOut);
        if (!moreOptsButton.Success)
        {
            Logger.Error($"未找到 [更多选项] 按钮 (AutomationId={AutomationId})，自动化可能失败");
            return false;
        }

        moreOptsButton.Result!.Click();
        Logger.Info("已点击 [更多选项] 按钮，等待 Options 窗口弹出");
        return true;
    }

    /// <summary>
    ///     等待 Options 窗口出现
    /// </summary>
    /// <returns>Options 窗口，未找到返回 null</returns>
    private Window WaitForOptionsWindow()
    {
        Logger.Info("等待 Options 窗口弹出...");
        var optionWindowResult = Retry.WhileNull(
            () => _fineReader
                .FindFirstDescendant(cf => cf.ByName("Options").And(cf.ByControlType(ControlType.Window)))
                ?.AsWindow(),
            AutomationConstants.DefaultTimeOut);

        if (!optionWindowResult.Success)
        {
            Logger.Error("等待 Options 窗口超时，自动化可能失败");
            return null!;
        }

        Logger.Info("成功找到 Options 窗口");
        return optionWindowResult.Result!;
    }

    /// <summary>
    ///     切换到语言选项卡并配置 OCR 语言
    /// </summary>
    /// <param name="optionWindow">Options 窗口</param>
    private void SelectLanguageTabAndConfigure(Window optionWindow)
    {
        Logger.Info("正在查找语言选项卡...");
        var languageButton = Retry.WhileNull(
            () => optionWindow.FindFirstDescendant(cf => cf.ByAutomationId(AutomationConstants.LanguageTabButton))
                ?.AsButton(),
            AutomationConstants.DefaultTimeOut
        );

        if (!languageButton.Success)
        {
            Logger.Error("未找到语言选项卡按钮，无法配置 OCR 语言");
            return;
        }

        Logger.Info("找到语言选项按钮");
        languageButton.Result!.Click();
        Thread.Sleep(500);
        // 在语言选项卡中配置 OCR 语言
        ConfigureOcrLanguages(optionWindow);
    }

    /// <summary>
    ///     在 Options 窗口的语言选项卡中配置 OCR 语言
    /// </summary>
    /// <param name="optionWindow">Options 窗口</param>
    private void ConfigureOcrLanguages(Window optionWindow)
    {
        Logger.Info("开始配置 OCR 语言");
        SpecifyDefaultLanguages(optionWindow);

        // 点击 OK 关闭语言编辑器
        var okButton = optionWindow
            .FindFirstDescendant(cf => cf.ByAutomationId(AutomationConstants.OptionsDialogOkButton))?.AsButton();
        okButton?.Click();
        Logger.Info("已配置 OCR 语言并关闭语言编辑器");
    }

    /// <summary>
    ///     在语言编辑器中指定默认语言
    /// </summary>
    private void SpecifyDefaultLanguages(Window optionWindow)
    {
        // 选择"用户指定"单选按钮
        var specifyOcrRadioButton = optionWindow
            .FindFirstDescendant(cf => cf.ByAutomationId(AutomationConstants.SpecifyLanguageRadioButton))
            ?.AsRadioButton();
        if (specifyOcrRadioButton != null) specifyOcrRadioButton.IsChecked = true;

        // 清空之前选择的语言
        var clearButton = optionWindow
            .FindFirstDescendant(cf => cf.ByAutomationId(AutomationConstants.ClearLanguagesButton))?.AsButton();
        if (clearButton != null)
        {
            clearButton.Click();
            Logger.Info("清空之前选择的语言");
        }

        // 设置语言
        var langEdit = optionWindow
            .FindFirstDescendant(cf => cf.ByAutomationId(AutomationConstants.LanguageInputEdit)
                .And(cf.ByControlType(ControlType.Edit)))
            ?.AsTextBox();

        if (langEdit == null)
        {
            Logger.Error("未找到语言输入框，无法设置 OCR 语言");
            return;
        }

        langEdit.WaitUntilEnabled();
        var languages = _langRepository.GetLang(LangCode);
        langEdit.Text = string.Join(";", languages);
        Logger.Info($"LangCode {LangCode} 选择的语言为 {langEdit.Text}");
    }
}