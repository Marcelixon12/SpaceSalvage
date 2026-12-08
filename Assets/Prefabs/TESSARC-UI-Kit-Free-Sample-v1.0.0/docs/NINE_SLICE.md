# Nine-slice guide

A nine-slice sprite is cut into 9 parts. The 4 corners never stretch. The edges stretch in one direction and the centre stretches in both. This lets one 320×200 panel become a 900×600 window without blurry or distorted corners.

## Where the margins are

In `metadata/manifest.json`, each `png` entry has its own values in **output pixels for that scale**:

```json
{ "scale": 2, "path": "assets/png/2x/tessarc-cyan/buttons/button-primary-normal.png",
  "width": 320, "height": 96,
  "slice":         { "left": 24, "top": 24, "right": 24, "bottom": 24 },
  "contentInsets": { "left": 40, "top": 16, "right": 32, "bottom": 16 } }
```

- `slice`: the distance from each outer edge to the cut line. Margins are measured from the edges of the image.
- `contentInsets`: padding for your text or content inside the frame, so it doesn't overlap the border.
- `stretch` (per asset): `both`, `horizontal`, `vertical` or `none`. Respect this value. For example, a divider is meant to stretch horizontally only.

Each sprite is made so that all its non-straight decoration (chamfers, corner marks, glows) sits inside the corners. The stretched parts are plain, so they scale cleanly.

## Engine settings

These are the standard places to enter the margins. Only Godot 4.7.2 was tested by us (details in `docs/TEST_SCOPE.md` of the full kit). The others follow each engine's documented nine-slice fields.

| Engine | Where | Notes |
|---|---|---|
| **Godot 4** | `StyleBoxTexture` → Texture Margins, or `NinePatchRect` → Patch Margin | The full kit includes ready-made Godot themes. Use `contentInsets` as Content Margins |
| **Unity (uGUI)** | Sprite Editor → Border | Unity order is **L, B, R, T** (left, bottom, right, top). Set the Image component to *Sliced* |
| **Unreal (UMG)** | Brush → Draw As *Box* → Margin | Margins are fractions of the texture size: `left / width`, `top / height`, and so on |
| **GameMaker** | Sprite editor → Nine Slice | Enter left, top, right, bottom in pixels |
| **Other** | Any 9-slice or 9-patch field | Use the values as they are, in pixels, from the edges |

## Minimum sizes

Don't make a sprite smaller than `slice.left + slice.right` wide or `slice.top + slice.bottom` tall. Below that, the corners overlap. Bar fills, for example, need at least 16 px at 1x.

## Common mistakes

- **Mixing scales:** if you import the 2x PNG, use the 2x margins.
- **Filtering:** keep linear filtering. Nearest-neighbour filtering makes the edges jagged when the UI scales.
- **Mipmaps:** turn them off for UI textures, or the thin lines may blur at a distance.
