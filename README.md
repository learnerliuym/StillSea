# 静海 · StillSea

**《静海》1.4 共生海域** 是一款 Unity 3D 单人海洋生存游戏。你从一条 1.65 米的幼鲨开始，在七片相连的海域捕食、躲避天敌，寻找四座信标。每局有 20 级技能可分配，体型最大可成长到 9 米。

[在线试玩](https://learnerliuym.github.io/StillSea/) · [下载 Windows 版](https://github.com/learnerliuym/StillSea/releases/download/v1.4.0/StillSea-1.4-Windows.zip) · [下载 macOS 版](https://github.com/learnerliuym/StillSea/releases/download/v1.4.0/StillSea-1.4-macOS.zip) · [完整操作说明](./试玩说明.txt) · [查看海图](./Docs/Chart.png)

![共生海域中的六种新生物](Docs/Wildlife.jpg)

## 开始游戏

三个版本都使用键盘和鼠标，无需安装 Unity。建议切换到英文输入法，先按 W 游向鱼群，靠近后按住空格捕食。

- **网页**　用电脑浏览器打开[试玩页](https://learnerliuym.github.io/StillSea/)，点击「开始潜游」。首次加载约需下载 90 MB，建议开启硬件加速。切出窗口后可按 P 继续。
- **Windows 64 位**　完整解压下载包，保留同目录下的所有文件，双击 `StillSea.exe`。
- **macOS 12 及以上**　解压后将 `StillSea.app` 拖入「应用程序」，双击打开。通用包包含 Apple 芯片和 Intel 两种架构，尚未经 Apple 公证和 Mac 实机测试。若系统提示无法验证开发者，可直接选网页版。

| 操作 | 按键 |
|---|---|
| 前后移动、左右转向 | W / S、A / D |
| 上浮、下潜 | ↑ / ↓ |
| 捕食、冲刺 | 空格或鼠标左键、左 Shift + W |
| 环视、缩放 | 按住鼠标右键拖动、滚轮 |
| 海图、选择信标 | G、1–4 |
| 技能面板、加点 | Tab、1–6 |
| 静音、暂停、重开 | M、P 或 Esc、长按 R |

第一次出海可以先在白沙湾捕食小鱼。按 G，再按 1 前往绯红珊瑚礁，观察黑鳍礁鲨追逐神仙鱼。前往 3 号信标时，放慢速度，听听外海深处的回声。

![外海的虎鲸](Docs/Orca.png)

## 海洋生态

小丑鱼栖息在白沙湾，灯笼鱼出现在深沟和裂谷。黑鳍礁鲨守卫珊瑚礁，虎鲨巡游沉船湾，野生大白鲨在外海追逐金枪鱼。食物链会随游戏进程运转，远处海域采用简化模拟。虎鲸会抢食，暂时不会直接伤害玩家。

## 在 Unity 中运行

1. 下载或克隆源码，在 Unity Hub 中添加包含 `Assets`、`Packages` 和 `ProjectSettings` 的项目根目录。
2. 使用 Unity **6000.7.1f1** 打开工程，等待首次资源导入完成。
3. 打开 [Biosphere.unity](Assets/Biosphere/Biosphere.unity)，按播放并点击 Game 窗口。

当前版本的捕食决策位于 [FoodWeb.cs](Assets/Biosphere/FoodWeb.cs)，鱼群分布位于 [Hunting.cs](Assets/Biosphere/Hunting.cs)，成长数值位于 [OceanGrowth.cs](Assets/Biosphere/OceanGrowth.cs)。旧版目录包含共用模型、材质和音效。

## 构建其他平台

在 Unity Hub 为对应编辑器添加 Web Build Support 或 Mac Build Support (Mono)。在项目根目录调用 Unity 编辑器并传入下表中的参数。构建完成后，用 Python 3 运行打包命令，成品位于 `Builds/Packages`。

| 目标 | Unity 启动参数 | 打包命令 |
|---|---|---|
| 网页 | `-batchmode -quit -projectPath . -buildTarget WebGL -executeMethod PlatformBuild.Web` | `python Distribution/package.py web` |
| macOS | `-batchmode -quit -projectPath . -buildTarget StandaloneOSX -executeMethod PlatformBuild.Mac` | `python Distribution/package.py mac` |

将 `Play` 目录用作静态网站根目录，通过 HTTP 或 HTTPS 访问。Mac 压缩包保留程序执行权限。已有的 Windows 构建方法为 `OceanWorkshop.Package`。

## 素材说明

中文界面使用 [Noto Sans SC](https://github.com/google/fonts/tree/main/ofl/notosanssc) 的字形子集 StillSeaHUD，遵循 [SIL Open Font License 1.1](Assets/Biosphere/OFL.txt)。新增界面文字时需补充对应字形。

主角基于 Grab3D 的 Great White Shark 改造，原模型制作使用了 AI 辅助。部分鱼类模型和纹理来自 Mint。来源与许可见[素材清单](Assets/Fathom/Credits.txt)和 [Grab3D 原始说明](Assets/Whitewater/Grab3D-License.txt)。第三方许可仅适用于相应素材。
