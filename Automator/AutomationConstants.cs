namespace Translytic.Tool.Converter.Automator;

/// <summary>
///     FineReader UI 自动化元素的 AutomationId 常量
///     集中管理所有 UI 元素标识符，便于维护和版本升级
/// </summary>
internal static class AutomationConstants
{
    public static readonly TimeSpan DefaultTimeOut = TimeSpan.FromSeconds(10);


    #region 通用元素

    /// <summary>
    ///     文件对话框中的打开按钮
    /// </summary>
    public const string OpenFileDialogOpenButton = "1";

    /// <summary>
    ///     确认对话框中的确认按钮
    /// </summary>
    public const string ConfirmDialogOkButton = "6";

    /// <summary>
    ///     打开文档选项复选框
    /// </summary>
    public const string OpenDocOptionCheckBox = "ControlHost";

    #endregion

    #region PDF 转 Word 相关

    /// <summary>
    ///     转换为 Word 主按钮
    /// </summary>
    public const string ConvertToWordButton = "3629";

    /// <summary>
    ///     PDF 转 Word 的更多选项按钮
    /// </summary>
    public const string Pdf2WordMoreOptionsButton = "3599";

    /// <summary>
    ///     PDF 转 Word 的转换按钮
    /// </summary>
    public const string Pdf2WordConvertButton = "3600";

    #endregion

    #region 图片转文本相关

    /// <summary>
    ///     转换为其他格式按钮
    /// </summary>
    public const string ConvertToOtherFormatsButton = "3631";

    /// <summary>
    ///     输出格式下拉框
    /// </summary>
    public const string OutputFormatComboBox = "3615";

    /// <summary>
    ///     图片转文本的更多选项按钮
    /// </summary>
    public const string Img2TxtMoreOptionsButton = "3618";

    /// <summary>
    ///     图片转文本的转换按钮
    /// </summary>
    public const string Img2TxtConvertButton = "3619";

    #endregion

    #region 更多选项对话框相关

    /// <summary>
    ///     语言选项卡按钮
    /// </summary>
    public const string LanguageTabButton = "50463";

    /// <summary>
    ///     Options 窗口的 OK 按钮
    /// </summary>
    public const string OptionsDialogOkButton = "1";

    /// <summary>
    ///     用户指定语言单选按钮
    /// </summary>
    public const string SpecifyLanguageRadioButton = "2904";

    /// <summary>
    ///     清空语言按钮
    /// </summary>
    public const string ClearLanguagesButton = "2913";

    /// <summary>
    ///     语言输入框
    /// </summary>
    public const string LanguageInputEdit = "2900";

    #endregion
}