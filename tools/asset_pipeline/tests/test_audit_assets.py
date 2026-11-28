import csv
import hashlib
import json
import subprocess
import sys
import tempfile
import unittest
from pathlib import Path

SCRIPT = Path(__file__).resolve().parents[1] / "audit_assets.py"


class AssetAuditTests(unittest.TestCase):
    def test_inventory_hash_duplicates_and_empty_files(self):
        with tempfile.TemporaryDirectory() as tmp:
            root = Path(tmp) / "source"
            out = Path(tmp) / "report"
            root.mkdir()
            (root / "character.bmd").write_bytes(b"model-data")
            (root / "copy.bmd").write_bytes(b"model-data")
            (root / "empty.ozt").write_bytes(b"")
            (root / "readme.txt").write_text("reference", encoding="utf-8")

            result = subprocess.run(
                [sys.executable, str(SCRIPT), str(root), "--out", str(out)],
                check=True, capture_output=True, text=True,
            )
            report = json.loads((out / "asset-inventory.json").read_text(encoding="utf-8"))
            self.assertEqual(report["file_count"], 4)
            self.assertEqual(report["category_counts"]["model_legacy"], 2)
            self.assertEqual(report["empty_files"], ["empty.ozt"])
            self.assertEqual(len(report["duplicate_content_groups"]), 1)
            expected = hashlib.sha256(b"model-data").hexdigest()
            self.assertEqual(report["duplicate_content_groups"][0]["sha256"], expected)

            with (out / "asset-inventory.csv").open(encoding="utf-8", newline="") as handle:
                rows = list(csv.DictReader(handle))
            self.assertEqual(len(rows), 4)
            self.assertIn("Inventoried 4 files", result.stdout)

    def test_no_hash_mode_and_symlink_exclusion(self):
        with tempfile.TemporaryDirectory() as tmp:
            root = Path(tmp) / "source"
            out = Path(tmp) / "report"
            root.mkdir()
            external = Path(tmp) / "outside.txt"
            external.write_text("outside", encoding="utf-8")
            (root / "inside.png").write_bytes(b"image")
            try:
                (root / "external-link.txt").symlink_to(external)
            except (OSError, NotImplementedError):
                pass

            subprocess.run(
                [sys.executable, str(SCRIPT), str(root), "--out", str(out), "--no-hash"],
                check=True, capture_output=True, text=True,
            )
            report = json.loads((out / "asset-inventory.json").read_text(encoding="utf-8"))
            self.assertFalse(report["sha256_enabled"])
            self.assertEqual(report["file_count"], 1)
            self.assertEqual(report["files"][0]["sha256"], "")


if __name__ == "__main__":
    unittest.main()
