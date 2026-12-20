# Shinjuku West · 西新宿 / 决战后

当前入口：geoscene.cmd 选 9 或桌面 software-shortcuts → dev-tools → shinjuku-west。源场景 unity/Assets/survey/west.unity。详情、操作、素材和署名见 [说明](tools/west.md)。隐藏静音构建与回归统一使用 tools/west-build.ps1，只复测用 tools/west-check.ps1。只保留当前运行版；下方是已归档的旧版记录，提及的历史运行包、快捷方式和旧菜单已停用，勿用于测试。

## 云同步与跨机游玩（GitHub + Releases）

本仓库采用**源码与大二进制资产分离**的标准工作流（无 Git LFS 流量限制）：

- **在另一台 Windows 电脑直接游玩（无需安装 Unity）**：
  1. 前往本仓库的 **GitHub Releases**，下载最新的 `shinjuku-west-<tag>-win64.zip`；
  2. 解压后双击目录里的 `shinjuku-west.exe` 即可直接启动（已内置默认 D3D11 与 1600×900 窗口模式）。
- **在另一台开发机恢复完整 Unity 工程**：
  ```powershell
  git clone https://github.com/Yuning-Wu/geoscene.git
  cd geoscene
  .\tools\sync-assets.ps1
  ```
  `sync-assets.ps1` 会自动从最新 Release 下载大二进制资产包（`west.asset`、贴图、音频等）并校验 SHA-256，`.meta` 文件由 Git 同步以保持 Unity GUID 一致。构建路径可通过环境变量 `GEO_DATA` 和 `GEO_UNITY` 覆盖，不再绑定 `D:` 盘。
- **发布新版本到云端**：
  ```powershell
  .\tools\publish-release.ps1 -Tag v0.1.0
  ```
  自动打包干净的 Windows 可玩版、开发者大资产包与 `SHA256SUMS.txt`，并上传至 GitHub Releases。

# Shinjuku Walk · 新宿街面

## 开发静音
本机开发不得外放声音。Unity 编辑器批处理使用 -batchmode -noaudio；回归测试只使用从静音补丁后的源码重建的程序，后台隐藏窗口，加 -silent -noaudio 和 -walktest 或 -dueltest。测试启动前禁止在别人的桌面上反复弹窗或播放声音；不改 Windows 主音量。源码中 Awake 在创建任何声源前将 AudioListener.volume 设为 0，编辑器、批处理及测试模式都不允许 M 打开声音。独立交互版自行按 M 可切换游戏内部声音，不会更改系统混音器。静音补丁前已打包的版本不识别 -silent；不要直接拿旧包回归。


**旧版**：桌面 software-shortcuts → dev-tools → shinjuku-walk。独立运行版 D:/data/geoscene/exports/shinjuku-walk/shinjuku-walk.exe。旧的 shinjuku（城市测绘版）、after-rain（霓虹对战版）保留在各自目录，不是当前入口。

- 单击锁定鼠标，Esc 释放，再按退出。也可按住右键转向。WASD 行走，Shift 跑，C 下蹲，空格跳，T 日光 / 黄昏，H 提示。1 烧鸟店前，2 街心，3 一番街入口，4 咖啡馆，5 街对面，6 支巷。B 进对决，Tab 返回街面。
- 这是可走动的街面美术重建，不是现实街景扫描。重点段位于靖国通交叉口附近及一番街入口。商铺是外立面，室内还不能进入，行人与交通尚未模拟。施工范围外楼体保留原 LOD2。建筑体量来自国土交通省 Project PLATEAU（新宿区 2023 年），地面背景来源国土地理院「全国最新写真（シームレス）」加工。数据说明见 survey.md。没有用 Google 街景影像。
- 门面贴图由图像工具为此项目原创生成，商铺名称、陈设和招牌为艺术加工。日文图集由 tools/street-letters.ps1 绘制。窗框、门楣、遮雨篷、路牌、窗格、行道树和支巷入口用编辑器脚本生成三维网格。采用 [Poly Haven CC0](https://polyhaven.com/license) 材质：[沥青](https://polyhaven.com/a/asphalt_02)、[铺装](https://polyhaven.com/a/concrete_pavement_02)、[天空 HDRI](https://polyhaven.com/a/kloofendal_38d_partly_cloudy_puresky)。
- Unity 编辑器场景 Assets/survey/walk.unity。原始街面素材在 Assets/survey/street。只重打包使用 WalkBake.Player；需要从测绘母版重新生成新增几何时用 WalkBake.Build，会覆盖 walk.asset 和 walk.unity，先备份手改内容。打开菜单 4 项目终端，关闭游戏和编辑器后执行：
```powershell
Start-Process $env:GEO_UNITY -Wait -WindowStyle Hidden -ArgumentList "-batchmode -quit -projectPath $pwd\unity -executeMethod WalkBake.Player -logFile $env:GEO_DATA\logs\walk-rebuild.log"
```
- 执行独立程序时，-walktest 为街面自动截图和抽检；-dueltest 会继续测试对决。普通使用不传这两个参数。案例、提示词及未解决项见 tools/shinjuku-prompts.md。


---
下方为旧版归档，菜单 9 已统一指向步行版。

# 东京 · 新宿实景模型 / Shinjuku Survey

默认直接打开地图，不生成可见角色或战斗界面。Windows 版：D:/data/geoscene/exports/shinjuku/shinjuku.exe。桌面 software-shortcuts → dev-tools → shinjuku。geoscene.cmd 菜单 9 也打开本版。老版 after-rain 保留。

## 地图操作

- 1 靖国通鸟瞰，2 行人高度 1.67 米，3 反向斜视，4 垂直俯视。按 1 可回到初始位置。
- 鼠标拖动旋转，WASD 平移，E 升高，Q 降低，Shift 加速，滚轮推进/拉远（地面为镜头变焦）。移动时，左上为相机位置的近似经纬度。
- G 切换航拍底图和三维楼体，适合在 4 号视角核对位置；H 隐藏面板，Esc 退出。楼体有相机碰撞检测，飞出受限区域会止步。
- B 进入独立的体素对决。W 接近、空格对话，左键吸引，右键击退，双键蓄力或让两球相撞释放紫，Shift 瞬移，E 领域，Q 解锁镜头，R 结算后重开。Tab 随时返回实景视角。对战结果和幸存结果独立。三段适应标记预告最后的反转，胜负都触发无血的体素分离。原创角色、音乐，未使用动画、漫画图像或商业录音。

## 数据来源与精度

- 建筑：国土交通省「3D都市モデル（Project PLATEAU）新宿区（2023年度）」を加工して作成。[数据集](https://www.geospatial.jp/ckan/dataset/plateau-13104-shinjuku-ku-2023) · [官方数据入口](https://www.mlit.go.jp/plateau/learning/tpc06-1/) · [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)。从 LOD2 的 44 个叶瓦片按建筑包围盒中心裁切，局部坐标原点 35.69356°N、139.70149°E，半径约 642 米，2,636 个建筑记录，395,769 个建筑三角面。保留源 UV 和外墙照片，合并网格、转码纹理并做日光着色；部分外墙没有纹理或受遮挡，不凭空补全店铺。建筑底面各自对齐到近似水平面，不保留真实坡度。
- 地面：出典：国土地理院 [全国最新写真（シームレス）](https://maps.gsi.go.jp/development/ichiran.html#seamlessphoto) を加工して作成。[来源说明](https://maps.gsi.go.jp/legend/seamlessphoto.pdf)。18 级 196 片、15 级 36 片，拼接后旋转配准。采集时间和建筑数据不完全一致，近景可见影像位移、遮挡以及车辆和阴影。高空和对照模式显示摄影底图，地面视角为可行走性叠加局部近似路面、斑马线、护栏和信号灯。这些设施不是实测资产。仅作本地可视化，不用于测量或导航。
- 飞行相机活动半径约 431 米。楼体以外是航拍影像，不是完整东京三维数据。没有将航空纹理宣称为地面街景摄影。
- 游戏沿用旧版的共享资源，原始路网 © [OpenStreetMap contributors](https://www.openstreetmap.org/copyright)，ODbL。旧版地图来源和改动另见 tools/shinjuku-sources.md。

## Unity 源工程及重建

- 项目 D:/projects/geoscene/unity，新场景 Assets/survey/shinjuku.unity，入口脚本 Assets/survey/Survey.cs。原版 Assets/duel/shinjuku.unity 独立保留。**不要用 DuelBake.Build 重建新版。**
- 在菜单 4 打开项目终端。默认数据和纹理已下载并解码，不需要重跑前三个脚本。若原始数据丢失，再依次执行以下命令；最后一条会根据源数据重新生成并覆盖 Assets/survey 下的 district.asset 和 shinjuku.unity，编辑过请先备份。只改了控制或着色器时用 SurveyBake.Player 替代 SurveyBake.Build。
```powershell
& .\.venv\Scripts\python.exe tools/district-data.py
$env:PYTHONPATH="$env:GEO_DATA\cache\decoder"
& "$env:GEO_QGIS\apps\Python312\python.exe" tools/district-mesh.py
Remove-Item Env:PYTHONPATH
& .\.venv\Scripts\python.exe tools/district-textures.py
Start-Process $env:GEO_UNITY -Wait -WindowStyle Hidden -ArgumentList "-batchmode -quit -projectPath $pwd\unity -executeMethod SurveyBake.Build -logFile $env:GEO_DATA\logs\survey-build.log"
```
- 原始文件 D:/data/geoscene/raw/shinjuku；GSI 追加在 gsi 子目录。tools/survey.md 需随程序复制为 credits.md。验收参数 -dueltest -force-d3d11 将在可见窗口自动切换视角、进入对决、验证两种结局；正常运行不加 -dueltest。
- 本文下方为旧版夜景工程说明，仅适用于 after-rain。新宿实景版已替代菜单 9，夜景旧版仍可用桌面 after-rain 快捷方式打开。

---


# 夜雨 / AFTER RAIN — 新宿封锁线

Windows 64 位 · Unity 6000.7.1f1 国际版 · 第三人称单人对决
解压完整文件夹后运行 after-rain.exe，不要只移动 exe。建议 1600 × 900 窗口。如需指定图形接口，可加 -force-d3d11。

## 从街口开始
- 按 W 朝金色菱形走，A / D 横移，S 后退，鼠标转向。距离目标约 20 米时自动放慢，进入 11.8 米内触发对话。空格、回车或左键推进；不操作也会自动播放。
- 只想看街景：靠近前按 F，隐藏敌人、解除遭遇；再次按 F 重新从街口开始。
- M 开关声音；H 暂停查看指南；Esc 暂停或继续。失焦自动暂停。暂停时 R 重开、Q 退出；结算后 R 或左键重开，Esc 退出。

## 凛 vs 铁面
- 开战后自动瞄准，Q 切换锁定视角。左键「苍」牵引、减速，右键「赤」击退。中距离先发苍，约 0.2–0.3 秒后发赤，让后发的赤追上苍，碰撞合成「紫」。太近时先拉开身位。
- 两个技能都冷却好时，左右键同时按住约 1.1 秒，直接释放紫。蓄满前不要分开按键；紫释放后，两种技能共同冷却 2.9 秒。
- Shift + 方向键瞬移；无方向输入时战斗中侧闪。敌人出招前最后 0.32 秒闪避可额外充能。看地面红区：直线横移、十字斜走、圆圈跑出，赤潮用瞬移的无敌时间穿过。
- 命中、受击和极限闪避积攒领域，紫条满后按 E 开启「星环静界」，打断预警，造成伤害并冻结对手 5.5 秒。铁面半血进入二阶段，出招更快。

## 内容与声音
本作是以新宿靖国通为场地的原创体素对战，限主路约 173 × 26 米，非整个新宿的导航或街景复刻。建筑与道路来源、改造方式及署名见 credits.md。角色、对白与合成电子乐为原创。若需换战斗曲，把有权使用的 PCM WAV 音频命名为 battle.wav，放在 after-rain.exe 同目录，重启游戏；移走即可恢复默认曲目。

## 运行与重建

- 本机：桌面 software-shortcuts → dev-tools → after-rain，或 geoscene.cmd 菜单 9 / geoscene.cmd game。构建目录 D:/data/geoscene/exports/after-rain。
- 编辑：菜单 1 打开本工程，双击 Assets/duel/shinjuku.unity。在场景中可直接查看已烘焙的街区；Play 后生成角色、交互、后处理与界面。修改街区前先另存场景和 street.asset，自动构建会从 District.cs 重新生成这两项。
- 数据：D:/data/geoscene/raw/shinjuku/ 保留 PLATEAU 的 8 个 b3dm、WebP 贴图及 OSM 快照。地图说明见 tools/shinjuku-sources.md。解码坐标以米为单位，街面平整化。8 个实景瓦片与反射共用网格，街区烘焙为 26 个渲染器；技能使用固定容量粒子池与共享动态网格。
- **重新构建**：先退出游戏和 Unity 编辑器。在 geoscene.cmd 的菜单 4 中执行以下命令。已有资源可直接跳到最后一条。解码器使用 QGIS 的 Python 3.12 + 隔离目录下的 DracoPy 2.2.0 和 NumPy，避免影响项目虚拟环境。

```powershell
$env:PYTHONPATH = "$env:GEO_DATA\cache\decoder"
& "$env:GEO_QGIS\apps\Python312\python.exe" tools/decode.py
Remove-Item Env:PYTHONPATH
& .\.venv\Scripts\python.exe tools/roads.py
& .\.venv\Scripts\python.exe tools/street_art.py
& .\.venv\Scripts\python.exe tools/nightdrive.py
Start-Process $env:GEO_UNITY -WindowStyle Hidden -Wait -ArgumentList "-batchmode -quit -projectPath $pwd\unity -executeMethod DuelBake.Build -logFile $env:GEO_DATA\logs\bake.log"
```

自动验收：启动独立版带参数 -dueltest -force-d3d11 -screen-width 1600 -screen-height 900 -screen-fullscreen 0 -logFile D:/data/geoscene/logs/duel-check.log。使用可见窗口进行画面验收；自动挑战两轮后退出。日志搜 [duel] FINAL，截图在 %USERPROFILE%/AppData/LocalLow/GeoScene/After Rain - Shinjuku/verification。无此参数时游戏为正常手动操作。

2026-12-20 本机验收：Unity 6000.7.1f1，Direct3D 11，RTX 4070，1600×900 窗口，100 FPS 上限。两轮自动对战采集 3,238 帧，平均 99.8 FPS、P95 帧时间 10.03 ms；包括双键蓄力、一次飞弹碰撞融合、3 次瞬移、领域、音乐播放、胜利、重新开始、战败。见 D:/data/geoscene/logs/playtest-121758.log。以上仅是本机战斗采样，不含首加载与开场。

---


# geoscene · 真实街区开发环境

从桌面 software-shortcuts → dev-tools → geoscene 进入，或在此目录运行 geoscene.cmd。菜单 1 Unity、2 Blender、3 QGIS、4 项目终端、5 数据文件夹、6 自检、7 国际版 Hub、8 许可证检查。启动器只为子进程设置 PATH、UPM 和 uv 缓存，不替换系统 Python。

## 已验证的样例（2026-12-20）
选 1 打开工程。若 Unity 未自动恢复样例，在 Project 面板打开 Assets/samples/plateau-53392642/buildings.unity，切换 Game 视图查看 Overview 相机。它是 PLATEAU 4.3.0 自带 TestDataSimpleGml / 53392642_bldg_6697_op2.gml 的验证场景，不是新宿全街区。保留 SDK 原有许可证和第三方说明，样本仅供本机验证。
- Unity 6000.7.1f1，URP 17.7.0，项目专用 SDK 4.3.0。区划坐标系第 9 带，仅导入 LOD2，关闭纹理合并。样本属性解析曾因 Double.Parse 失败，故只在此样例关闭属性导入。未验证语义属性、路网和地形。
- 8 栋、1,884 个三角面，保存 8 个网格、8 张建筑纹理和 8 个材质。独立进程重新打开后检查网格、UV、纹理引用和着色器；Direct3D 11 以 800×600 渲染，26,148 个像素与背景明显不同，未检测到洋红错误像素。
- 复测：先关掉该工程，再选 4，执行下面的 PowerShell 命令。已有样例时只重新打开验收，不覆盖文件。不要加 -quit 或 -nographics，脚本在完成后自己退出。日志搜 [geoscene]。
    
    $proc = Start-Process -WindowStyle Hidden -FilePath $env:GEO_UNITY -ArgumentList "-batchmode -force-d3d11 -projectPath D:\projects\geoscene\unity -logFile D:\data\geoscene\logs\recheck.log -executeMethod GeoSceneCheck.Run" -Wait -PassThru
    $proc.ExitCode

## 首次启动
- 先选 7，用自己的 Unity ID 登录。按实际资格选择已有或免费的 Personal 许可，并自行确认条款。8 通过后重新选 1。无活动许可时 1 只打开 Hub。
- PLATEAU SDK 使用本地兼容副本 D:/data/geoscene/packages/plateau-4.3.0-unity67。重装时保留同级官方原包 plateau-4.3.0.tgz，在项目终端运行 python tools/prepare_plateau.py，校验 SHA-256 后生成本机副本。本地适配将 MaterialConverter 中过时的 GetInstanceID() 和 int 索引替换为 GetEntityId() 和 UnityEngine.EntityId，并移除道路编辑面板中指向已不存在枚举的 type 属性。未修改官方压缩包；未验收道路编辑器。不要将压缩包解到 Assets。
- 本机只配置国际版 Unity 6.7 LTS 6000.7.1f1（d6f3d73be958）、Windows x64 基础编辑器，不含 Android、iOS、Web 等可选平台。Unity Hub 4.0.3 为 Windows 管理的 MSIX；使用开始菜单中的 Unity Hub 或选项 7。勿用旧版 Hub 的 exe 启动。
- PLATEAU SDK 4.3.0 的发布说明推荐 Unity 6000.3.10f1 及以上；不代表作者实测了 6.7。首先验证小片区，不下载整座城市。

## 哪些目录放什么
- D:/projects/geoscene/：工程、脚本、锁文件、启动器。unity/ 为 Unity 项目，tools/ 放处理工具，.venv/ 可重建。Assets、Packages、ProjectSettings、Editor 等保留 Unity 规定的拼写。
- D:/data/geoscene/raw/：原始数据，以 地点/来源/日期 整理，不覆盖原件，附许可与署名。derived/ 放可再生成的地形和网格；exports/ 放最终模型和截图；packages/ 放工程引用的 SDK 包（请保留）；cache/ 是临时及依赖缓存；logs/ 放测试日志。数据和安装包不放入源码目录。
- D:/software/unity/ 下按版本存放编辑器（不要再加深目录，以免 Windows 安装时漏掉 URP 元数据）。D:/software/devtool/engine/unity/cli/ 为 Unity CLI 1.4.0。D:/software/devtool/gis/qgis/4.4.1/ 和 D:/software/creative/blender/5.3.1/ 是独立版本目录。QGIS 和 Blender 各自的内嵌 Python 不与项目交叉安装包。
- D:/software/devtool/runtime/python/：uv 管理的 Python 3.15.3。在选项 4 中执行 uv sync --locked --no-build 恢复 Python 环境。修改版本时同步更新 geoscene.cmd、锁文件和 Unity 工程的包引用，验证后再清理旧版本。
- Windows 文件夹名不区分大小写的前提下，本环境统一用小写路径引用。Windows、厂商管理的文件和旧项目保持原样。

## 自检
在 PowerShell 执行 .\geoscene.cmd check：检查文件、Python 包一致性，并用合成数据执行 GeoJSON 和 GeoTIFF 读写、投影、拉伸、导出 GLB 和 Blender 后台回读。无需任何外部 API key，不产生地图下载。此检查不代表 Unity 完成了首次导入。
.\geoscene.cmd license 仅检测是否有活动许可，不输出账号或序列号。

## 本机交接
- Hub 中名为 unity 的 URP 项目路径为 D:/projects/geoscene/unity。使用 6000.7.1f1 自带的 com.unity.template.urp-blank-17.3.2 模板，URP 包为 17.7.0，已声明 PLATEAU 的本地 tgz 相对路径。不要打开旧的 RobotTrainingDemo 来做这个项目。
- 工程已在 Hub 登记。终端可用 unity editors -i、unity projects require .\unity 和 unity license status 复核。模板已启用 Terrain、Terrain Physics 等模块；PC_RPAsset 同时是 PC 质量预设及全局默认渲染管线，以便 PLATEAU 选择 URP 材质。
- 官方入口：https://unity.com/releases/editor/whats-new/6000.7.1f1 、https://docs.unity.com/en-us/hub/manage-license 、https://github.com/Project-PLATEAU/PLATEAU-SDK-for-Unity/releases/tag/v4.3.0 。