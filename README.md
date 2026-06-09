# iFly Voice Hotkey - 讯飞语音输入热键转换工具

让科大讯飞输入法的语音输入快捷键从 F6（键盘顶部功能键）变为 **右Ctrl**（键盘右下角），按起来更方便。

## 功能

| 操作 | 效果 |
|------|------|
| 按住右Ctrl不放 | → 模拟按住F6 → 开始语音录入 |
| 松开右Ctrl | → 模拟松开F6 → 停止语音录入 |
| 右Ctrl + C/V/X/Z | → 正常复制/粘贴/剪切，不影响组合键 |

## 使用前准备

1. 安装 [科大讯飞输入法](https://srf.xunfei.cn/)
2. 在讯飞输入法设置中，将语音输入快捷键设为 **F6**
3. 下载本程序，运行 `voice-hotkey.exe`

## 文件说明

- `voice-hotkey.exe` + `voice-hotkey.dll` — 主程序（直接运行）
- `voice-hotkey.runtimeconfig.json` — 运行时配置
- `voice-hotkey.deps.json` — 依赖清单
- `Program.cs` + `voice-hotkey.csproj` — C# 完整源代码
- `使用说明书.md` — 详细使用文档
- `wx-article/` — 微信公众号文章（HTML）

## 下载

从 [Releases](https://github.com/arthurqwang/iFly-voice-hotkey/releases) 页面下载最新版压缩包，解压运行即可。

## 技术栈

- C# / .NET 8.0 / Win32 API
- SendInput + keybd_event 双保险注入
- 300ms 锁定防抖机制

## 构建

```bash
dotnet build -c Release
```

## 许可证

MIT
