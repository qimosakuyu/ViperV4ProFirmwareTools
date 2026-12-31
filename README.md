# ViperV4ProFirmwareTools

> [!WARNING]
> **使用前必读 · 非官方 · 本批仅离线验证**　实验性固件研究工具，不是官方更新器。错刷可能造成鼠标或接收器永久失效，回滚不保证成功。普通调参无需刷固件。
> [完整风险和责任边界 / Read before use](DISCLAIMER.md) · [许可 / License](LICENSE) · [反馈 / Issues](https://github.com/qimosakuyu/ViperV4ProFirmwareTools/issues)
> Experimental firmware tools. The mouse or receiver can become permanently unusable. Recovery is not guaranteed. Offline checks only; no hardware validation.

> **2026-12-30 · 离线校验 / Offline only** · [本批文件与验证范围](OFFLINE.md) · [SHA-256](SHA256SUMS_OFFLINE.txt) · [JSON](offline-bundle.json)
> 未做真机刷写、掉电或恢复验收。仓库不分发厂商二进制。 / No device or recovery test; no vendor binaries.
> **证据边界 / Evidence Boundary**：本仓库当前只有离线反汇编、构建、仿真与文件校验证据；功能说明描述设计意图，不代表实体设备已生效。未完成独立真机验收前，不得宣称可刷写、可持久化、可降级或可恢复。


> [!CAUTION]
> **真机刷写状态 / Physical Flashing Status**：本仓库尚未完成实体设备刷写、功能读回、断电保持、唤醒稳定性及官方恢复验收。本文不提供经验证的刷写步骤；在独立真机验收完成前，请勿运行候选更新器或回滚器。

> **下载前必看 / Before Downloading**：本仓库遵守零厂商专有分发原则，**Releases 中只放 SHA-256 校验文件，不提供现成 EXE**。请先从[雷蛇官方支持页](https://mysupport.razer.com)下载对应型号的原版升级器，再按下方命令在自己电脑上离线合成解锁包与回滚包。

**ViperV4ProFirmwareTools 毒蝰 V4 Pro 固件解放与持久化工具箱**  
**ViperV4ProFirmwareTools — Razer Viper V4 Pro Gen-3 Firmware Unlock Toolkit**

> **完整中英使用说明与功能详解（含开/关对比 + 专业术语 + 大白话）**: 请阅读 [USAGE_AND_FEATURES_ZH_EN.md](./USAGE_AND_FEATURES_ZH_EN.md)  
> **Full Bilingual Usage & Feature Guide (ON/OFF + Technical + Plain Language)**: See [USAGE_AND_FEATURES_ZH_EN.md](./USAGE_AND_FEATURES_ZH_EN.md) | 中文技术说明见 [README.zh-CN.md](./README.zh-CN.md)

## 硬件与固件信息 / Hardware & Firmware Info

- **Model / 型号**: Razer Viper V4 Pro（毒蝰 V4 Pro，有线 USB 0x00E5 / 无线 0x00E6）
- **Sensor / 传感器**: Focus Pro 50K Gen-3 (Chip ID 0x5A)
- **Stock Base / 官方基线**: v1.04.01_r1（离线构建产物为 `v1.13.00_livehook_persist` 解锁包与 `v1.13.99_StockRollback` 回滚包）
- **Companion Driver / 配套驱动**: https://github.com/qimosakuyu/ViperV4ProConfig
- **License / 协议**: 原样保留原作者 Qiye-Theideamaker & loannes 的非商用/禁止转卖/署名协议（LICENSE）

## 开源致谢 / Upstream Attribution

- 本项目基于原作者 Qiye-Theideamaker & loannes（https://github.com/Qiye-Theideamaker/ViperV4Pro-OpenConfig）的开源固件补丁与 Gen-3 协议方案二次构建，原作者为 Qiye-Theideamaker & loannes，仅作离线打包与回滚包配套。致敬开源。
- Derived from original author Qiye-Theideamaker & loannes (https://github.com/Qiye-Theideamaker/ViperV4Pro-OpenConfig). All credit for the Focus Pro 50K Gen-3 protocol and livehook patch belongs to Qiye-Theideamaker & loannes.

## 核心解锁功能速览 / Key Features at a Glance

- **0B:86 实时 SPI 寄存器通道 / 0B:86 Livehook SPI Bridge**：离线补丁候选包含传感器 SPI 访问通道设计；实体设备是否接受该通道、驱动是否能稳定读写及跨模式行为均未完成真机验证。
- **板载 Flash 持久化 / Onboard Flash Persistence (Block_A102)**：候选包含 Block_A102 持久化写入路径；是否成功写入、断电后是否保持、跨电脑/驱动是否生效均未完成真机验收。不得把离线字段映射当作持久化保证。
- **帧同步 / 16K 锁频 / Frame Sync & 16K Presets**：源码与离线反汇编包含多档分频及异步模式映射；实体设备是否接受、实际采集帧率、同步精度、延迟与功耗变化均未测量。
- **独立传感器 FPS 设置候选 / Independent Sensor FPS Setting Candidate**：源码包含传感器帧率字段与驱动侧范围检查；原厂固件是否动态降频、设备是否接受设置及实际采样率均未完成真机验证，不承诺不会降频或防掉帧。
- **直线修正 / Angle Snapping**：源码包含对应寄存器设置路径；实体设备是否接受、滤波强度及轨迹变化均未实测，不作绘图或竞技表现承诺。
- **禁用传感器休眠 / Disable Sensor Rest Mode**: 打狙架点不动时，原厂鼠标过一会儿会让传感器打个盹，突然出人拉枪那一下会慢半拍。开了禁用休眠就是让传感器一直瞪大眼睛不睡觉，架枪秒拉最跟手；代价是无线掉电会明显变快。
- **CPI 降档控制候选 / CPI Downshift Control**：源码包含相关位域设置路径；实体设备是否执行、慢速跟踪与功耗变化均未实测，不提供使用推荐。
- **死区阈值 / Deadzone (Focus Pro 50K Gen-3)**：源码包含 `0x00` 等候选值；静止阈值、漂移抑制和微动响应均未完成真机测量，不提供 FPS 档位推荐。
- **着陆响应 / Landing Response (Focus Pro 50K Gen-3)**：源码映射若干落地响应候选值；实际恢复时间、落点变化和不同鼠标垫兼容性均未实测，不应在实体设备上尝试切档。

详细开/关效果、专业术语说明、大白话解读及中英离线构建与验证边界说明，请直接查看 [USAGE_AND_FEATURES_ZH_EN.md](./USAGE_AND_FEATURES_ZH_EN.md)。
### 一眼看懂：哪档最强、哪档最省电、哪档最兼顾？ / At a Glance: Strongest vs Battery vs Balanced

| 定位标签 / Role | 对应预设 / Preset | 一句话结论 / Why |
| --- | --- | --- |
| **最省电 / Best Battery** | **① V4P 原厂柔稳** | 保留原厂自适应降帧与休眠策略，续航、功耗与不同表面的稳定性均未完成独立真机测量；不作官方续航水平或最佳省电承诺。 |
| **参数折中候选 / Candidate Balance** | **② 低平滑参数候选** | 源码组合了较低落地平滑值与 CPI 降档设置；实际手感及续航差异未测量。 |
| **锁相分频候选 / Candidate Locked Divider** | **③ 16K 锁相参数候选** | 16K 是源码/反汇编推断的目标值；实际采样率、锁相效果、跟踪均匀度、延迟及无线功耗均未验证。 |
| **自由异步候选 / Candidate Free-Async** | **④ 自由异步参数候选** | 源码意图关闭部分平滑/同步字段；是否脱离锁相、轨迹是否变化、是否产生落点微跳均未实测。 |

### 为什么毒蝰 V4 Pro 锁相最高只有 16K（不像 V3 Pro 能写 20K / 13K）？ / Why 16K Max Instead of 20K?
- **芯片分频架构（静态分析）**：源码/反汇编显示 V3 Pro 与 V4 Pro 使用不同寄存器字段；V4 Pro 的 `b24:0x41` 被映射为候选分频控制。其时钟基准、物理分频能力与实体采样频率尚无硬件读回/频率测量佐证。
- **分频值解释（静态推断）**：源码/反汇编将 `b24:0x41` 的 `0x10`–`0x14` 映射为 16K/8K/4K/2K/1K 目标标签；该映射尚无硬件读回或频率测量佐证。未定义值的设备响应也未实测，不应尝试写入。
- **自由异步候选说明**：源码包含 `b6:0x53 = 0x01` 候选写入；传感器是否因此脱离锁相、实际运行频率及安全性均未验证。
- **English**: Unlike Viper V3 Pro's continuous period counter (`07:42`), Viper V4 Pro (Focus Pro 50K Gen-3, Chip ID `0x5A`) uses a power-of-2 divider (`b24:0x41`) locked to a 16K base clock (`0x10`=16K max `/1`, `0x11`=8K `/2`, `0x12`=4K `/4`, `0x13`=2K `/8`, `0x14`=1K `/16`). Writing an undefined value breaks PLL lock. Use **Preset 4 (Free Async Raw)** to uncap beyond 16K lock.


详细逐项对比（实际手感、适合游戏/垫子、背后 5 个寄存器参数、代价及中英双语步骤）见：[USAGE_AND_FEATURES_ZH_EN.md](./USAGE_AND_FEATURES_ZH_EN.md#5-四档一键手感预设彻底讲透不讲虚词全大白话--中英对照)

## 离线复现与校验（3 步本地合成） / 3-Step Offline Build

- **前置环境**：Windows PowerShell + .NET SDK（用于编译运行 `PatchBuilderV7.cs`）。
- **步骤 1（自备官方原版）**：前往[雷蛇官方支持页](https://mysupport.razer.com)搜索并下载 `ViperV4Pro_00E600E5_FirmwareUpdater_v1.04.01_r1.exe`。
- **步骤 2（本地合成解锁包与回滚包）**：
```powershell
.\build_vv4pro_offline.ps1 -StockUpdaterExe ".\ViperV4Pro_00E600E5_FirmwareUpdater_v1.04.01_r1.exe" -OutDir ".\out"
```
- **步骤 3（核对 SHA-256）**：对照 `release-checksums.json` 执行 `Get-FileHash ".\out\*.exe" -Algorithm SHA256`。

## 验证状态与使用边界 / Verification Status & Usage Boundary

- **当前状态**：本仓库目前只有离线反汇编、构建、仿真与文件校验证据；尚未完成对应型号的真机刷写、功能读回、断电保持、唤醒稳定性及官方恢复验收（如适用）。因此，当前不能宣称固件钩子已在实体设备生效，也不能承诺修改包或回滚包可被设备接受。
- **如何判定真机生效**：必须在精确型号、硬件版本、连接方式和固件版本均匹配的实体设备上完成刷写与读回验证，并保存原始日志和设备状态证据。仅凭驱动界面选项亮起、离线仿真或文件哈希一致，均不足以证明固件已生效。
- **雷云（Razer Synapse）兼容性**：当前没有足够的真机证据确认与雷云同时运行或切换时的行为；不要把未经验证的经验描述当作兼容性保证。
- **风险底线**：在真机刷写、异常恢复与官方回退路径完成独立验证前，不建议在唯一主力设备上尝试本仓库的实验候选。离线生成回退候选不等于设备一定接受降级。

<!-- LEGAL-NOTICE:START -->
## 安全红线与免责声明 / Safety Redline & Disclaimer
- **刷前四项自检**：① 核对精确型号与 USB PID（严禁跨型号混刷）；② 校验文件 SHA-256；③ 备好原厂回滚包；④ 知晓刷写可能导致保修失效或设备变砖，风险自担。
- **非官方与零原厂二进制 / Non-Affiliation & No Binaries**：独立社区研究项目，与 Razer Inc. 及 PixArt Imaging 无隶属关系，不含亦不分发任何受版权保护的原厂固件镜像；依据本仓 [LICENSE](LICENSE)（非商用许可）按原样（AS-IS）提供，反作弊与赛事合规由用户自负。
- **免费防骗 / Free & Anti-Scam**：完整源码与脚本均在 GitHub 免费获取，严禁商用与二手平台付费倒卖；作者不提供付费售后，请警惕二次打包篡改。
- **权利人通道与完整条款 / Contact & Full Terms**：权利人如有异议请通过 [GitHub Issues](https://github.com/qimosakuyu/ViperV4ProFirmwareTools/issues) 联系核实处理；完整条款见 [DISCLAIMER.md](https://github.com/qimosakuyu/qimosakuyu/blob/main/DISCLAIMER.md)。
<!-- LEGAL-NOTICE:END -->
