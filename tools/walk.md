# Shinjuku Walk · 新宿街面

**从这里开始**：桌面 software-shortcuts → dev-tools → shinjuku-walk，或 geoscene.cmd 选 9。独立运行版 D:/data/geoscene/exports/shinjuku-walk/shinjuku-walk.exe。旧的 shinjuku（城市测绘版）、after-rain（霓虹对战版）保留在各自目录，不是当前入口。

- 单击锁定鼠标，Esc 释放，再按退出。也可按住右键转向。WASD 行走，Shift 跑，C 下蹲，空格跳，T 日光 / 黄昏，H 提示。1 烧鸟店前，2 街心，3 一番街入口，4 咖啡馆，5 街对面，6 支巷。B 进对决，Tab 返回街面。
- 这是可走动的街面美术重建，不是现实街景扫描。重点段位于靖国通交叉口附近及一番街入口。商铺是外立面，室内还不能进入，行人与交通尚未模拟。施工范围外楼体保留原 LOD2。建筑体量来自国土交通省 Project PLATEAU（新宿区 2023 年），地面背景来源国土地理院「全国最新写真（シームレス）」加工。数据说明见 survey.md。没有用 Google 街景影像。
- 门面贴图由图像工具为此项目原创生成，商铺名称、陈设和招牌为艺术加工。日文图集由 tools/street-letters.ps1 绘制。窗框、门楣、遮雨篷、路牌、窗格、行道树和支巷入口用编辑器脚本生成三维网格。采用 [Poly Haven CC0](https://polyhaven.com/license) 材质：[沥青](https://polyhaven.com/a/asphalt_02)、[铺装](https://polyhaven.com/a/concrete_pavement_02)、[天空 HDRI](https://polyhaven.com/a/kloofendal_38d_partly_cloudy_puresky)。
- Unity 编辑器场景 Assets/survey/walk.unity。原始街面素材在 Assets/survey/street。只重打包使用 WalkBake.Player；需要从测绘母版重新生成新增几何时用 WalkBake.Build，会覆盖 walk.asset 和 walk.unity，先备份手改内容。打开菜单 4 项目终端，关闭游戏和编辑器后执行：
```powershell
Start-Process $env:GEO_UNITY -Wait -WindowStyle Hidden -ArgumentList "-batchmode -quit -projectPath $pwd\unity -executeMethod WalkBake.Player -logFile $env:GEO_DATA\logs\walk-rebuild.log"
```
- 执行独立程序时，-walktest 为街面自动截图和抽检；-dueltest 会继续测试对决。普通使用不传这两个参数。案例、提示词及未解决项见 tools/shinjuku-prompts.md。


## 开发静音
本机开发不得外放声音。Unity 编辑器批处理使用 -batchmode -noaudio；回归测试只使用从静音补丁后的源码重建的程序，后台隐藏窗口，加 -silent -noaudio 和 -walktest 或 -dueltest。测试启动前禁止在别人的桌面上反复弹窗或播放声音；不改 Windows 主音量。源码中 Awake 在创建任何声源前将 AudioListener.volume 设为 0，编辑器、批处理及测试模式都不允许 M 打开声音。独立交互版自行按 M 可切换游戏内部声音，不会更改系统混音器。静音补丁前已打包的版本不识别 -silent；不要直接拿旧包回归。
