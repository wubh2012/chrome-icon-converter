# Chrome 图标转换器

> 一个 Windows 桌面小工具，把任意图片一键转换为 Chrome 插件所需的多尺寸图标。

![主界面](docs/screenshot-main.png)

## ✨ 功能特性

- 🖼️ **拖拽上传** — 支持拖拽或选择图片（PNG / JPG / BMP / GIF / TIFF）
- 📐 **多尺寸输出** — 默认 16×16、48×48、128×128、256×256 四个 Chrome 标准尺寸
- 🎛️ **尺寸自定义** — 任意添加 8–512 之间的尺寸，勾选控制要生成哪些
- 🎨 **格式可选** — PNG（透明）/ JPG / BMP / ICO 四种输出格式
- 👀 **实时预览** — 棋盘格背景直观显示透明区域，切换格式即时刷新
- ⚡ **批量处理** — 多文件异步转换，带进度条，可随时取消
- 💾 **配置持久化** — 自定义尺寸和勾选状态自动保存，下次启动恢复
- 🖥️ **高 DPI 适配** — PerMonitorV2，高分屏清晰不模糊

![预览效果](docs/screenshot-preview.png)

## 📦 下载使用

### 方式一：直接下载可执行文件

前往 [Releases](../../releases) 页面，下载最新版 `ChromeIconConverter.exe`，双击运行即可。

> 系统要求：Windows 10 / 11（自带 .NET Framework 4.8 运行时，无需额外安装）

### 方式二：自行编译

```bash
git clone https://github.com/<your-username>/chrome-icon-converter.git
cd chrome-icon-converter/ChromeIconConverter
dotnet build -c Release
```

编译产物位于 `bin/Release/net48/ChromeIconConverter.exe`。

## 🚀 使用说明

1. **添加图片** — 拖拽图片到顶部虚线框区域，或点击「选择图片」按钮
2. **选择尺寸** — 在「输出尺寸」区域勾选要生成的尺寸，可输入数字添加自定义尺寸
3. **选择格式** — PNG（推荐，保留透明）/ JPG / BMP / ICO
4. **选择输出目录** — 默认桌面下的 `ChromeIcons` 文件夹
5. **开始转换** — 点击「开始转换」按钮，等待完成提示

![自定义尺寸与格式](docs/screenshot-custom.png)

### 输出文件命名

```
{原文件名}_{宽}x{高}.{扩展名}

示例：
  logo_16x16.png
  logo_48x48.png
  logo_128x128.png
  logo_256x256.png
```

![输出结果](docs/screenshot-output.png)

## 🏗️ 技术栈

| 项目 | 说明 |
|------|------|
| 框架 | .NET Framework 4.8 + WinForms |
| 构建工具 | `dotnet build` / Visual Studio 2022 |
| 项目风格 | SDK 风格 csproj |
| 持久化 | System.Text.Json（保存用户配置） |
| DPI 感知 | PerMonitorV2（通过 app.manifest 声明） |

## 📁 项目结构

```
ChromeIconConverter/
├── ChromeIconConverter.csproj   # 项目文件
├── app.manifest                 # DPI 感知 + 兼容性声明
├── Program.cs                   # 入口
├── MainForm.cs / .Designer.cs   # 主窗体
├── Core/
│   ├── IconSizes.cs             # 标准尺寸常量
│   ├── SizesConfig.cs           # 尺寸集合管理 + JSON 持久化
│   ├── ImageProcessor.cs        # 高质量缩放（HighQualityBicubic）
│   ├── BatchProcessor.cs        # 异步批量处理
│   ├── OutputFormat.cs          # 格式枚举 + 保存适配
│   └── OutputNaming.cs          # 文件命名规则
└── UI/
    ├── ModernTheme.cs           # 配色 + Flat 样式
    ├── DragDropZone.cs          # 拖拽上传区
    ├── SizeChip.cs              # 尺寸标签控件
    └── PreviewBox.cs            # 预览框（棋盘格/白底）
```

## 🔧 核心实现要点

### 高质量缩放

使用 GDI+ 的 `HighQualityBicubic` 插值模式，等比缩放居中绘制，保证图标不变形：

```csharp
g.InterpolationMode  = InterpolationMode.HighQualityBicubic;
g.SmoothingMode      = SmoothingMode.HighQuality;
g.PixelOffsetMode    = PixelOffsetMode.HighQuality;
g.CompositingQuality = CompositingQuality.HighQuality;
```

### 透明背景处理

- **PNG / ICO**：`Format32bppArgb` + `Clear(Transparent)`，保留源图 alpha 通道
- **JPG / BMP**：`Format24bppRgb` + `Clear(White)`，透明区域填充白色

### 异步批量处理

```csharp
await Task.Run(() => {
    foreach (var file in files) {
        ct.ThrowIfCancellationRequested();
        ProcessOneFile(file, outputDir, selectedSizes, format);
        progress.Report((++done, total, file));
    }
}, ct);
```

## 📋 Chrome 插件图标说明

Chrome 扩展的 `manifest.json` 中通常这样引用图标：

```json
{
  "icons": {
    "16": "icon_16x16.png",
    "48": "icon_48x48.png",
    "128": "icon_128x128.png"
  }
}
```

本工具默认生成的 4 个尺寸覆盖了 Chrome 插件的所有标准要求，256×256 是可选的高清尺寸。

## 🤝 贡献

欢迎提 Issue 和 PR。

## 📄 License

MIT License
