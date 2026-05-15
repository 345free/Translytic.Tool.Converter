using System.Diagnostics;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using FlaUI.Core.Tools;
using FlaUI.UIA2;
using log4net;

namespace Translytic.Tool.Converter.Automator;

internal abstract class AbstractFineReaderAutomator(string langCode) : IDisposable
{
    protected static readonly ILog Logger = LogManager.GetLogger(typeof(AbstractFineReaderAutomator));

    protected static readonly TimeSpan DefaultTimeOut = AutomationConstants.DefaultTimeOut;
    private readonly AutomationBase _automation = new UIA2Automation();
    private Application? _application;
    protected Window? FineReader;

    public void Dispose()
    {
        Logger.Info("正在关闭 FineReader...");


        try
        {
            _automation?.Dispose();
        }
        catch (Exception ex)
        {
            Logger.Warn("释放 Automation 对象时发生异常", ex);
        }

        try
        {
            _application?.Close();
            _application?.Dispose();
        }
        catch (Exception ex)
        {
            Logger.Warn("关闭应用程序时发生异常", ex);
        }
        finally
        {
            _application = null;
        }

        Logger.Info("FineReader 已关闭");
    }

    /// <summary>
    ///     自动化入口
    /// </summary>
    /// <param name="ctx">自动化参数上下文</param>
    public void Automate(FineReaderAutomatorContext ctx)
    {
        EnsureNoSurvivorFineReader();

        StartFineReader(ctx.FineReaderPath);
        WaitMainWindow();

        OpenTaskWindow();
        OpenSelectDialog(ctx.SourceFile);
        SelectConvertOptions();
        ClickConvert();
        OpenSaveAsDialog(ctx.TargetFile);

        WaitForConversionComplete();
    }

    private static void EnsureNoSurvivorFineReader()
    {
        const string fineReader = "FineReader";
        var result = Retry.WhileEmpty(
            () => Process.GetProcessesByName(fineReader),
            TimeSpan.FromSeconds(2));

        if (!result.Success) return;

        Logger.Warn("检测到 FineReader 进程，那就 Kill 掉它们...");
        result.Result?.ToList().ForEach(process => process.Kill());
    }

    /// <summary>
    ///     打开任务界面 - 转换为 X
    /// </summary>
    protected abstract void OpenTaskWindow();

    private void OpenSelectDialog(string file)
    {
        SelectFile(file);
    }

    /// <summary>
    ///     转换预处理 - 模拟选择配置信息
    /// </summary>
    protected abstract void SelectConvertOptions();

    protected void SelectMoreOptions(string moreOptsId)
    {
        var moreOptionsHandler = new MoreOptionsHandler(FineReader!)
        {
            LangCode = langCode, AutomationId = moreOptsId
        };
        moreOptionsHandler.Handle();
    }


    /// <summary>
    ///     点击转换为 X
    /// </summary>
    protected abstract void ClickConvert();


    private void OpenSaveAsDialog(string file)
    {
        var fileDialog = SelectFile(file);

        if (fileDialog != null) ProcessMaybeConfirmDialog(fileDialog);
    }

    /// <summary>
    ///     保存时可能出现覆盖弹出框
    /// </summary>
    /// <param name="saveDialog"></param>
    private static void ProcessMaybeConfirmDialog(Window saveDialog)
    {
        var confirmDialogResult = Retry.WhileNull(
            () => saveDialog.FindFirstDescendant(cf =>
                cf.ByControlType(ControlType.Window).And(cf.ByClassName("#32770"))),
            TimeSpan.FromSeconds(1));

        if (!confirmDialogResult.Success) return;

        Logger.Info("监测到覆盖操作，直接覆盖");
        var confirmDialog = confirmDialogResult.Result!;
        var confirmButton = confirmDialog
            .FindFirstDescendant(cf => cf.ByControlType(ControlType.Button)
                .And(cf.ByAutomationId(AutomationConstants.ConfirmDialogOkButton)))
            ?.AsButton();
        confirmButton?.Click();
    }

    private void WaitForConversionComplete()
    {
        Logger.Info("正在等待转换完成...");
        var result = Retry.WhileNull(
            () => FineReader!.FindFirstDescendant(cf =>
                cf.ByControlType(ControlType.Window).And(cf.ByName("Conversion").Or(cf.ByName("转换中"))))?.AsWindow(),
            DefaultTimeOut
        );
        if (!result.Success) throw new TimeoutException("未监测到转换窗口");

        var conversionWindow = result.Result;
        Logger.Info("检测到转换窗口");
        var completedResult = Retry.WhileTrue(
            () => IsCompleted(conversionWindow!), TimeSpan.FromMinutes(15), TimeSpan.FromSeconds(1));

        if (!completedResult.Success)
            Logger.Warn("转换窗口 15 分钟还未关闭，需要手动干预");
        else
            Logger.Info("转换窗口已关闭，转换完成");
    }

    private static bool IsCompleted(Window conversionWindow)
    {
        // 阻塞性弹框，需要点关闭按钮
        var closeButton = conversionWindow
            .FindFirstDescendant(cf => cf.ByName("Close").And(cf.ByAutomationId("2657")))?.AsButton();
        if (closeButton == null) return conversionWindow.IsAvailable;

        Logger.Info("转换异常，出现警告窗口，模拟点击关闭");
        closeButton.Click();
        Logger.Info("已关闭转换窗口");
        return conversionWindow.IsAvailable;
    }

    /// <summary>
    ///     启动 FineReader 16 应用程序
    /// </summary>
    /// <param name="fineReaderPath">FineReader 16 可执行文件路径</param>
    private void StartFineReader(string fineReaderPath)
    {
        if (!File.Exists(fineReaderPath)) throw new FileNotFoundException("FineReader 路径不存在");

        Logger.Info("正在启动 FineReader 16...");
        _application = Application.Launch(fineReaderPath);
        Thread.Sleep(TimeSpan.FromSeconds(5));
        Logger.Info("FineReader 16 启动成功");
    }


    /// <summary>
    ///     获取 FineReader 主窗口
    /// </summary>
    private void WaitMainWindow()
    {
        Logger.Info("正在获取主窗口...");
        var result = Retry.WhileNull(() => _application!.GetMainWindow(_automation), DefaultTimeOut);

        if (!result.Success) throw new TimeoutException("无法获取 FineReader 主窗口");

        FineReader = result.Result!;
        FineReader.Focus();
        Logger.Info("成功获取主窗口");
        CloseDialog();
    }

    private void CloseDialog()
    {
        Logger.Info("主界面弹框检测中");
        var result = Retry.WhileNull(
            () => FineReader!.FindAllDescendants(cf =>
                cf.ByControlType(ControlType.Window).And(cf.ByClassName("#32770"))),
            TimeSpan.FromSeconds(2)
        );
        var elements = result.Result;
        if (!result.Success || elements == null || !elements.Any())
        {
            Logger.Info("主界面启动后未检测到任何弹框");
            return;
        }

        foreach (var element in elements) element?.AsWindow().Close();

        Logger.Info($"主界面启动后检测到 {elements.Length} 个弹框，均已关闭");
    }

    private Window SelectFile(string file)
    {
        Logger.Info("正在选择文件...");
        // 文件选择对话框 ClassName = "#32770"
        var result = Retry.WhileNull(
            () => FineReader!
                .FindFirstDescendant(cf => cf.ByControlType(ControlType.Window).And(cf.ByClassName("#32770")))
                ?.AsWindow(),
            DefaultTimeOut);

        if (!result.Success) throw new TimeoutException("未找到文件选择对话框");

        var fileDialog = result.Result!;

        CancelOpenDocOption(fileDialog);
        SetFlePath(fileDialog, file);

        // 查找并点击打开按钮
        var openButton = fileDialog
            .FindFirstDescendant(cf => cf.ByControlType(ControlType.Button)
                .And(cf.ByAutomationId(AutomationConstants.OpenFileDialogOpenButton)))
            ?.AsButton();

        openButton?.Click();
        Logger.Info("成功选择文件");

        return fileDialog;
    }

    private static void SetFlePath(Window fileDialog, string file)
    {
        var fileNameComboBox = fileDialog
            .FindFirstDescendant(cf => cf.ByControlType(ControlType.ComboBox))
            ?.AsComboBox();

        if (fileNameComboBox == null) throw new TimeoutException("未找到文件选择框");

        fileNameComboBox.EditableText = file;
    }

    private static void CancelOpenDocOption(Window saveDialog)
    {
        var openDocCheckbox = saveDialog
            .FindFirstDescendant(cf => cf.ByControlType(ControlType.CheckBox)
                .And(cf.ByAutomationId(AutomationConstants.OpenDocOptionCheckBox))
                .And(cf.ByClassName("AppControlHost")))
            ?.AsCheckBox();

        if (openDocCheckbox != null) openDocCheckbox.IsChecked = false;
    }
}