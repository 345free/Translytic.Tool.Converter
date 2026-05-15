using Newtonsoft.Json;

namespace Translytic.Tool.Converter.Automator;

/// <summary>
///     语言仓库接口，用于获取 OCR 语言配置
/// </summary>
public interface ILangRepository
{
    /// <summary>
    ///     根据语言代码获取对应的语言列表
    /// </summary>
    /// <param name="langCode">语言代码</param>
    /// <returns>语言列表</returns>
    List<string> GetLang(string langCode);
}

/// <summary>
///     语言仓库实现，从 JSON 文件加载语言配置
/// </summary>
public class JsonLangRepository : ILangRepository
{
    private readonly IDictionary<string, List<string>> _langs;

    /// <summary>
    ///     默认构造函数，使用默认路径加载语言配置
    /// </summary>
    public JsonLangRepository() : this($"{AppContext.BaseDirectory}/Resources/lang.json")
    {
    }

    /// <summary>
    ///     带参数的构造函数，用于测试或自定义路径
    /// </summary>
    /// <param name="langPath">语言配置文件路径</param>
    public JsonLangRepository(string langPath)
    {
        _langs = LoadLangs(langPath);
    }

    /// <summary>
    ///     根据语言代码获取对应的语言列表
    /// </summary>
    /// <param name="langCode">语言代码</param>
    /// <returns>语言列表，未找到则返回默认值</returns>
    public List<string> GetLang(string langCode)
    {
        return _langs.TryGetValue(langCode, out var langList)
            ? langList
            :
            [
                "Chinese Simplified",
                "Chinese Simplified and English"
            ];
    }

    /// <summary>
    ///     加载语言配置
    /// </summary>
    /// <param name="langPath">语言配置文件路径</param>
    /// <returns>语言字典</returns>
    private static IDictionary<string, List<string>> LoadLangs(string langPath)
    {
        if (!File.Exists(langPath)) throw new FileNotFoundException("语言配置文件不存在", langPath);

        var text = File.ReadAllText(langPath);
        return JsonConvert.DeserializeObject<IDictionary<string, List<string>>>(text)!;
    }
}