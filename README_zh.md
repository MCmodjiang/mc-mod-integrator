[![English](https://img.shields.io/badge/lang-English-blue)](README.md)
在使用本仓库前请阅读[软件许可条款](TERMS.md)

# MC mod匠 · Mod整合下载器

Windows 桌面 Minecraft Mod 浏览与下载辅助工具。本地 C# .NET Framework 后端（HttpListener）+ 内嵌 WebView2 加载本地 HTML 前端；Mod 元数据来自 Modrinth 公开 API，CurseForge、MC 百科、启动器等仅作为渠道外链导航，不代理其搜索或文件下载。

## 功能

- Modrinth 公开接口按需搜索（关键词 + 加载器 / 来源筛选）、热门 Mod 列表
- Mod 版本列表、MC 版本与加载器兼容信息、jar 下载到本地目录
- 本地收录的热门静态 Mod 与渠道导航（仓库、启动器、论坛、中文渠道、风险提示）
- 简介中英互译（本地缓存）、Mod 与渠道图标抓取
- 下载目录白名单：仅允许 `modrinth.com` 域名的文件直链

## 边界说明

- 不接入 CurseForge API，不接入 MC 百科搜索下载（无授权 Key / 无公开搜索下载接口）
- 不打包、不修改、不二次分发 Mod 文件；不内置 Minecraft 客户端
- 个人爱好者项目，Mod 版权归原作者与对应仓库项目页所有

## 技术栈

- C# 5 / .NET Framework 4.x，WinForms + WebView2（Core / WinForms / Loader）
- 后端：HttpListener、JavaScriptSerializer；前端：原生 HTML/CSS/JS（编译时内嵌为程序集资源 `ui.html`）
- 无第三方 NuGet 依赖

## 源码清单

| 文件 | 说明 |
|---|---|
| `Main.cs` | 本地 HTTP 服务、API 路由、Modrinth 搜索 / 版本 / 下载代理、WebView2 主窗口 |
| `Data.cs` | 静态 Mod 与渠道数据 |
| `ui.html` | 前端页面与交互（编译时以 `/resource:ui.html` 嵌入 EXE） |
| `app.manifest` | PerMonitorV2 DPI 感知清单 |

## 构建

需要 .NET Framework 开发者工具（`csc`，随 Windows SDK / MSBuild 提供）和 WebView2 Runtime；WebView2 托管 DLL（`Microsoft.Web.WebView2.Core.dll`、`Microsoft.Web.WebView2.WinForms.dll`、`WebView2Loader.dll`）放在输出目录。

```bat
csc /target:winexe /platform:x64 /win32manifest:app.manifest /codepage:65001 /optimize+ ^
  /out:MCModChannels.exe ^
  /reference:Microsoft.Web.WebView2.Core.dll ^
  /reference:Microsoft.Web.WebView2.WinForms.dll ^
  /reference:System.Windows.Forms.dll /reference:System.Drawing.dll ^
  /reference:System.Core.dll /reference:System.Web.Extensions.dll ^
  /resource:ui.html Main.cs Data.cs
```

分发目录：EXE + `app.png` + `loading.gif` + 上述 3 个 WebView2 DLL。运行后 Mod 默认下载到用户 `Downloads\MC mod匠` 目录。

## 致谢与联系

- Modrinth 公开 API：https://docs.modrinth.com/api/
- 支持开发者（爱发电）：https://afdian.com/a/mcmodintegrate

署名：MC mod匠
