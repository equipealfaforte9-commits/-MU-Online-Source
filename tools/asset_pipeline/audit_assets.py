#!/usr/bin/env python3
"""Inventory authorized MU Online reference assets without modifying them.

Run after extracting an authorized asset pack:
  python tools/asset_pipeline/audit_assets.py /path/to/extracted-pack --out build/asset-audit
"""
from __future__ import annotations

import argparse
import csv
import hashlib
import json
from collections import Counter, defaultdict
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


def sha256_file(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as handle:
        for chunk in iter(lambda: handle.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest()


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("root", type=Path, help="Extracted asset directory")
    parser.add_argument("--out", type=Path, default=Path("build/asset-audit"))
    parser.add_argument(
        "--no-hash", action="store_true",
        help="Skip SHA-256 calculation for a faster preliminary inventory",
    )
    args = parser.parse_args()
    root = args.root.expanduser().resolve()
    if not root.is_dir():
        parser.error(f"directory not found: {root}")

    rows = []
    for path in sorted(root.rglob("*")):
        # Do not follow or inventory symlinks: they may point outside the pack.
        if path.is_symlink() or not path.is_file():
            continue
        ext = path.suffix.lower()
        row = {
            "relative_path": path.relative_to(root).as_posix(),
            "extension": ext,
            "category": LOOKUP.get(ext, "other"),
            "size_bytes": path.stat().st_size,
            "sha256": "" if args.no_hash else sha256_file(path),
        }
        rows.append(row)

    hashes = defaultdict(list)
    for row in rows:
        if row["sha256"]:
            hashes[row["sha256"]].append(row["relative_path"])
    duplicates = [
        {"sha256": digest, "files": sorted(paths)}
        for digest, paths in sorted(hashes.items()) if len(paths) > 1
    ]
    empty_files = [row["relative_path"] for row in rows if row["size_bytes"] == 0]
    counts = Counter(row["category"] for row in rows)
    args.out.mkdir(parents=True, exist_ok=True)

    report = {
        "source_directory": str(root),
        "file_count": len(rows),
        "category_counts": dict(sorted(counts.items())),
        "empty_file_count": len(empty_files),
        "empty_files": empty_files,
        "duplicate_content_groups": duplicates,
        "sha256_enabled": not args.no_hash,
        "files": rows,
        "notes": [
            "Inventory only: no model or texture is converted or copied.",
            "Symlinks are excluded to prevent following paths outside the source directory.",
            "BMD/OZJ/OZT require format-specific decoding/conversion before Godot import.",
            "Confirm provenance and license for every asset before distribution.",
        ],
    }
    (args.out / "asset-inventory.json").write_text(
        json.dumps(report, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
    )
    with (args.out / "asset-inventory.csv").open(
        "w", newline="", encoding="utf-8"
    ) as handle:
        fields = ["relative_path", "extension", "category", "size_bytes", "sha256"]
        writer = csv.DictWriter(handle, fieldnames=fields)
        writer.writeheader()
        writer.writerows(rows)

    print(f"Inventoried {len(rows)} files into {args.out}")
    for category, count in sorted(counts.items()):
        print(f"{category}: {count}")
    print(f"empty files: {len(empty_files)}")
    print(f"duplicate groups: {len(duplicates)}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
