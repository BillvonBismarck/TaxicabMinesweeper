# TaxicabMinesweeper / 灯蛾公主 · 蜂窝蜜藏

本分支（`deng-e-gongzhu`）在原有 Unity 工程（`Assets/`、`Packages/`、`ProjectSettings/`）之外，收录了两份与「灯蛾公主」相关的内容：

1. **`蜂窝蜜藏thetreasureofthebeehive/`** —— 《蜂窝蜜藏 The Treasure of the Beehive》Godot 4 工程（主项目，素材来自灯蛾公主）
2. **`灯蛾公主/`** —— 「灯蛾公主」素材 / Unity 工程副本（来源：`D:\素材\game\灯蛾公主`）

`master` 分支保持原样，本分支未改动 `master` 上的任何内容。

---

## 一、蜂窝蜜藏 The Treasure of the Beehive（Godot 工程）

| 项目 | 说明 |
| --- | --- |
| 引擎 | Godot 4.6（GL Compatibility） |
| 分辨率 | 384 × 192，像素风，`stretch/mode = viewport`，`aspect = keep_height` |
| 主场景 | `Cells.tscn` |
| 工程文件 | `蜂窝蜜藏thetreasureofthebeehive/project.godot` |
| 脚本语言 | GDScript |

### 目录结构

```
蜂窝蜜藏thetreasureofthebeehive/
├── project.godot            # Godot 工程配置（名称、分辨率、自动加载等）
├── export_presets.cfg       # 导出预设
├── Cells.tscn               # 主场景
├── addons/
│   └── GodotPrivacyPlugin/  # 隐私合规导出插件（含 Android .aar）
├── Assets/
│   ├── Sprites/             # 灯蛾公主立绘、UI 框、背景、地块等美术素材
│   │   ├── 公主2024/        # 2024 版公主立绘（common / confused / happy / sad / vigilant）
│   │   ├── 公主2025/        # 2025 版公主立绘（0 ~ 4）
│   │   ├── Cellsprite/      # 六边形、地块、扫雷素材、方框
│   │   └── 背景/            # 迷宫/树影/方块等各种背景
│   ├── zpix像素字体.ttf      # 像素字体
│   ├── 守候【伴奏】.wav       # BGM
│   └── 导入素材工作室.png
├── Classes/
│   ├── Assistant/           # 对话助手：对话组 / 图片资源、Princess 相关 .tres 数据
│   ├── Shapes/              # 14square.tres 形状数据
│   ├── DirectionsDisplayer.gd/.tscn  # 方向提示显示
│   └── shop_window.gd/.tscn # 商店窗口
├── Rooms/
│   └── room0ZERO/           # 主房间：basic_room、assitant、cell、square_grid 及沙盒场景
├── System_managers/         # Global_Signal（自动加载）、room_manager、screen_manager、file_manager
├── .trae/rules/mode.md      # 编辑器助手规则
├── prrrrrrimaryyy.txt       # 开发笔记 / 文本记录
├── .editorconfig / .gitattributes / .gitignore
```

### 如何打开

1. 安装 **Godot 4.6**（标准版即可，工程使用 GDScript）。
2. 在 Godot 项目管理器中「导入」`蜂窝蜜藏thetreasureofthebeehive/project.godot`。
3. 首次打开时编辑器会自动重新生成 `.godot/` 缓存与素材导入（该目录体积约 20 MB，未纳入版本管理）。

### 内容要点

- **玩法**：基于六边形/方形网格的扫雷类玩法（`Rooms/room0ZERO/square_grid.gd`、`cell.gd`），主界面与对话由「灯蛾公主」角色助手 `Classes/Assistant/` 负责，配套商店窗口 `shop_window`。
- **全局信号**：`Global_Signal.gd` 在 `project.godot` 的 `[autoload]` 中注册为 `GlobalSignal`。
- **房间/界面管理**：`room_manager`、`screen_manager`、`file_manager` 三个系统管理器各自带场景。
- **导出插件**：`addons/GodotPrivacyPlugin` 用于 Android 导出的隐私合规配置。

### 未纳入版本管理的文件（属于缓存/大包，可本地重新生成或另行获取）

- `.godot/` —— Godot 导入缓存（已在工程自带 `.gitignore` 中忽略）
- `Assets/世界上最凑合着用的素材包.zip` —— 素材压缩包（被根目录 `.gitignore` 的 `*.zip` 规则忽略）
- `Rooms/room0ZERO/*.tmp` —— 编辑器临时文件

---

## 二、灯蛾公主（素材与 Unity 工程副本）

来源：`D:\素材\game\灯蛾公主`，移动端横板扫雷游戏《灯蛾公主》（**MothPrince**）的素材与 Unity 工程目录。

### 目录结构

```
灯蛾公主/
├── Animation/               # 动画控制器与动画片段（Easy.controller 等）
├── Music and Sound/         # BGM、音效（1号/2号/3号、罗斯特练习曲、Silence death 等）
├── Prefabs/                 # 主菜单、设置、排行榜、统计、Tile 等预制体
├── Scenes/ · Scenes 1/      # 游戏场景
├── Scripts/                 # C# 脚本（GameManager、Tile、MothQueen* 对话与事件、排行榜、成就等）
├── TextMesh Pro/            # TMP 字体、材质、着色器、示例资源（含 zpix 字体）
├── 灯蛾公主素材包/           # 原始美术素材（公主 2024/2025 立绘、主页/玩法页/地块/窗口/背景/输赢素材等）
├── Chinese.txt              # 中文字符集（TMP 字体用）
├── ButtonPopUpAnimator.controller
└── *.meta / *.controller
```

### 说明

- 仓库根目录原有的 `Assets/` 是同一款游戏（`ProjectSettings.asset` 中 `productName: MothPrince`，公司 `PostTogenashi`）整理后的 Unity 工程；本目录是 `D:\素材\game\灯蛾公主` 的完整副本，额外保留了 `灯蛾公主素材包/` 里的 26 张原始素材图。
- 目录内的 `.zip`（`灯蛾公主素材包.zip`）因根目录 `.gitignore` 的 `*.zip` 规则未纳入。

---

## 三、分支与提交记录

| 分支 | 说明 |
| --- | --- |
| `master` | 原始 Unity 工程（未改动） |
| `legacy-0.4` | 原始分支（未改动） |
| `deng-e-gongzhu` | 本分支：新增 `灯蛾公主/`（素材）与 `蜂窝蜜藏thetreasureofthebeehive/`（Godot 工程）及本 README |

> 大体积二进制（wav、png、ttf、aar）直接以文件形式提交，克隆后即可在 Godot 4.6 中打开工程。
