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
