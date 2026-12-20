"""Batch the cut-in post-process: postall.py <generated-dir> <output-dir>."""
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)

from post import post  # noqa: E402

ORDER = ["gojo", "sukuna", "mahoraga", "yuji"]


def main():
    src_dir = sys.argv[1] if len(sys.argv) > 1 else "gen"
    out_dir = sys.argv[2] if len(sys.argv) > 2 else os.path.join(src_dir, "post")
    os.makedirs(out_dir, exist_ok=True)
    for name in ORDER:
        src = os.path.join(src_dir, name + ".png")
        if not os.path.exists(src):
            print("missing", src)
            continue
        post(src, os.path.join(out_dir, name + ".png"))
        print()


if __name__ == "__main__":
    main()
