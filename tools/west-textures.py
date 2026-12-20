# Convert source PLATEAU WebP atlases to a Unity-importable format, at native resolution.
from PIL import Image
from pathlib import Path
import json
root=Path("D:/data/geoscene/raw/shinjuku")
out=Path("unity/Assets/survey/data")
for key in json.loads((root/'west.json').read_text()):
 f=root/f"{key}.webp"
 if f.exists() and not (out/f'atlas{key}.jpg').exists():
  Image.open(f).convert("RGB").save(out/f"atlas{key}.jpg",quality=96,subsampling=0)
print(len(list(out.glob("atlas*.jpg"))))
