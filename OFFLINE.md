# ViperV4Pro · 2026-12-30 离线批次 / Offline inventory

未做真机验证。以下仅核对本批本地文件，不代表所有历史版本或其他构建环境。非官方项目，不提供厂商固件下载。

上游共同作者 **Qiye-Theideamaker & loannes** · [ViperV4Pro-OpenConfig](https://github.com/Qiye-Theideamaker/ViperV4Pro-OpenConfig)。保留署名与非商业限制，见 [LICENSE](LICENSE)。

| 文件 / File | Bytes | SHA-256 | 证据 / Evidence |
|---|---:|---|---|
| `ViperV4Pro_00E600E5_FirmwareUpdater_v1.13.00_livehook_persist.exe` | 7531030 | `f15490c52f1ae54f79214c03e972adcb76f9f34db514cbf6720c56cb3ef45813` | reference-match |
| `ViperV4Pro_00E600E5_FirmwareUpdater_v1.13.99_StockRollback.exe` | 7530251 | `0630cc3abda08074032d9eebad760a34d3030359f7a04e8516d03d2365c34555` | reference-match |

仅校验同名、同批次文件。PowerShell：`Get-FileHash -Algorithm SHA256 -LiteralPath 文件路径`。校验失败请停止使用。

**reference-match**：对应仓库既有 SHA-256，未在本轮重新构建。 / Matched the existing reference, not rebuilt in this round.

[本批清单](SHA256SUMS_OFFLINE.txt) · [机器可读记录](offline-bundle.json) · [仓库说明](README.md)
