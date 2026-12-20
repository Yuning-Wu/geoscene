# 夜雨 / After Rain — 新宿地图来源

## 建筑
国土交通省 Project PLATEAU — [3D都市モデル（新宿区、2023年度）](https://www.geospatial.jp/ckan/dataset/plateau-13104-shinjuku-ku-2023)
[官方示例](https://www.mlit.go.jp/plateau/learning/tpc06-1/) · [LOD2 3D Tiles 索引](https://assets.cms.plateau.reearth.io/assets/ad/52340f-3f7f-470e-918e-38eb9c27e2db/13104_shinjuku-ku_pref_2023_citygml_2_op_bldg_3dtiles_13104_shinjuku-ku_lod2/tileset.json) · [利用说明](https://www.mlit.go.jp/plateau/faq/) · [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)

国土交通省「3D都市モデル（Project PLATEAU）新宿区（2023年度）」を加工して作成。This is an independently edited game environment and is not an official representation of Shinjuku. 
采用叶瓦片 618、617、588、620、619、632、613、587。原包保存在 D:/data/geoscene/raw/shinjuku/。使用 DracoPy 解码 glTF 原生网格与 UV，把 ECEF 转换至局部坐标，裁切到中央路口附近、逐栋地面归零；转码与缩减纹理以适配 GPU，部分建筑使用程序材质。保留原楼体平面分布及高度，叠加游戏化的夜间立面、灯箱、广告、远景、反射与道路装饰。

## 道路

© [OpenStreetMap contributors](https://www.openstreetmap.org/copyright) / [ODbL 1.0](https://opendatacommons.org/licenses/odbl/1-0/).  Road network data includes information from OpenStreetMap, which is made available under the Open Database License. 本地路段数据及其转换脚本按 ODbL 提供。
[区域快照请求](https://api.openstreetmap.org/api/0.6/map.json?bbox=139.6994,35.6915,139.7055,35.6950)。
原点 35.69356 N, 139.70149 E，沿靖国通向东偏南 15.4° 为 +Z。主要道路参考 way 294519923、856432645、39436530、155235354；道路样式与宽度、店铺、灯光及行人区域为玩法调整，不作导航依据。

## 原创内容

凛、铁面、对白、方块骨骼、技能特效、招牌及夜景构图为本项目原创或程序生成。音乐使用 tools/nightdrive.py 合成的原创循环和音效，未使用商业录音。可将有权使用的 PCM WAV 命名为 battle.wav 放在 after-rain.exe 旁，重启游戏后生效。
