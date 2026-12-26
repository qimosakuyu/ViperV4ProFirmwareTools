"""Offline L3 manifest & doc consistency check for ViperV4ProFirmwareTools (no hardware / no stock EXE required)."""
import json
import re
from pathlib import Path

HERE = Path(__file__).resolve().parent


def main() -> None:
    manifest_path = HERE / "release-checksums.json"
    data = json.loads(manifest_path.read_text(encoding="utf-8"))
    assert data.get("local_physical_confirmation") is False, "Expected offline-only confirmation flag"
    raw = json.dumps(data)
    hashes = set(re.findall(r"\b[0-9a-fA-F]{64}\b", raw.lower()))
    assert len(hashes) >= 2, f"Expected >=2 SHA-256 entries, got {len(hashes)}"

    zh_readme = (HERE / "README.zh-CN.md").read_text(encoding="utf-8")
    zh_hashes = set(re.findall(r"\b[0-9a-fA-F]{64}\b", zh_readme.lower()))
    assert zh_hashes and zh_hashes.issubset(hashes), "README.zh-CN.md SHA-256 mismatch with release-checksums.json"

    usage = (HERE / "USAGE_AND_FEATURES_ZH_EN.md").read_text(encoding="utf-8")
    assert "ViperV4ProConfig" in usage, "USAGE guide must point to ViperV4ProConfig"
    assert "loannes" in usage, "USAGE guide must preserve upstream co-author loannes attribution"
    assert "100% unmodified official" not in usage, "Over-promising rollback wording still present"
    print(f"PASS ViperV4ProFirmwareTools offline manifest check ({len(hashes)} SHA-256 verified, no hardware)")


if __name__ == "__main__":
    main()
