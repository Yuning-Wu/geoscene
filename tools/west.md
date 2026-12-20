# 西新宿 / 决战后 · Shinjuku West

独立场景。取材于真实的都厅通、都民广场和东侧议事堂，不是原作分镜复刻。远景来自 PLATEAU；近景道路、商业廊、连桥、灯具、绿化、破坏痕迹均为重新创作的可行走场景，不作实地导航依据。

- Windows：直接双击 `shinjuku-west.exe` 启动（已内置默认 Direct3D 11 与 1600 × 900 窗口模式，带完整声音）。开发与后台验收由脚本传参 `-silent -noaudio` 运行。
- 点击画面环视，WASD 行走，Shift 跑，C 蹲，空格跳，Esc 释放鼠标，再按退出。H 切换提示，T 切换日照。1 主路、2 橱窗、3 破损路面、4 信号灯与连廊、5 广场回望、6 柱列、7 议会入口、8 路边街拍（较窄视角），9 和 0 分别到两座连桥以外。B 进入对决，Tab 回街景。
- F8 为独立的虚构远景彩蛋：以靖国神社为意象的简化场景，紫色冲击后门、殿、屋顶崩散。短暂亮光，光敏人群请跳过。独立布景与主地图隔离，不是实地模型。Esc 跳过，结束后回到原机位。
- Unity 6000.7.1f1 国际版打开 D:/projects/geoscene/unity，场景 Assets/survey/west.unity。正式效果需 Play 模式（反射探针、抗锯齿、色调映射、相机和控制器在运行时开启）。
- 重新烘焙会覆盖 west.unity 与 west.asset；手工编辑前请另存。执行 WestBake.Build（重建场景及 Windows 包），或 WestBake.Player（只打包）。在项目以外使用 -batchmode -noaudio -quit -projectPath D:/projects/geoscene/unity -executeMethod WestBake.Build。构建脚本依赖 D: 盘目录布局。
- 素材已随项目落地。需要重建时：tools/west-data.py 选择并补取 31 块城市数据；按本机 QGIS Python 3.12 设置 PYTHONPATH=D:/data/geoscene/cache/decoder，运行 tools/west-mesh.py 解码。恢复项目虚拟环境后运行 tools/west-textures.py、tools/street-materials.py、tools/block-materials.py、tools/west-shrubs.py，最后用 PowerShell 7 运行 tools/west-letters.ps1。既有商铺图集来自本工程，未在本版抓取街景图片。
- QA：运行包参数 -batchmode -silent -noaudio -walktest -force-d3d11 -screen-fullscreen 0 -screen-width 1600 -screen-height 900。使用 tools/west-check.ps1 隐藏启动。因 Unity 隐藏窗口时不会自动刷新探针，测试在 LateUpdate 显式渲染同一相机，使用独立相机更新反射立方图；交互模式仍为分帧反射探针。截图不含 UI，离屏帧率不代表所有实际玩法。路线为 x=-16.70 m，z=-50 → +50 m，和玩家共用跑步及胶囊碰撞，不使用飞行。落盘到 %USERPROFILE%/AppData/LocalLow/GeoScene/Shinjuku West/verification。

## 自定义方块皮肤
- 将自己的 64 × 64 经典宽臂 PNG 放入程序旁的 skins 文件夹。玩家为 player.png，对手为 boss.png，召唤物为 beast.png。支持头部、躯干、手臂、腿的外层，按像素采样；单个文件不超过 1 MiB。退出游戏再启动生效，无需重新构建。缺失或格式错误时单独回退到该槽位的原创占位造型。
- 构建脚本不会覆盖程序旁的个人皮肤，只在槽位缺失时从 assets/skins 补一份默认值，因此清空导出目录后重建也能保住外观。默认随包三张：gojo.png、sukuna.png、mahoraga.png。
- 批量回归里玩家和对手用内置模型，召唤物则始终读取 beast.png，所以验收截图里的外观就是运行时看到的。召唤物按原作设定做：类人身躯、眼窝四翼、后脑尾状体、黑色袴配白腰带、前臂释魂刀，头顶八握法轮随适应转动。立绘与皮肤独立。

## 战斗音乐
- 对决背景音乐默认读程序旁的 battle.wav：文件存在就整首替换内置循环，不存在则退回内置的 nightdrive。换曲子直接覆盖这个 WAV，需要 16 位 PCM（48 kHz 或 44.1 kHz、单声道或立体声都可以）——代码用 AudioType.WAV 解码，其他编码读不出来。
- 音频自检：非批处理模式加 -soundcheck，会短暂播放并读回监听器混音。日志里出现 `[audio] track battle.wav …` 表示外部曲子已加载，两段 `[audio] mix=` 的 peak 非零才代表真的出声。

## 对决 / 先打这一局

- 双击 `shinjuku-west.exe` 进入，街景有环境声。按 B 转入对决，沿路按 W 接近对手。M 切换游戏声音，H 查看招式，Esc 暂停，Tab 回街景。批处理验收传 `-silent -noaudio` 不播放声音。没有语音配音。
- 演员表：玩家是五条悟，对手是宿傩，召唤物是魔虚罗，开场提问的是虎杖悠仁。默认使用黑白漫画分镜、竖排名牌和四张平涂漫画风立绘（portraits 目录下的 player / boss / beast / student.png，512 × 512 透明底半身像，底部渐隐融进网点底）。放入同名 PNG 即可单独替换，重启游戏生效，单张不超过 24 MiB；缺图时该位置回退成竖排名牌。立绘和皮肤同一规则：只在槽位缺失时从 assets/portraits 补默认值，不覆盖你换过的图；默认四张由 tools/portraits/prompts 下的提示词生图产出，再用 tools/portraits/post.py 归一到 512 × 512 并做底部渐隐；换画风改提示词重跑即可。tools/portraits/portraits.py 是同一组的纯代码矢量版，不联网也不需要模型，作为离线兜底。
- 开场三段：虎杖悠仁问「五条老师，没问题吧？」，五条悟答「会赢的。」，宿傩接「那就让我看看，你怎么赢。」
- 开场、召唤、首次适应、展开开放领域、破壳、转阶段和点火有对话字幕。演出期间战斗暂停，等自动继续或按空格跳过。胜负分支不同。结算后按 R 或点击重来。
- WASD 移动，长按空格上升、松开悬停、C / 左 Ctrl 下降，Shift 瞬移。最高 14 米；连桥限高。默认自由瞄准，Q 锁定或解除，魔虚罗出现后按 T / 鼠标中键切换目标。
- 左键吸引减速，右键击退，先左后右能追撞融合；双键按住 1.08 秒蓄力。单一招式反复喂给魔虚罗会被针对。

### 分段
- 战斗按五段推进，每一段换一次主动权，也换一次强度。段位只调对手的速度、伤害、前摇和演出强度，不改变屏障、领域、召唤物和熔断的规则。
- 上风方按原作那样来回翻：开局玩家有屏障罩着；宿傩展开领域后开始压；魔虚罗解析完屏障，主动权彻底倒向对手；屏障破掉后进入玩家的反击窗口；最后一段是宿傩的空间斩。

| 段 | 谁占上风 | 对手速度 | 伤害 | 前摇 | 演出强度 |
|---|---|---:|---:|---:|---:|
| 序 · 会赢的 | 玩家（屏障免疫） | 0.94× | 0.86× | 1.10× | 0.18 |
| 领域 · 外壳 | 宿傩 | 1.06× | 1.05× | 0.94× | 0.55 |
| 反转 · 摩虚罗 | 宿傩 | 1.22× | 1.22× | 0.80× | 0.80 |
| 反击 · 黑闪 | 玩家 | 1.08× | 1.02× | 0.86× | 0.68 |
| 终局 · 空间斩 | 宿傩 | 1.34× | 1.48× | 0.70× | 1.00 |

- 触发条件依次是：对手展开开放领域或第 3 次出招；魔虚罗登场；屏障破碎或「屏障」适应满格；对手血量降到 30% 以下（或在反击段停留超过 26 秒）。每次切换都有过场台词，第三段和第五段还各有一句。
- **黑闪**：进入反击段后，连续命中会积攒黑闪槽（每次 +26%，不进则退），满格时下一次实打实的命中变成黑闪，伤害 ×2.6，附带强停顿、红黑冲击和震屏。这是把局面扳回来的手段，槽位和「就绪」提示在屏幕中下方。
- **空间斩**：终局段里宿傩的斩击不再针对人，而是针对人所处的空间，因此**无视屏障和格挡**，只有躲开才不吃伤害，斩击预警线也从红色变成紫色。这一段熔断、体术和瞬移仍然可用，撑住并打空血条就能赢。
- 演出强度同时驱动背景音乐音量、战斗镜头的推近（最多 +7°）和血条上方的强度条。

### 近战
- F 轻拳、追拳、回旋踢（30 / 34 / 67），可按住。V 单按重踢，连段中接 V 改为上挑（93）。前摇期间对手可以移出判定区，靠近后再打。锁定时出拳能小幅跟随高度。
- G 格挡普通攻击，命中前约 0.19 秒举防可精准格挡；成功后约 0.68 秒内按 F 反击（116）。普通屏障能挡下远斩，贴身第三击可绕过屏障，但仍能格挡或躲开。领域必中不能格挡。
- 对手会飞行追击，近身起手会画出收缩圈。远斩横移躲，十字斩斜走，突进后还有追斩。连续向同侧瞬移会被预判。

### 双领域
- 满能量且距离不超过 27 米时按 E。没有应战时封闭领域冻结对手 5.5 秒，半径 14 米。对手准备好时也能反开。开放领域以神龛为固定中心，半径 68 米，持续 9.6 秒，约每 0.16 秒一轮斩击。只升高无法脱离。最后阶段会蓄火，火圈停止跟随后向外瞬移，躲开半径 7.4 米的爆炸。
- 双方都展开时，街区与神龛仍在，透明外壳阻止穿越，内圈必中抵消，外侧连续切割。对手仍可贴身作战。外壳撑住期间对本体累计造成 172 点实际伤害，或撑到开放领域耗尽，即可反制。双方距结界中心都不超过 7.45 米时再按 E，压缩到 8 米，外壳承压降至 55%。破壳后开放领域只剩原来的余时，不重置。
- 封闭领域结束或破碎后熔断 4.8 秒，屏障暂停，不能施术，会下降，Shift 变成短撤步。可用体术，或按 R 立即修复；第 3 次修复后本轮不能再开领域。对手熔断 3.8 秒时改用近身攻击。

### 魔虚罗
- 满 7.5 秒或对手掉至 70% 生命后召唤，若被冻结则延后。登场时即为本体减免 42% 伤害，金色连线和护罩表示分担生效。魔虚罗会抢到弹道上拦截，能大跳、空中扑击和落地震击，不能持续飞行。
- 魔虚罗有 360 生命。苍、赤、紫、屏障和领域分别计算适应，头顶法轮随解析进度转动，每完成一档或被新现象接触时猛转一段。完全适应对应攻击后仅受 10% 伤害且不再受该招位移。体术独立于这三项适应。屏障适应完成后 1.65 秒破防，领域适应可提前破坏封闭领域。提前击破魔虚罗能保住未被解析的屏障。
- 数值均为游戏平衡参数。游戏内有亮光和短时震屏。

### 验收
- 关闭游戏，PowerShell 7 执行 tools/west-duel-check.ps1。单实例静音跑胜负、熔断、适应、近战、出圈、点火与拦截。战斗性能回归不绘制界面。用 tools/west-ui-check.ps1 独立跑 Canvas 排版验收，含 1600 × 900 对话、战斗、菜单、结局与 1280 × 960 开场截图。音频单独用 -soundcheck 在非批处理模式短暂播放并读回监听器混音，检查两段 [audio] 日志，不调整 Windows 音量。

## 街面光照版
- 两端连桥以外的路段增设街边商铺、办公楼窗带、屋顶设备、候车亭与过街线。复用街景材质和图集，为原创补景，不是实地店铺复刻。
- 只维护一个 Windows 包和一个桌面快捷方式，均指向 shinjuku-west。旧版可执行文件已清理，早期地图源场景仍在 Assets/duel 和 Assets/survey，参考材料在 D:/data/geoscene/derived/legacy-notes/。请勿按历史文档批量打开旧程序。
- 节能策略：原生单实例；交互前台上限 60 FPS，步行模式 5 秒无操作转 20 FPS。切走窗口后暂停交互渲染，禁用主相机及反射更新。自动验收使用 -batchmode 加 -walktest 或 -dueltest，限 30 FPS。镜面相机按运动幅度限频，反射不重复绘制高密度树叶和灌木，主相机在 29 m 外保留树篱外观、剔除细枝。
- 后续迭代使用 PowerShell 7 执行 tools/west-build.ps1（隐藏、低优先级、4 个 Unity worker、静音构建和离屏验收）；只复测用 tools/west-check.ps1。启动前检查 Unity 和玩家进程，测试超时仅终止本次创建的进程。不要并行启动多份；不运行带可见控制台的检索命令，不调整 Windows 音量。
- 道路局部翻修、轮迹和井盖、路旁设备与隔离设施为美术补充，并非现场设施测绘。执行 .venv/Scripts/python.exe tools/west-props.py 以重新取得和转换这批公开 CC0 材质及网格。
- 天光：WestBake.Build 在编辑器里收集 50 组几何，用 tools/west-light.py 和 Embree 离线计算 24 条余弦分布射线/表面顶点、32 条/街面采样点。顶点通道 TEXCOORD2 和 1024 × 2048 RG 地面图分别存远近遮挡。重新移动建筑、路障或树木后需要重新烘焙。静态遮挡不是实时路径追踪；玩家模式不需要 Python。
- 湿地反射：行走模式下按相机姿态、光照和视野变化更新 800 × 450 平面反射，按表面粗糙度读取不同的 mip。仍存在屏幕边缘过渡、透明材质简化和视野外物体近似。第 7 机位的议会入口是按照片比例创作的近景模型，不是激光测量。参考[都议会入口照片](https://www.saoyagi2.net/blooddonation/tocho.html)、[西新宿绿化](https://plaza.rakuten.co.jp/junchieko/diary/202405220000/)。
- 离线依赖单独放在 D:/data/geoscene/cache/westlight。以下命令在项目根目录执行，模型原件缓存在 D:/data/geoscene/raw/tree_small_02。已转换资产可直接复用，无需重复下载：

```powershell
$python='D:/software/devtool/gis/qgis/4.4.1/apps/python312/python.exe'
$env:PYTHONPATH='D:/data/geoscene/cache/westlight'
uv pip install --python $python --target $env:PYTHONPATH --only-binary :all: embreex==4.4.0.post1 numpy==2.5.5 scipy==1.18.1 fast-simplification==0.2.0 requests
& $python tools/west-canopy.py
```

## 参考与署名
- 位置核对：[第 223–232 话实地巡礼（ぺる）](https://note.com/pelu_jjk4455/n/n7d8ec3921a53)，[中文读者整理](https://forum.gamer.com.tw/C.php?bsn=48102&snA=1897)。连廊外观：[历史街景](https://kururi-bus.jp/1m/13/03/030.html)、[都民广场及连廊](https://plaza.rakuten.co.jp/hitoshisan/diary/202310170000/)。只作视觉参考，未将其照片、漫画或地图截图作为贴图。
- 国土交通省「[3D都市モデル（Project PLATEAU）新宿区（2023年度）](https://www.geospatial.jp/ckan/dataset/plateau-13104-shinjuku-ku-2023)」を加工して作成。[CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)。取 LOD2 瓦片，以西新宿为原点转换坐标，逐栋落地，删减近景代理物，重建连廊、道路和近景，转码纹理。非官方作品。
- [Poly Haven](https://polyhaven.com/license) / CC0：asphalt_02、concrete_pavement_02、kloofendal_38d_partly_cloudy_puresky、concrete_debris、rebar_reinforced_concrete、concrete_tile_facade、cracked_concrete、shrub_02、[tree_small_02](https://polyhaven.com/a/tree_small_02)（枝干网格减面、叶簇抽样）。灌木 glTF 转换为 Unity 网格并实例化。另用 [Utility Box 01](https://polyhaven.com/a/utility_box_01)、[Utility Box 02](https://polyhaven.com/a/utility_box_02)、[Concrete Road Barrier 02](https://polyhaven.com/a/concrete_road_barrier_02)、[Worn Asphalt](https://polyhaven.com/a/worn_asphalt)。
