# Viper V4 Pro (00E6/00E5) 离线固件构建工具（中文完整说明）

> [!WARNING]
> **使用前必读 · 非官方 · 本批仅离线验证**　实验性固件研究工具，不是官方更新器。错刷可能造成鼠标或接收器永久失效，回滚不保证成功。普通调参无需刷固件。
> [完整风险和责任边界 / Read before use](DISCLAIMER.md) · [许可 / License](LICENSE) · [反馈 / Issues](https://github.com/qimosakuyu/ViperV4ProFirmwareTools/issues)
> Experimental firmware tools. The mouse or receiver can become permanently unusable. Recovery is not guaranteed. Offline checks only; no hardware validation.

> **下载前必看**：本仓库遵守零厂商专有分发原则，**Releases 中只放 SHA-256 校验文件，不提供现成 EXE**。请先从[雷蛇官方支持页](https://mysupport.razer.com)下载对应型号的原版升级器，再按下方 3 步命令在自己电脑上离线合成解锁包与回滚包。

> **开源致敬与原作者声明（重要）**
>
> - **原作者**：**Qiye-Theideamaker**
> - **原始仓库**：https://github.com/Qiye-Theideamaker/ViperV4Pro-OpenConfig (co-authors: Qiye-Theideamaker & loannes)
> - 本仓库并非原创逆向成果，核心技术工作（Viper V4 Pro Suit2.bin MCUboot 结构分析、Focus Pro 50K Gen-3 寄存器映射、40 拍 Frame Sync 锁相分析、Block_A102 板载掉电持久化架构及 PatchBuilderV7.cs）**全部归功于原作者 Qiye-Theideamaker**。
> - 本仓库原样保留原作者 `LICENSE`（个人非商业使用、必须清晰署名并保留原仓库链接、衍生作品同协议共享，严禁商用或去署名搬运）。

## 硬件与功能概览（源自原作者 v1.13.00 Persistent Livehook 融合版）

- **目标硬件**：Razer Viper V4 Pro（毒蝰 V4 Pro，有线 USB `0x00E5` / 无线接收器 `0x00E6`，Focus Pro 50K Gen-3 传感器，Chip ID `0x5A`）
- **官方基线**：`ViperV4Pro_00E600E5_FirmwareUpdater_v1.04.01_r1.exe`
- **核心能力**：
  - `0B:86` 实时寄存器读写钩子 + `Block_A102` 板载 Flash 掉电持久化（换电脑、关驱动照样生效）
  - Mode A–D 退出自动重放、独立传感器 FPS 锁定（含防掉帧保护，最高 16K 锁相或自由异步）
  - 40 脉冲帧同步 / 16K 锁频 / 自由异步、直线修正、禁用传感器休眠、CPI 降档控制
  - **着陆响应（Landing Response）**：默认原厂柔稳为 **02/20**（V4P 原厂柔稳），经典干脆为 **02/02**（V3P 干脆手感），极限裸感为 **00/00**（零阻尼）
  - **死区阈值（Deadzone）**：打 FPS 推荐关闭（`0x00`），仅玻璃垫或反光垫抖动时按需开启
- **配套调参软件**：推荐使用纯 C 单文件驱动 [ViperV4ProConfig](https://github.com/qimosakuyu/ViperV4ProConfig)（支持四档大白话一键预设与 1-DPI 精调），或直接使用原作者的 [ViperV4Pro-OpenConfig](https://github.com/Qiye-Theideamaker/ViperV4Pro-OpenConfig)。Gen-3 50K 传感器寄存器表与 PAW3950 完全不同，切勿混用 PAW3950 预设。

## 一眼看懂：四档一键预设怎么选？

| 定位标签 | 对应预设 | 一句话结论 |
| --- | --- | --- |
| **最省电** | **① V4P 原厂柔稳** | 保留原厂自适应降帧、休眠与 **02/20** 落地柔稳策略，续航 100% 等同官方原厂，玻璃垫/震动桌面最稳。 |
| **最兼顾（手感+续航）** | **② V3P 经典干脆** | 将着陆平滑切为 **02/02** 并关掉 CPI 降档，手感秒变毒蝰 V3 Pro 干脆味，不开 16K 高频，续航几乎不掉。 |
| **性能解放最强（锁相主力推荐）** | **③ 16K 极脆锁相** | 死区归零 + 关降档 + 拉满硬件分频器物理天花板 16,000 FPS（`b24:0x41 = 0x10`），跟枪均匀度与急停跟手度最强；无线掉电明显加快。 |
| **性能解放最强（破锁相裸感）** | **④ 自由异步裸感** | 着陆平滑归零（**00/00**）+ 死区归零 + 脱离 40 拍锁相（`b6:0x53 = 0x01`），起手原始冲劲最大；重拍鼠标落点可能微跳。 |

## 3 步离线构建与安全刷写（无需下载第三方 EXE）

1. **自备官方原版升级器**：从[雷蛇官方支持页](https://mysupport.razer.com)下载 `ViperV4Pro_00E600E5_FirmwareUpdater_v1.04.01_r1.exe`。
2. **本机离线合成解锁包与回滚包**：在仓库根目录执行 PowerShell 构建命令：
   ```powershell
   .\build_vv4pro_offline.ps1 -StockUpdaterExe "C:\path\to\ViperV4Pro_00E600E5_FirmwareUpdater_v1.04.01_r1.exe"
   ```
3. **核对 SHA-256 后谨慎测试（离线实验版）**：核对下方指纹一致后再按需测试（切勿拿唯一主力鼠标盲刷），测试时先关闭雷云（Razer Synapse）并直连主板 USB 口；刷完配合 [ViperV4ProConfig](https://github.com/qimosakuyu/ViperV4ProConfig) 调参。离线构建的 `StockRollback` 回滚包与官方原厂代码段逐字节一致（`physical_confirmation = false`，未做真机实测，实机降级与恢复需自行验证）。

## 本地离线构建产物校验和（SHA-256）

- **解锁包**：`ViperV4Pro_00E600E5_FirmwareUpdater_v1.13.00_livehook_persist.exe`
  - 大小：`7531030` Bytes
  - SHA-256：`f15490c52f1ae54f79214c03e972adcb76f9f34db514cbf6720c56cb3ef45813`
- **回滚包**：`ViperV4Pro_00E600E5_FirmwareUpdater_v1.13.99_StockRollback.exe`
  - 大小：`7530251` Bytes
  - SHA-256：`0630cc3abda08074032d9eebad760a34d3030359f7a04e8516d03d2365c34555`

## 常见问题（FAQ）

1. **为什么 Releases 里没有现成的 EXE？**  
   为尊重雷蛇专有固件版权与开源安全规范，本仓库不分发任何预打包 EXE，只提供开源补丁工具与 SHA-256 指纹，请用自备的官方原版升级器在本地合成并校验。
2. **为什么毒蝰 V4 Pro 锁相最高是 16K 而不是 20K？**  
   Focus Pro 50K Gen-3（芯片 ID `0x5A`）使用 `b24:0x41` 硬件分频器锁相到 16K 基准拍（`0x10`=16K `/1` 到顶，`0x11`=8K，`0x12`=4K，`0x13`=2K，`0x14`=1K），强写未定义字节会失锁；想突破 16K 锁相请直接使用 **④ 自由异步裸感**。
3. **刷完后如何退回官方原厂代码段？**  
   可以。离线构建脚本会同步生成 `ViperV4Pro_00E600E5_FirmwareUpdater_v1.13.99_StockRollback.exe` 回滚包，其内嵌官方原厂代码段已做离线字节与校验和核对（实机降级与恢复需自行验证，切勿拿唯一主力鼠标盲刷）。

更多中英对照寄存器详解与离线验证说明，见 [README.md](./README.md) 与 [USAGE_AND_FEATURES_ZH_EN.md](./USAGE_AND_FEATURES_ZH_EN.md)。

> **离线验证与风险底线（`physical_confirmation = false`）**：离线仿真与字节校验通过**不等于真机实测通过**。请务必同时生成并保留官方回滚包，切勿拿唯一主力鼠标盲刷未经真机验证的实验固件。

<!-- LEGAL-NOTICE:START -->
## 安全红线与免责声明 / Safety Redline & Disclaimer
- **刷前四项自检**：① 核对精确型号与 USB PID（严禁跨型号混刷）；② 校验文件 SHA-256；③ 备好原厂回滚包；④ 知晓刷写可能导致保修失效或设备变砖，风险自担。
- **非官方与零原厂二进制 / Non-Affiliation & No Binaries**：独立社区研究项目，与 Razer Inc. 无隶属关系，不含亦不分发任何受版权保护的原厂固件镜像；依据本仓 [LICENSE](LICENSE)（非商用许可）按原样（AS-IS）提供，反作弊与赛事合规由用户自负。
- **免费防骗 / Free & Anti-Scam**：完整源码与脚本均在 GitHub 免费获取，严禁商用与二手平台付费倒卖；作者不提供付费售后，请警惕二次打包篡改。
- **权利人通道与完整条款 / Contact & Full Terms**：权利人如有异议请通过 [GitHub Issues](https://github.com/qimosakuyu/ViperV4ProFirmwareTools/issues) 联系核实处理；完整条款见 [DISCLAIMER.md](https://github.com/qimosakuyu/qimosakuyu/blob/main/DISCLAIMER.md)。
<!-- LEGAL-NOTICE:END -->
