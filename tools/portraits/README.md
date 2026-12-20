# Cut-in portraits

The four busts shipped from `assets/portraits/` are flat cel-shaded anime art,
normalised so the game can drop them straight into the cut-in panel.

## Pipeline

1. **Prompt** — `prompts/<name>.txt`. One prompt per character. For Gojo and
   Sukuna a public reference render was attached so the generator matched the
   design; the other two were generated from description alone.
2. **Generate** — Codex's built-in image tool, driven non-interactively:

   ```powershell
   codex exec --skip-git-repo-check -C . --dangerously-bypass-approvals-and-sandbox `
     -i <reference.png> -o last.txt - < prompts/<name>.txt
   ```

   Output is a 1254² or 1334² PNG with a real alpha channel. Codex writes the
   file itself; the prompt names the exact destination path.
3. **Normalise** — `post.py`:

   ```powershell
   uv run --with pillow --with numpy python postall.py <generated-dir> <output-dir>
   ```

   It drops the matting fringe the image model leaves on hair edges, squares
   the canvas, resamples to **512 × 512**, and ramps the alpha out over the
   last ~90 px. That ramp matters: the cut-in draws the portrait inside a fixed
   square, so without it the bust ends on a hard horizontal seam across the
   shoulders.
4. **Ship** — `tools/west-build.ps1` copies `assets/portraits/<name>.png` into
   the export as `portraits/<slot>.png`, seeding only a slot that is missing.
   Slot names are 512 × 512 transparent PNGs; the game picks them up on the
   next launch with no rebuild.

| source | slot |
| --- | --- |
| `gojo.png` | `player.png` |
| `sukuna.png` | `boss.png` |
| `mahoraga.png` | `beast.png` |
| `yuji.png` | `student.png` |

## Offline fallback

`portraits.py` + `lib.py` draw the same four busts with Pillow as supersampled
vector art — no network and no model required. Run `portraits.py` and it writes
`out/`. This is not the path the shipped art came from; it exists for machines
that cannot reach an image model.

## Dependencies

Pillow and numpy only, via `uv run --with pillow --with numpy`.
