[![中文](https://img.shields.io/badge/语言-中文-red)](README_zh.md)
Please read [TERMS.md](TERMS.md) before using this repository

# MC mod匠 · Mod Integration Downloader

A Windows desktop Minecraft mod browsing and download assistant tool. Local C# .NET Framework backend (HttpListener) + embedded WebView2 loading local HTML frontend; Mod metadata is sourced from the Modrinth public API, while CurseForge, MC Wiki, launchers, etc. are used only as external channel navigation links without proxying their search or file downloads.

## Features

On-demand search via Modrinth public API (keyword + loader / source filtering), popular mod list
Mod version list, MC version and loader compatibility information, jar download to local directory
Locally curated popular static mods and channel navigation (repositories, launchers, forums, Chinese channels, risk warnings)
Chinese-English translation of descriptions (local cache), mod and channel icon fetching
Download directory whitelist: only allows direct file links from the modrinth.com domain

## Scope Limitations

Does not integrate CurseForge API, does not integrate MC Wiki search/download (no authorized key / no public search/download interface)
Does not package, modify, or redistribute mod files; does not bundle Minecraft client
Personal hobby project; mod copyright belongs to original authors and respective repository/project pages

## Tech Stack

C# 5 / .NET Framework 4.x, WinForms + WebView2 (Core / WinForms / Loader)
Backend: HttpListener, JavaScriptSerializer; Frontend: native HTML/CSS/JS (embedded as assembly resource ui.html at compile time)
No third-party NuGet dependencies
Source Code List
File
Description
Main.cs
Local HTTP service, API routing, Modrinth search / version / download proxy, WebView2 main window
Data.cs
Static mod and channel data
ui.html
Frontend page and interactions (embedded into EXE with /resource:ui.html at compile time)
app.manifest
PerMonitorV2 DPI awareness manifest
Build
Requires .NET Framework developer tools (csc, provided with Windows SDK / MSBuild) and WebView2 Runtime; place WebView2 hosting DLLs (Microsoft.Web.WebView2.Core.dll, Microsoft.Web.WebView2.WinForms.dll, WebView2Loader.dll) in the output directory.
csc /target:winexe /platform:x64 /win32manifest:app.manifest /codepage:65001 /optimize+ ^
  /out:MCModChannels.exe ^
  /reference:Microsoft.Web.WebView2.Core.dll ^
  /reference:Microsoft.Web.WebView2.WinForms.dll ^
  /reference:System.Windows.Forms.dll /reference:System.Drawing.dll ^
  /reference:System.Core.dll /reference:System.Web.Extensions.dll ^
  /resource:ui.html Main.cs Data.cs
Distribution directory: EXE + app.png + loading.gif + the 3 WebView2 DLLs mentioned above. After running, mods are downloaded to the user's Downloads\MC mod匠 directory by default.
Acknowledgments & Contact
Modrinth Public API: https://docs.modrinth.com/api/
Support the Developer (AfDian): https://afdian.com/a/mcmodintegrate
Authored by: MC mod匠
