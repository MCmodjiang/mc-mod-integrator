[![English](https://img.shields.io/badge/lang-English-blue)](README.md)

# MC mod匠 · Mod整合下载器

版本：**1.0.0**

Windows 桌面 Minecraft Mod 浏览与下载辅助工具。本地 C# .NET Framework 4.8 后端使用 `HttpListener`，内嵌 WebView2 加载本地 HTML/CSS/JavaScript 前端。

## 功能

- 通过 Modrinth 公开 API 按关键词、加载器和来源搜索 Mod，浏览热门 Modrinth Mod。
- 显示 Mod 版本列表、Minecraft 版本与加载器兼容信息，并可把 JAR 文件下载到本地目录。
- 读取 [`MCmodjiang/curseforge-get-mods`](https://github.com/MCmodjiang/curseforge-get-mods) 发布到公开 GitHub Release 的 CurseForge 快照索引。客户端不调用 CurseForge API，也不内置 CurseForge API Key。
- 在写入本地缓存前校验 CurseForge manifest、索引大小、SHA-256、条目数量和必要字段。
- CurseForge 快照缓存位于 `%LocalAppData%\MC mod匠\curseforge\`；Release 无法访问时继续使用上一次成功加载的本地缓存。
- 保留 Mod 作者、名称、简介、加载器、支持版本、下载量和来源渠道信息。
- 记录 CurseForge 快照中的 Mod 图标和截图 URL；客户端不镜像图片二进制文件。
- 当存在可下载文件地址时，支持把公开 Modrinth 和 CurseForge CDN 文件地址改写到 MCIM 镜像；元数据请求仍走原来的官方地址或快照源。
- 提供本地收录的 Mod 渠道导航、风险提示、简介翻译缓存和 Mod/渠道图标抓取。
- 启动后检查本项目 GitHub Release 更新；下载并暂存通过校验的更新包，当前进程退出后替换程序文件。

## 当前限制

- 1.0.0 尚未实现 CurseForge 站内搜索、CurseForge 版本列表和直接 CurseForge JAR 下载；当前 CurseForge 内容来自预先生成的 Release 快照。
- 客户端不保存、不内置 CurseForge API Key。如果后续 CurseForge API 访问需要 Key，应由服务端代理保管，不能打包进公开客户端。
- 项目不捆绑或修改 Minecraft，不重新打包或二次分发 Mod 文件。Mod 版权归原作者及其官方项目页面所有。

## 技术栈

- C# / .NET Framework 4.8、WinForms、WebView2
- 后端：`HttpListener`、`JavaScriptSerializer`
- 前端：原生 HTML/CSS/JavaScript，编译时内嵌为 `ui.html` 资源
- NuGet 依赖：`Microsoft.Web.WebView2`
- CurseForge 索引生成脚本：`curseforge-get-mods` 仓库中的 Python 脚本

## 编译

安装带 Windows 桌面支持的 .NET SDK 后运行：

```bash
dotnet build -c Release
```

目标框架为 `net48 / x64`。运行机器需要安装 WebView2 Runtime。

## 运行文件

Windows 分发包包含：

- `MCModChannels.exe`
- `MCModChannels.exe.config`
- NuGet 还原的 WebView2 运行时和托管 DLL
- `app.png`
- `loading.gif`

用户数据位于 `%LocalAppData%\MC mod匠\`。更新暂存目录为 `%LocalAppData%\MC mod匠\update\`；文件替换时会保留安装目录下的 `mods_dir.txt`。

## 项目结构

- `McModJiang/Server.cs`：本地 HTTP 服务、路由、Modrinth 元数据与下载、CurseForge 快照处理、下载与安全校验
- `McModJiang/ModMatcher.cs`：Modrinth/CurseForge 重复项匹配和结果合并
- `McModJiang/CurseForgeReleaseClient.cs`：CurseForge 快照校验和本地缓存
- `McModJiang/AppUpdater.cs`：GitHub Release 更新检查、下载暂存和文件替换
- `McModJiang/Data.cs`：收录渠道和静态 Mod 条目
- `tools/obfuscation/`：可选的编译后 ConfuserEx 配置

## 致谢

- Modrinth 公开 API：https://docs.modrinth.com/api/
- MCIM 镜像：https://mod.mcimirror.top
- CurseForge 快照生成器：https://github.com/MCmodjiang/curseforge-get-mods

## 联系

- 支持开发者（爱发电）：https://afdian.com/a/mcmodintegrate
- 邮箱：mcmodjiang@outlook.com

署名：MC mod匠
