# Translytic Tool Converter

一个文档格式转换工具，通过封装第三方转换引擎（Adobe Acrobat、ABBYY FineReader）实现自动化的文件格式转换，支持 OCR 识别。

## Language

**Converter（转换器）**:
封装了将文件从一种格式转为另一种格式的能力。每个 Converter 声明自己支持的源文件类型和目标文件类型。
_Avoid_: 转换引擎、转换服务

**ConverterType（转换器类型）**:
可扩展的转换引擎种类标识，用于选择具体的 Converter 实现。当前有 Acrobat 和 Abbyy 两种。
_Avoid_: 引擎类型、转换器名称

**FileType（文件类型）**:
文档格式的统一概念（如 Pdf、Jpg、Docx、Txt、Pptx）。具体哪些类型可作为源或目标由各 Converter 自己声明。
_Avoid_: 文件格式、格式类型

**ConversionRequest（转换请求）**:
一次转换的完整意图描述，包含源文件路径、目标文件路径、目标文件类型和额外配置。
_Avoid_: 转换上下文、ConverterContext、转换参数

**ExtraConfig（额外配置）**:
转换请求的附加参数容器，当前包含 OCR 识别语言。不同 Converter 可能有不同的额外参数需求。
_Avoid_: 扩展配置、附加选项

**OCR Language（OCR 识别语言）**:
告诉 OCR 引擎待识别文字的语言，以提高识别准确率。使用 ISO 语言代码（如 zh、en、ja）。
_Avoid_: 文档语言、语言代码、LangCode

## Relationships

- 一个 **ConversionRequest** 引用一个 **FileType** 作为目标格式
- 一个 **ConversionRequest** 包含一个 **ExtraConfig**，其中携带 **OCR Language**
- 一个 **ConverterType** 标识一种 **Converter** 实现
- 每个 **Converter** 声明自己支持哪些 **FileType** 作为源和目标

## Example dialogue

> **Dev:** "用户指定 ConverterType 为 Abbyy，源文件是 JPG，目标是 TXT——这个 **ConversionRequest** 有效吗？"
> **Domain expert:** "有效。Abbyy **Converter** 支持从 JPG 转到 TXT，但 Acrobat **Converter** 不支持。具体哪些路径可用取决于
**Converter** 的能力声明。"

> **Dev:** "如果用户没有指定 **OCR Language**，默认是什么？"
> **Domain expert:** "默认使用简体中文（zh）。这在 LangRepository 中配置。"

## Flagged ambiguities

- "ConverterContext" 是代码中的原始命名，已确认为 **ConversionRequest**——前者暗示"运行时上下文"，后者更准确地描述"
  转换意图"。
- "LangCode" 是代码中的原始命名，已确认为 **OCR Language**——强调它的领域含义是 OCR 识别语言，而非一般的文档语言。
