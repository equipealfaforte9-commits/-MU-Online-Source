#!/usr/bin/env python3
"""Inventory MU Online reference assets without modifying or converting them.

Run after extracting an authorized asset pack:
  python tools/asset_pipeline/audit_assets.py /path/to/extracted-pack --out build/asset-audit
"""
from __future__ import annotations
import argparse, csv, json
from collections import Counter
from pathlib import Path

CATEGORIES = {
    "model_legacy": {".bmd"},
    "texture_legacy": {".ozj", ".ozt"},
    "model_interchange": {".obj", ".fbx", ".gltf", ".glb", ".dae"},
    "texture_common": {".png", ".jpg", ".jpeg", ".tga", ".dds", ".webp"},
    "animation": {".ani", ".anim"},
    "audio": {".wav", ".ogg", ".mp3"},
    "archive": {".zip", ".rar", ".7z"},
}
LOOKUP = {ext: category for category, exts in CATEGORIES.items() for ext in exts}

def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("root", type=Path, help="Extracted asset directory")
    parser.add_argument("--out", type=Path, default=Path("build/asset-audit"))
    args = parser.parse_args()
    root = args.root.expanduser().resolve()
    if not root.is_dir():
        parser.error(f"directory not found: {root}")
    rows = []
    for path in sorted(p for p in root.rglob("*") if p.is_file()):
        ext = path.suffix.lower()
        category = LOOKUP.get(ext, "other")
        rows.append({
            "relative_path": path.relative_to(root).as_posix(),
            "extension": ext,
            "category": category,
            "size_bytes": path.stat().st_size,
        })
    args.out.mkdir(parents=True, exist_ok=True)
    counts = Counter(row["category"] for row in rows)
    report = {
        "source_directory": str(root),
        "file_count": len(rows),
        "category_counts": dict(sorted(counts.items())),
        "files": rows,
        "notes": [
            "Inventory only: no model or texture is converted or copied.",
            "BMD/OZJ/OZT require format-specific decoding/conversion before Godot import.",
            "Confirm provenance and license for every asset before distribution."
        ],
    }
    (args.out / "asset-inventory.json").write_text(
        json.dumps(report, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
    )
    with (args.out / "asset-inventory.csv").open("w", newline="", encoding="utf-8") as handle:
        writer = csv.DictWriter(handle, fieldnames=["relative_path", "extension", "category", "size_bytes"])
        writer.writeheader()
        writer.writerows(rows)
    print(f"Inventoried {len(rows)} files into {args.out}")
    for category, count in sorted(counts.items()):
        print(f"{category}: {count}")
    return 0

if __name__ == "__main__":
    raise SystemExit(main())
