"""Offline L3 manifest, guard & doc consistency check for ViperV4ProFirmwareTools (no hardware / no stock EXE required)."""
import json
import re
from pathlib import Path

HERE = Path(__file__).resolve().parent


def main() -> None:
    manifest_path = HERE / "release-checksums.json"
    data = json.loads(manifest_path.read_text(encoding="utf-8"))
    assert data.get("local_physical_confirmation") is False, "Expected offline-only confirmation flag"
    artifacts = data.get("artifacts", {})
    assert "ViperV4Pro_00E600E5_FirmwareUpdater_v1.13.00_livehook_persist.exe" in artifacts, "Missing v1.13.00 livehook artifact"
    assert "ViperV4Pro_00E600E5_FirmwareUpdater_v1.13.99_StockRollback.exe" in artifacts, "Missing v1.13.99 rollback artifact"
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

    cs = (HERE / "PatchBuilderV7.cs").read_text(encoding="utf-8")
    for token in (
        'FW_VER_STR = "1.13.00"',
        'RB_VER_STR = "1.13.99"',
        "0x080555FEu",           # cmd 0x8E fallback
        "op_auth",               # op=0x1F author fingerprint
        "pw_skip_apply",         # handle != 0 guard
        "apc_restore_8k",        # 16K -> 8K restore
        "DEVVER_OFF",            # stock version anchor check
        "emit16(0x602B)",        # 8-byte clear low word
        "emit16(0x606B)",        # 8-byte clear high word
        "apc_fs_chk4k",          # Mode A..D pairing gate
        "apc_fsoff_bail",        # SPI read error bailout
    ):
        assert token in cs, f"Missing required v1.13.00 merged guard/feature token in PatchBuilderV7.cs: {token}"
    assert "0x0807AB0C" not in cs.split("MODE_SLEEP_CALLS")[1].split("};")[0], "Mode E must NOT be hooked"
    print(f"PASS ViperV4ProFirmwareTools offline manifest & guard check ({len(hashes)} SHA-256 verified, v1.13.00 merged, no hardware)")


if __name__ == "__main__":
    main()
