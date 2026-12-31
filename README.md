# ViperV4ProFirmwareTools

> [!WARNING]
> **使用前必读 · 非官方 · 本批仅离线验证**　实验性固件研究工具，不是官方更新器。错刷可能造成鼠标或接收器永久失效，回滚不保证成功。普通调参无需刷固件。
> [完整风险和责任边界 / Read before use](DISCLAIMER.md) · [许可 / License](LICENSE) · [反馈 / Issues](https://github.com/qimosakuyu/ViperV4ProFirmwareTools/issues)
> Experimental firmware tools. The mouse or receiver can become permanently unusable. Recovery is not guaranteed. Offline checks only; no hardware validation.

> **2026-12-30 · 离线校验 / Offline only** · [本批文件与验证范围](OFFLINE.md) · [SHA-256](SHA256SUMS_OFFLINE.txt) · [JSON](offline-bundle.json)
> 未做真机刷写、掉电或恢复验收。仓库不分发厂商二进制。 / No device or recovery test; no vendor binaries.


> [!CAUTION]
> **刷写安全红线 / Flashing Safety Redline**：刷写前务必关闭 Synapse 与所有鼠标驱动，并用有线直连主板 USB 接口——**严禁点击左侧「接收器 / Dongle」页签更新，仅允许点击右侧「鼠标 / Mouse」页签更新**（本仓库仅修改鼠标本体固件，误刷接收器极易导致无线接收器变砖）。进度到达 100% 后直接关闭更新器即可。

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

- **0B:86 实时 SPI 寄存器通道 / 0B:86 Livehook SPI Bridge**: 官方固件把传感器很多隐藏开关锁死了，不让软件改。刷入实验固件会提供一条供配套轻量纯 C 驱动使用的实时 SPI 寄存器访问通道；不想玩了直接双击回滚包，可运行配套回滚包刷回离线校验一致的原厂代码段（未做真机实测）。
- **板载 Flash 掉电持久化 / Onboard Flash Persistence (Block_A102)**: 普通改寄存器关机就没了；开了板载持久化就是直接写进鼠标肚子里，去网吧、换电脑、彻底关掉驱动，你的魔改参数照样全生效。想试手感时先别写 Flash，试满意了再点保存。
- **40 脉冲帧同步 / 16K 锁频 / 自由异步 / Frame Sync, 16K Lock & Free Async**: 原厂鼠标为了省电，你手慢下来时传感器会偷偷降帧，突然甩枪那一瞬间偶尔会有轻微滞后感。开了帧同步或 16K 锁频就是让传感器一直保持满血高帧率待命，急停微调更脆；关了/恢复原厂就更省电。
- **独立传感器 FPS 锁定（含防掉帧保护） / Independent Sensor FPS Override (with Guard)**: 可以自己定传感器每秒拍多少张路面照片，不用非得拉满 16K 费电，也不会被原厂乱降频。驱动自带保护，不让你把帧率设得比回报率还低，防止出现假高回报率空包。
- **直线修正 / Angle Snapping**: 开了以后系统会帮你把歪一点的横线/竖线强行掰直，适合绘图或只拉纯水平线；但打 FPS 精细跟枪和斜着拉枪时会感觉被吸附发黏，竞技玩家默认关掉。
- **禁用传感器休眠 / Disable Sensor Rest Mode**: 打狙架点不动时，原厂鼠标过一会儿会让传感器打个盹，突然出人拉枪那一下会慢半拍。开了禁用休眠就是让传感器一直瞪大眼睛不睡觉，架枪秒拉最跟手；代价是无线掉电会明显变快。
- **CPI 降档控制 / CPI Downshift Control**: 防止传感器在慢速微调时自己悄悄换挡导致手感忽快忽慢。追求极致一致手感的玩家建议禁用降档；日常使用保持原厂即可。
- **死区阈值 / Deadzone (Focus Pro 50K Gen-3)**: 死区就是把特别小的手抖直接当成没动。除非你的鼠标垫反光太强导致手不动光标自己颤，否则打 FPS 一定要关掉（0x00），这样极细微的拉枪才不会发涩。
- **着陆响应 / Landing Response (Focus Pro 50K Gen-3)**: 专门管抬起鼠标再放回垫子那一瞬间的手感。觉得抬鼠放下时准星会咯噔跳一下的，可以切档试试；平时没异常就保持 **02/20（V4P 原厂柔稳）**；**00/00** 为零阻尼极限裸感。

详细开/关效果、专业术语说明、大白话解读及中英刷写/回滚步骤，请直接查看 [USAGE_AND_FEATURES_ZH_EN.md](./USAGE_AND_FEATURES_ZH_EN.md)。
### 一眼看懂：哪档最强、哪档最省电、哪档最兼顾？ / At a Glance: Strongest vs Battery vs Balanced

| 定位标签 / Role | 对应预设 / Preset | 一句话结论 / Why |
| --- | --- | --- |
| **最省电 / Best Battery** | **① V4P 原厂柔稳** | 保留原厂自适应降帧与休眠策略，续航 100% 等同官方原厂最长水平，玻璃垫/震动桌面最稳。 |
| **最兼顾（手感+续航）/ Best Balance** | **② V3P 经典干脆** | 去掉 V4 Pro 发黏的厚重落地平滑（02/02）并关掉 CPI 降档，手感秒变毒蝰 V3 Pro 干脆味，同时不开 16K 高频，续航几乎不掉。 |
| **性能解放最强（锁相天花板·主力推荐）/ Strongest Locked** | **③ 16K 极脆锁相** | 死区归零 + 关降档 + 拉满芯片锁相物理天花板 16,000 FPS，长跟枪均匀度与急停跟手度综合最强；代价是无线掉电明显加快。 |
| **性能解放最强（破锁相原始冲劲）/ Strongest Raw Uncapped** | **④ 自由异步裸感** | 拆光全部落地平滑（00/00）、死区（0）与 40 拍锁相框（b6:53=0x01），脱离 16K 锁相限制，起手原始冲劲最大；代价是重拍鼠标落点可能微跳、慢速跟枪均匀度略低于 ③ 档。 |

### 为什么毒蝰 V4 Pro 锁相最高只有 16K（不像 V3 Pro 能写 20K / 13K）？ / Why 16K Max Instead of 20K?
- **芯片硬件分频架构决定**：毒蝰 V3 Pro（PAW3950）暴露的是连续周期计数器 `07:42`，调数字就能凑出 13K（`0x1A`）或 20K（`0x11`）；而毒蝰 V4 Pro（Focus Pro 50K Gen-3，芯片 ID `0x5A`）彻底取消了 `07:42`，改为原厂 40 拍 `125 µs` 硬件脉冲锁相分频器 `b24:0x41`。
- **16K 已是分频器 `/1` 物理封顶**：`b24:0x41` 仅支持 16K 基准拍的 2 的幂次整数分频——`0x10` = 16K（/1 到顶）、`0x11` = 8K（/2）、`0x12` = 4K（/4）、`0x13` = 2K（/8）、`0x14` = 1K（/16）。硬件上既算不出 13K，也没有 20K 分频档；强写未定义字节（如 `0x0F`）只会导致锁相环失锁、光标乱跳。
- **想突破 16K 锁相上限怎么选**：直接选 **④ 自由异步裸感**，关闭锁相环并写入 `b6:0x53 = 0x01`，让传感器脱离 16K 锁相框自由运行（不虚标假 20K）。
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
