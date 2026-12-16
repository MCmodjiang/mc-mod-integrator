using System;
namespace McModJiang
{
    public static class Data
    {
        public static readonly object[][] Channels = new object[][]
        {
            new object[] { "repo", "CurseForge", "https://www.curseforge.com/minecraft/mods", "全球最大的 MC Mod / 整合包仓库，数量与更新速度第一，覆盖 Forge、Fabric、NeoForge、Quilt。", "网页可直接下 jar；也有官方桌面 App。免费版够用，Premium 订阅仅去广告与附加功能，不影响下载 Mod。", "Forge · Fabric · NeoForge · Quilt · 整合包", false },
            new object[] { "repo", "CurseForge App", "https://www.curseforge.com/download/app", "CurseForge 官方桌面客户端，自动匹配版本、管理依赖与 Mod 安装、一键导入整合包。", "安装 Mod 最省心的方式之一；登录后可同步订阅列表。", "桌面客户端 · 依赖管理", false },
            new object[] { "repo", "Modrinth", "https://modrinth.com/mods", "开源导向的 Mod 平台，无付费墙、开放 API，页面干净，Fabric / NeoForge 生态更新很快。", "同时托管 Datapack、Shader、Resource Pack、整合包；很多新 Mod 先上 Modrinth。", "Forge · Fabric · NeoForge · Quilt · 开源", false },
            new object[] { "repo", "Modrinth App", "https://modrinth.com/app", "Modrinth 官方启动器客户端，内置 Mod / 整合包浏览、版本与依赖自动匹配。", "基于独立启动器管理实例，不影响原版启动器。", "桌面客户端 · 启动器 · 依赖管理", false },
            new object[] { "repo", "Planet Minecraft", "https://www.planetminecraft.com/mods/", "老牌社区站，Mod、Resource Pack、地图、皮肤混排；社区投稿制，需自行甄别质量。", "页面广告较多；Mod 常跳转到作者主页或外部链接，注意最终落点是否为正规仓库。", "社区投稿 · 资源包 · 地图", false },
            new object[] { "repo", "ModDB", "https://www.moddb.com/games/minecraft", "综合游戏 Mod 库，MC 分区数量远少于 CurseForge / Modrinth，但有部分独家老 Mod。", "以历史 Mod、独立项目为主，下载前看发布日期与评分。", "老牌站点 · 少量独家", false },
            new object[] { "repo", "GameBanana", "https://gamebanana.com/games", "游戏 Mod 社区，站内搜索 Minecraft 可找到部分材质、武器类与玩法 Mod。", "MC 内容占比小；站内含其他游戏资源，注意筛选分类。", "社区投稿", false },
            new object[] { "repo", "Nexus Mods", "https://www.nexusmods.com/minecraft", "知名综合 Mod 站，MC 分区内容很少，主要是个别贴图与工具类 Mod。", "未注册 / 免费档有下载限速；不要把它当作找 MC Mod 的首选。", "少量内容", false },
            new object[] { "launcher", "Prism Launcher", "https://prismlauncher.org", "开源第三方启动器，可直接从 Modrinth 与 CurseForge 浏览、安装 Mod 与整合包，按实例隔离依赖。", "推荐给多人 / 多版本并存的玩家；不提供盗版启动逻辑，需正版账号登录。", "启动器 · Modrinth · CurseForge · 实例隔离", false },
            new object[] { "launcher", "ATLauncher", "https://atlauncher.com", "整合包启动器，内置 Mod 搜索、版本与依赖校验，适合从零拼装整合包。", "Mod 源仍指向 CurseForge / Modrinth 等正规仓库。", "启动器 · 整合包 · 依赖校验", false },
            new object[] { "launcher", "GDLauncher", "https://gdlauncher.com", "轻量化第三方启动器，聚合 CurseForge 与 Modrinth 的 Mod、整合包与资源下载。", "界面偏现代；下载源与上游仓库一致。", "启动器 · Modrinth · CurseForge", false },
            new object[] { "launcher", "Technic Launcher", "https://www.technicpack.net", "老牌整合包平台，大量经典老牌整合包与其中的 Mod 在此分发。", "部分内容年代较早，注意确认兼容的 MC 版本。", "整合包 · 老牌", false },
            new object[] { "launcher", "FTB (Feed The Beast)", "https://www.feed-the-beast.com", "知名整合包团队官网，FTB 自家整合包及相关 Mod 在此发布；FTB App 可管理实例。", "FTB 自家 Mod 多为开源，也可在 CurseForge / Modrinth 找到对应页面。", "整合包 · 团队官方", false },
            new object[] { "launcher", "HMCL（Hello Minecraft! Launcher）", "https://github.com/HMCL-dev/HMCL", "中文开源启动器，内置 Mod / 整合包 / 资源下载入口，对接 Modrinth 等正规源，支持多实例。", "仓库页提供下载与更新说明；请从 GitHub 官方 Release 获取，避免第三方修改版。", "启动器 · 中文 · Modrinth", false },
            new object[] { "launcher", "PCL2（Plain Craft Launcher 2）", "https://github.com/Hex-Dragon/PCL2", "中文常用启动器，内置 Mod、整合包、光影等下载与版本管理，界面贴近原版。", "官方发布渠道为作者 GitHub 与爱发电主页；下载器内的 Mod 源同样来自正规上游。", "启动器 · 中文 · 资源管理", false },
            new object[] { "forum", "Minecraft Forum（存档论坛）", "https://www.minecraftforum.net/forums/mapping-and-modding-java-edition/minecraft-mods", "历史最久的 MC 官方论坛 Mod 分区，现存大量老 Mod 发布帖与教程，附件与外链以历史为准。", "论坛活跃度已很低，下载链接可能失效；新版 Mod 优先看 CurseForge / Modrinth。", "论坛 · 老 Mod · 教程", false },
            new object[] { "forum", "r/feedthebeast", "https://www.reddit.com/r/feedthebeast/", "最大的英文模组玩家社区，以整合包、Mod 推荐与问题排查为主；Mod 本体仍跳转到正规仓库下载。", "只做发现与口碑参考，不要从帖子附件或网盘直链直接下未知 jar。", "Reddit · 推荐 · 整合包", false },
            new object[] { "forum", "r/moddedminecraft", "https://www.reddit.com/r/moddedminecraft/", "模组玩法与 Mod 讨论社区，新 Mod 曝光、版本兼容问题讨论集中地。", "同上：下载落点必须是仓库 / GitHub Release / 作者授权页。", "Reddit · 讨论 · 兼容问题", false },
            new object[] { "cn", "MC 百科（mcmod.cn）", "https://www.mcmod.cn", "中文 Mod 资料站，收录 Mod 介绍、前置依赖、版本关系与教程；下载按钮一般跳转到作者在 CurseForge / Modrinth / GitHub 的官方页面。", "适合查这个 Mod 要什么前置、支持哪些版本；不要把百科本身当成直链下载站。", "中文 · 百科 · 依赖查询 · 版本对照", false },
            new object[] { "cn", "MCBBS 我的世界论坛", "https://www.mcbbs.net", "中文老牌玩家社区，Mod 发布、汉化、教程与资源分区；部分国内作者在此首发或提供汉化补丁。", "注意区分原 Mod 与汉化补丁；汉化补丁通常需要配合原版 jar 使用。", "中文 · 论坛 · 汉化", false },
            new object[] { "cn", "B 站 / 视频作者简介与 QQ 群", "https://www.bilibili.com", "国内 Mod 作者常通过视频简介、置顶评论、粉丝群公告发布自制或汉化 Mod，附带安装说明。", "仅接受视频 / 群公告里作者本人给出的链接；网盘文件名核对作者名与版本，群内陌生人私发的文件先问清来源。", "中文 · 作者社群 · 汉化", false },
            new object[] { "extra", "Modrinth · Datapack", "https://modrinth.com/datapacks", "数据包：不改 jar、不装加载器，丢进世界文件夹即可运行；与 Mod 是不同品类。", "适合不想装 Forge / Fabric 又想加玩法的玩家。", "数据包 · 原版机制", false },
            new object[] { "extra", "Vanilla Tweaks", "https://vanillatweaks.net", "知名原版数据包 / 资源包合集，可勾选生成定制 zip，纯原版可用。", "不提供 jar Mod；按网站指引放入对应文件夹。", "数据包 · 资源包 · 原版", false },
            new object[] { "extra", "Modrinth · Shader", "https://modrinth.com/shaders", "光影包（配合 Iris / OptiFine 使用），属于渲染资源，不是玩法 Mod。", "", "光影 · Shader", false },
            new object[] { "extra", "CurseForge · Shader Packs", "https://www.curseforge.com/minecraft/shaders", "CurseForge 光影包分区，BSL、Complementary 等常见光影在此分发。", "", "光影 · Shader", false },
            new object[] { "extra", "Modrinth · Resource Pack", "https://modrinth.com/resourcepacks", "材质 / 资源包分区，改贴图、UI 与音效，不改变游戏逻辑。", "", "资源包 · 材质", false },
            new object[] { "extra", "CurseForge · Texture Packs", "https://www.curseforge.com/minecraft/texture-packs", "CurseForge 材质包分区，与 Mod 分开发布、分开安装。", "", "资源包 · 材质", false },
            new object[] { "extra", "OptiFine", "https://optifine.net", "优化与光影本体 Mod（官网免费下载，捐赠可选）；与 Fabric / NeoForge 组合时通常要配合 Iris 等兼容方案。", "OptiFine 官网只在 optifine.net 及其镜像域名；其他站挂的 OptiFine Mod 多为仿冒。", "优化 · 光影前置 · 本体 Mod", false },
            new object[] { "extra", "SpigotMC Resources（服务端插件，非 Mod）", "https://www.spigotmc.org/resources/", "服务端插件（Bukkit / Spigot / Paper），装在服务端 plugins 文件夹，客户端无需安装；与 jar Mod 不通用。", "如果你玩的是单机客户端 Mod，本站内容不适用。", "服务端插件 · 非 Mod", false },
            new object[] { "risk", "9Minecraft、5Minecraft 等第三方镜像站", "", "常见如 9minecraft.net、5minecraft.net 及各类 Minecraft Mods Download 聚合站。", "风险：重新打包 jar、捆绑广告 / 下载器、夹带修改或恶意脚本、版本与更新滞后。即便标着 Free 也不要用；回到 CurseForge、Modrinth 或 GitHub Release 找同一作者的官方页面。", "不推荐 · 捆绑 · 风险", false },
            new object[] { "risk", "Mod 合集 / 破解整合网盘站与下载器", "", "搜索引擎里号称一键装几十个 Mod、要求先装专用下载器 / 登录器的站点。", "风险：下载器可能夹带推广与挖矿类程序，Mod 版本不明、依赖缺失，且常搬运付费或禁转内容。Mod 与整合包请从启动器正规源安装。", "不推荐 · 下载器 · 风险", false }
        };
        public static readonly object[][] StaticMods = new object[][]
        {
            new object[] { "Just Enough Items (JEI)", "mezz", "物品与合成表查看器，悬停查看配方与用途，模组必备辅助。", "Forge / Fabric", "1.12.2 – 1.21.x", "https://www.curseforge.com/minecraft/mc-mods/jei", "CurseForge" },
            new object[] { "Sodium", "jellysquid3", "现代化渲染优化，大幅提升 FPS 与帧生成稳定性，Fabric 性能基石。", "Fabric", "1.16.5 – 1.21.x", "https://modrinth.com/mod/sodium", "Modrinth" },
            new object[] { "Lithium", "jellysquid3", "物理、AI 与游戏规则计算优化，显著降低服务器与单机卡顿。", "Fabric", "1.16.5 – 1.21.x", "https://modrinth.com/mod/lithium", "Modrinth" },
            new object[] { "Iris Shaders", "coderbot", "为 Fabric 提供光影着色器支持，兼容 Sodium 与主流光影包。", "Fabric", "1.16.5 – 1.21.x", "https://modrinth.com/mod/iris", "Modrinth" },
            new object[] { "OptiFine", "sp614x", "高清修复：帧率优化、动态光影、平滑光照与高清材质包支持。", "通用", "1.7.10 – 1.21.x", "https://optifine.net", "官方" },
            new object[] { "Xaero's Minimap", "Xaero", "小地图：地形探索、实体高亮、路径点与洞穴地图，多加载器可用。", "Forge / Fabric / Quilt", "1.12.2 – 1.21.x", "https://modrinth.com/mod/xaeros-minimap", "Modrinth" },
            new object[] { "JourneyMap", "techbrew", "全屏与小地图实时地图，记录地形、生物群系、怪物与路径点。", "Forge / Fabric", "1.12.2 – 1.21.x", "https://modrinth.com/mod/journeymap", "Modrinth" },
            new object[] { "Roughly Enough Items", "shedaniel", "物品列表与配方查看，Fabric 生态主流的 JEI 替代品。", "Fabric / Forge", "1.18.2 – 1.21.x", "https://modrinth.com/mod/rei", "Modrinth" },
            new object[] { "Jade", "snownee", "实体与方块信息提示，显示血量、产出与用途，轻量美观。", "Forge / Fabric", "1.16.5 – 1.21.x", "https://modrinth.com/mod/jade", "Modrinth" },
            new object[] { "Moonlight Lib", "MehVahdJukaar", "大量模组共用的前置库，提供配置、资源与通用工具接口。", "Forge / Fabric", "1.16.5 – 1.21.x", "https://modrinth.com/mod/moonlight", "Modrinth" },
            new object[] { "Curios", "TheIllusiveC4", "饰品与插槽 API，饰品类模组的通用前置。", "Forge / Fabric", "1.12.2 – 1.21.x", "https://www.curseforge.com/minecraft/mc-mods/curios", "CurseForge" },
            new object[] { "Create", "simibubi", "机械动力：齿轮、传送带、风力与装配生产线，自动化建造模组。", "Forge / Fabric", "1.18.2 – 1.21.x", "https://modrinth.com/mod/create", "Modrinth" },
            new object[] { "Farmer's Delight", "vectorwing", "农夫乐事：作物、烹饪锅、餐盘与丰富食物系统。", "Forge / Fabric", "1.16.5 – 1.21.x", "https://modrinth.com/mod/farmers-delight", "Modrinth" },
            new object[] { "Patchouli", "Vazkii", "书籍与文档模组前置，用于制作可翻页的引导书与百科。", "Forge / Fabric", "1.16.5 – 1.21.x", "https://modrinth.com/mod/patchouli", "Modrinth" },
            new object[] { "Supplementaries", "MehVahdJukaar", "装饰与实用方块补充：收纳、照明、家具与机关。", "Forge / Fabric", "1.18.2 – 1.21.x", "https://modrinth.com/mod/supplementaries", "Modrinth" },
            new object[] { "Applied Energistics 2", "AlgorithmX2", "应用能源 2：以 ME 网络与数字存储为核心的自动化物流模组。", "Forge", "1.12.2 – 1.21.x", "https://modrinth.com/mod/ae2", "Modrinth" },
            new object[] { "Botania", "Vazkii", "植物魔法：以花朵、魔力与符文为主题的科技魔法模组。", "Forge", "1.12.2 – 1.20.1", "https://modrinth.com/mod/botania", "Modrinth" },
            new object[] { "Tinkers' Construct", "SlimeKnights", "匠魂：工具与武器部件铸造、附魔升级与材料属性系统。", "Forge", "1.12.2 – 1.18.2", "https://modrinth.com/mod/tinkers-construct", "Modrinth" },
            new object[] { "EntityCulling", "tr7zw", "剔除视线外实体的渲染计算，减少实体密集场景掉帧。", "Fabric / Forge", "1.16.5 – 1.21.x", "https://modrinth.com/mod/entityculling", "Modrinth" },
            new object[] { "FastFurnace", "shadows", "冶炼逻辑优化，减少熔炉与燃料相关的服务器卡顿。", "Forge", "1.12.2 – 1.20.1", "https://www.curseforge.com/minecraft/mc-mods/fastfurnace", "CurseForge" }
        };
    }
}
