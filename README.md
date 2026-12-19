[![中文](https://img.shields.io/badge/语言-中文-red)](README_zh.md)

# MC mod匠 · Mod Integration Downloader

Version: **1.0.0**

A Windows desktop Minecraft mod browsing and download assistant. The local C# .NET Framework 4.8 backend uses `HttpListener`, and the embedded WebView2 control loads a local HTML/CSS/JavaScript frontend.

## Features

- Search Modrinth through its public API by keyword, loader and source; browse popular Modrinth mods.
- Show Mod version lists, Minecraft version and loader compatibility, and download JAR files to a local directory.
- Read the CurseForge snapshot published by [`MCmodjiang/curseforge-get-mods`](https://github.com/MCmodjiang/curseforge-get-mods) from a public GitHub Release. This snapshot is an index only; the client does not call the CurseForge API and does not bundle a CurseForge API key.
- Validate the CurseForge manifest, index size, SHA-256 checksum, entry count and required fields before writing the local cache.
- Cache the CurseForge snapshot under `%LocalAppData%\MC mod匠\curseforge\`; reuse the last successful cache when the release cannot be reached.
- Keep Mod author, name, description, loader, supported versions, download count and source channel information.
- Record Mod icon and screenshot URLs from the CurseForge snapshot; image binaries are not mirrored by this client.
- Rewrite supported public Modrinth and CurseForge CDN file addresses through the MCIM mirror when a download URL is available; metadata requests remain on their original official or snapshot source.
- Provide local curated Mod channel navigation, risk warnings, description translation cache and Mod/channel icon fetching.
- Check this project's GitHub Release for updates after startup; download and stage a verified update package, then replace the program files after the current process exits.

## Current Limitations

- CurseForge in-app search, CurseForge version lists and direct CurseForge JAR download are not implemented in 1.0.0. The current CurseForge view uses the prebuilt release snapshot.
- The client does not store or embed any CurseForge API key. If future CurseForge API access requires a key, it should be handled by a server-side proxy rather than packaged into the public client.
- The project does not bundle or modify Minecraft, and does not repackage or redistribute Mod files. Mod copyright belongs to the original authors and their official project pages.

## Technical Stack

- C# / .NET Framework 4.8, WinForms, WebView2
- Backend: `HttpListener`, `JavaScriptSerializer`
- Frontend: native HTML/CSS/JavaScript embedded as the compiled `ui.html` resource
- NuGet dependency: `Microsoft.Web.WebView2`
- Upstream CurseForge index generator: Python scripts in `curseforge-get-mods`

## Build

Install the .NET SDK with Windows desktop support, then run:

```bash
dotnet build -c Release
```

The target is `net48 / x64`. The WebView2 Runtime must be installed on the running machine.

## Runtime Files

A Windows distribution contains:

- `MCModChannels.exe`
- `MCModChannels.exe.config`
- WebView2 runtime and hosting DLLs restored by NuGet
- `app.png`
- `loading.gif`

User data is stored under `%LocalAppData%\MC mod匠\`. The update staging directory is `%LocalAppData%\MC mod匠\update\`; `mods_dir.txt` in the installation directory is preserved during file replacement.

## Project Structure

- `McModJiang/Server.cs`: local HTTP service, routing, Modrinth metadata and download, CurseForge snapshot handling, download and safety checks
- `McModJiang/ModMatcher.cs`: Modrinth/CurseForge duplicate matching and result merging
- `McModJiang/CurseForgeReleaseClient.cs`: CurseForge snapshot validation and local cache
- `McModJiang/AppUpdater.cs`: GitHub Release update check, download staging and file replacement
- `McModJiang/Data.cs`: curated channels and static Mod entries
- `tools/obfuscation/`: optional post-build ConfuserEx configuration

## Acknowledgments

- Modrinth Public API: https://docs.modrinth.com/api/
- MCIM mirror: https://mod.mcimirror.top
- CurseForge snapshot generator: https://github.com/MCmodjiang/curseforge-get-mods

## Contact

- Support the developer on AfDian: https://afdian.com/a/mcmodintegrate
- Email: mcmodjiang@outlook.com

Authored by MC mod匠
