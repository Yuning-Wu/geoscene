"""Offline smoke test. Synthetic footprint -> projected GeoJSON -> GLB -> Blender."""
import os
from pathlib import Path
import subprocess
import tempfile

import geopandas as gpd
import numpy as np
import osmnx
import osmium
import pyogrio
import rasterio
from rasterio.transform import from_origin
from shapely import box
from shapely.affinity import translate
import trimesh


def main():
    with tempfile.TemporaryDirectory() as tmp:
        root = Path(tmp)
        raw = gpd.GeoDataFrame({"id": [1]}, geometry=[box(139.70, 35.69, 139.7001, 35.6901)], crs=4326)
        raw.to_file(root / "sample.geojson", driver="GeoJSON", engine="pyogrio")
        footprint = gpd.read_file(root / "sample.geojson").to_crs(32654).geometry.iloc[0]
        assert 95 < footprint.area < 110, footprint.area
        with rasterio.open(root / "dem.tif", "w", driver="GTiff", width=2, height=2,
                           count=1, dtype="float32", crs="EPSG:32654",
                           transform=from_origin(*footprint.bounds[:2], 5, 5)) as dst:
            dst.write(np.full((2, 2), 12, dtype="float32"), 1)
        with rasterio.open(root / "dem.tif") as src:
            assert src.crs.to_epsg() == 32654 and src.read(1).mean() == 12
        shape = translate(footprint, -footprint.centroid.x, -footprint.centroid.y)
        mesh = trimesh.creation.extrude_polygon(shape, 10, engine="earcut")
        assert mesh.is_watertight and abs(mesh.volume - footprint.area * 10) < 0.01
        model = root / "check.glb"
        mesh.export(model)
        print(f"GIS OK: {footprint.area:.2f} m2, solid {mesh.volume:.2f} m3", flush=True)
        if "GEOSCENE_BLENDER" in os.environ:
            subprocess.run([os.environ["GEOSCENE_BLENDER"], "--background", "--factory-startup",
                            "--python-exit-code", "1", "--python-expr",
                            "import bpy,sys; bpy.ops.wm.read_factory_settings(use_empty=True); "
                            "bpy.ops.import_scene.gltf(filepath=sys.argv[-1]); "
                            "assert len(bpy.data.meshes)==1; print('Blender GLB import OK')",
                            "--", str(model)], check=True)


if __name__ == "__main__":
    main()
