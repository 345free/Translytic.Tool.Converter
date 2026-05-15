# Translytic.Tool.Converter

基于 C# / .NET 8 的命令行文件转换工具，通过 Adobe Acrobat 与 ABBYY FineReader 提供自动化 PDF 转换和 OCR 文字提取。

## 前置要求

- **操作系统**: Windows 10 (1607+) 及以上
- **Adobe Acrobat DC 2022+** (Standard 或 Pro) — PDF 转换必需
- **ABBYY FineReader 16.0** (English UI) — OCR 功能必需

> 确保已安装上述软件并完成许可证激活，再运行本工具。

### 配置 ABBYY FineReader 路径

使用 ABBYY 转换前，需在 `appsettings.json` 中配置 FineReader 可执行文件路径：

```json
{
  "FineReader": {
    "Path": "D:\\Program Files\\ABBYY-FineReader-PDF\\App\\FineReader\\FineReader.exe"
  }
}
```

## 使用方法

### 基本命令格式

```bash
Translytic.Tool.Converter.exe -i <输入文件> -o <输出文件> -t <输出格式> -c <转换器> [-ex <Base64 JSON>]
```

### 命令行选项

| 选项       | 描述                         | 是否必需     |
|----------|----------------------------|----------|
| `-i`     | 输入文件路径                     | 是        |
| `-o`     | 输出文件路径                     | 是        |
| `-t`     | 输出格式 (如 `docx`, `txt`)     | 是        |
| `-c`     | 转换器类型: `acrobat` 或 `abbyy` | 是        |
| `-ex`    | 附加参数 (Base64 编码的 JSON)     | abbyy 必需 |
| `--help` | 显示帮助信息                     | 否        |

### `-ex` 附加参数

`-ex` 接收一个 **Base64 编码的 JSON** 字符串，用于向转换器传递额外配置。

| 转换器       | 是否必需   | 说明          |
|-----------|--------|-------------|
| `acrobat` | 不需要    | —           |
| `abbyy`   | **必需** | 传入 OCR 语言设置 |

例如需要设置识别语言为中文，JSON 为 `{"langCode":"zh"}`，Base64 编码后为：

```
eyJsYW5nQ29kZSI6InpoIn0=
```

> `langCode` 更多可选值请参考项目 `Resource` 目录下的 `lang.json` 文件。

### 使用示例

**PDF 转 Word (通过 Acrobat):**

```bash
Translytic.Tool.Converter.exe -i "D:\docs\document.pdf" -o "D:\docs\document.docx" -t docx -c acrobat
```

**PDF 转 Word (通过 ABBYY OCR，中文识别):**

```bash
Translytic.Tool.Converter.exe -i "D:\docs\scanned.pdf" -o "D:\docs\output.docx" -t docx -c abbyy -ex eyJsYW5nQ29kZSI6InpoIn0=
```

**查看帮助:**

```bash
Translytic.Tool.Converter.exe --help
```

### 构建与发布

```bash
dotnet publish -c Release
```

发布后的可执行文件位于 `bin\Release\net8.0-windows\win-x64\publish\` 目录（单文件发布）。

## 许可证

MIT License
