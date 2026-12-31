# Historical Release integrity notice — ViperV4ProFirmwareTools

- **Status:** HOLD — historical metadata conflict
- **Affected tag:** `v1.09.00-checksums-20261222`
- **Audit reference:** DENIA-GITHUB-REPAIR-ALL / R1 independent evidence, captured 2026-12-31
- **Scope:** metadata reconciliation only; no assertion that either candidate digest identifies a safe or valid firmware artifact.

## Recorded discrepancy

| Source location | Release body assertion | Attached evidence |
|---|---|---|
| Release body line 7 / Unlock | 7,530,768 B; SHA-256 `6946aaaac973c02c630dd013104c72bbe373a5908d36ba0f3dc13cc31f093da2` | Attached `SHA256SUMS_PACKAGES.txt` line 1 for `ViperV4Pro_00E600E5_FirmwareUpdater_v1.09.00_livehook_persist.exe`: `aa1c2168e24751e755a3813b2fc05a528ee9cb36a462667f9caf338a9f673f6f` |

## Required handling

1. The existing Release, tag, body, and attached assets are preserved unchanged. This notice does not rewrite history.
2. Do not treat the Release body digest as a valid asset checksum until the raw asset bytes and complete checksum file have been independently re-fetched and hashed.
3. Where the attached evidence is a `SHA256SUMS_PACKAGES.txt` line, its value is the digest stated by that checksum file, not a directly computed executable digest.
4. Keep this tag on HOLD. This discrepancy does not prove that either binary is correct, flashable, recoverable, or safe.
5. Any corrected publication must use a new version/tag, fresh asset inventory, independently computed SHA-256 values, and an explicit supersession note. Do not overwrite or delete the historical Release.

## Evidence boundary

The values above reproduce the discrepancy recorded in the R1 evidence archive. They are not a fresh live re-fetch in this R2 commit. Before any release decision, independently re-read the current GitHub Release API response and download the exact raw assets to verify whether the conflict still exists.
