# 静海 · StillSea

**《静海》1.4 共生海域** 是一款 Unity 3D 单人海洋生存游戏。你从一条 1.65 米的幼鲨开始，在七片相连的海域捕食、躲避天敌，寻找四座信标。每局有 20 级技能可分配，体型最大可成长到 9 米。

[下载 Windows 试玩版](https://github.com/learnerliuym/StillSea/releases/download/v1.4.0/StillSea-1.4-Windows.zip) · [完整操作说明](./试玩说明.txt) · [查看海图](./Docs/Chart.png)

![共生海域中的六种新生物](Docs/Wildlife.jpg)

## 开始游戏

在 Windows 64 位系统上完整解压 `StillSea-1.4-Windows.zip`，保留同目录下的所有文件，双击 `StillSea.exe`。无需安装 Unity。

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

## 素材说明

主角基于 Grab3D 的 Great White Shark 改造，原模型制作使用了 AI 辅助。部分鱼类模型和纹理来自 Mint。来源与许可见[素材清单](Assets/Fathom/Credits.txt)和 [Grab3D 原始说明](Assets/Whitewater/Grab3D-License.txt)。第三方许可仅适用于相应素材。
