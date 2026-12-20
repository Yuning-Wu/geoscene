"""Prepare a project-local PLATEAU SDK from the unmodified official v4.3.0 archive."""
from pathlib import Path
from hashlib import file_digest
import tarfile
import tempfile

packages = Path("D:/data/geoscene/packages")
archive = packages / "plateau-4.3.0.tgz"
target = packages / "plateau-4.3.0-unity67"
rel = "Runtime/CityImport/Import/Convert/MaterialConvert/MaterialConverter.cs"
changes = {
    "ConcurrentDictionary<int, string>": ("ConcurrentDictionary<UnityEngine.EntityId, string>", 2),
    "int textureInstanceId = tex.GetInstanceID();": ("var textureInstanceId = tex.GetEntityId();", 1),
}

def fix_road_ui(root):
    # 4.3.0 ships a UXML reference to an enum absent from this SDK version.
    # Leave the control intact; omit only the unresolvable type attribute.
    path = root / "Resources/PlateauUIDocument/RoadNetwork/RoadNetworkEditor.uxml"
    src = path.read_bytes()
    obsolete = b' type="PLATEAU.Editor.RoadNetwork.RoadNetworkEditMode, PLATEAU.Editor"'
    if obsolete in src:
        if src.count(obsolete) != 1 or b'name="ModeSelector"' not in src:
            raise ValueError("Unexpected road editor layout")
        path.write_bytes(src.replace(obsolete, b''))


def prepare():
    with archive.open("rb") as src:
        if file_digest(src, "sha256").hexdigest() != "68a646674658f27af646ea36d2f640ffe29915b3963a50dfada18dc0cb5e83e0":
            raise ValueError("Unexpected SDK archive; recheck upstream compatibility")
    if target.exists():
        if all(new in (target / rel).read_text("utf8") for new, _ in changes.values()):
            fix_road_ui(target)
            print("SDK already prepared")
            return
        raise FileExistsError(target)
    with tempfile.TemporaryDirectory(dir=packages) as tmp:
        with tarfile.open(archive, "r:gz") as tgz:
            tgz.extractall(tmp, filter="data")
        root = Path(tmp) / "package"
        path = root / rel
        text = path.read_bytes()
        for old, (new, expected) in changes.items():
            if text.count(old.encode()) != expected:
                raise ValueError(f"Unexpected source: {old}")
            text = text.replace(old.encode(), new.encode())
        path.write_bytes(text)
        fix_road_ui(root)
        root.rename(target)
    print("Prepared", target)

if __name__ == "__main__":
    prepare()
