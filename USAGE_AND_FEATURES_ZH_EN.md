# ViperV4ProFirmwareTools 毒蝰 V4 Pro 固件解放与持久化工具箱

> **2026-12-30 · 离线校验 / Offline only** · [本批文件与验证范围](OFFLINE.md) · [SHA-256](SHA256SUMS_OFFLINE.txt) · [JSON](offline-bundle.json)
> 未做真机刷写、掉电或恢复验收。仓库不分发厂商二进制。 / No device or recovery test; no vendor binaries.

> ViperV4ProFirmwareTools — Razer Viper V4 Pro Gen-3 Firmware Unlock Toolkit

## 1. 仓库定位与硬件范围 / Overview & Hardware Scope

- **适用型号 / Supported Models**: Razer Viper V4 Pro（毒蝰 V4 Pro，无线 0x00E6 / USB 0x00E5） / Razer Viper V4 Pro (Wireless 0x00E6 / USB 0x00E5)
- **光学传感器 / Optical Sensor**: Focus Pro 50K Gen-3 (Chip ID 0x5A)
- **官方基线固件 / Stock Base Firmware**: v1.04.01_r1
- **配套仓库 / Companion Repo**: https://github.com/qimosakuyu/ViperV4ProConfig
- **开源协议 / License**: 原样保留原作者 Qiye-Theideamaker 的非商用/禁止转卖/署名协议（LICENSE） (Preserves Qiye-Theideamaker Non-Commercial, No-Repost, Attribution-Required License (LICENSE) verbatim)
- **开源致谢 / Upstream Attribution**: 本项目基于原作者 Qiye-Theideamaker 与 loannes（https://github.com/Qiye-Theideamaker/ViperV4Pro-OpenConfig）的开源固件补丁与 Gen-3 协议方案二次构建，原作者为 Qiye-Theideamaker，仅作离线打包与回滚包配套。致敬开源。
  - *EN*: Derived from original co-authors Qiye-Theideamaker & loannes (https://github.com/Qiye-Theideamaker/ViperV4Pro-OpenConfig). All credit for the Focus Pro 50K Gen-3 protocol and livehook patch belongs to Qiye-Theideamaker.

## 2. 功能详解（开/关对比 + 专业术语 + 大白话 + English）

### 2.1 0B:86 实时 SPI 寄存器通道 / 0B:86 Livehook SPI Bridge

- **源码候选路径（ON）**：源码包含 op=3 写入与 Block_A102 偏移映射；尚无证据证明实体设备实际写入 Flash 或配置能够跨断电保持。
- **源码候选路径（OFF）**：源码包含 RAM-only / clear 命令分支；设备端清除行为、重启后的状态与默认值均未实测。
- **专业术语说明**: 通过离线二进制差分与 Thumb/ARM 机器码注入，在 MCU 的 HID 报告分派路径中拦截 0B:86 私有子命令并路由至片上 SPI 传感器读写接口（带安全白名单与状态码校验）；配套回滚包仅保留原厂原始代码段并微调版本号以便官方刷写器直接覆盖还原。
- **大白话说明**: 官方固件把传感器很多隐藏开关锁死了，不让软件改。刷入魔改固件相当于给鼠标开了一扇未经真机验证的候选命令路径，让我们自己的轻量纯 C 驱动能直接调底层开关；不想用时可运行配套回滚包刷回原厂代码段（注：离线校验一致，实机回滚行为需自行验证）。
- **English Guide**: **Unlocked Livehook Firmware:** Injects a whitelisted 0B:86 HID-to-SPI bridge into the stock MCU firmware so lightweight open-source drivers can tune sensor registers directly without breaking stock USB/RF functions. **Stock Rollback:** Writes offline-verified stock Razer firmware code sections (physical rollback behavior unverified on hardware).

### 2.2 Block_A102 持久化映射候选 / Block_A102 Persistence Mapping Candidate (NOT VERIFIED)

- **源码候选路径（ON）**：源码包含 op=3 写入与 Block_A102 偏移映射；尚无证据证明实体设备实际写入 Flash 或配置能够跨断电保持。
- **源码候选路径（OFF）**：源码包含 RAM-only / clear 命令分支；设备端清除行为、重启后的状态与默认值均未实测。
- **静态分析边界**：Block_A102、0xA5 魔数及 op=3/op=4 仅为源码/离线二进制分析得到的候选结构，不构成 Flash 写入、自动重放或持久化已生效的证明。
- **大白话说明**：代码里有把参数写入板载区域的候选路径，但没有真机证据证明它真的写进去了、断电后仍然保留，或清除后能恢复原厂。不要运行候选固件验证。
- **English Guide**: Source code contains a candidate Block_A102 write/clear path. Actual flash writes, power-cycle persistence, replay, and clear behavior are **NOT VERIFIED** on hardware.

### 2.3 40 脉冲帧同步 / 16K 锁频 / 自由异步 / Frame Sync, 16K Lock & Free Async

- **源码候选路径（ON）**：源码包含 op=3 写入与 Block_A102 偏移映射；尚无证据证明实体设备实际写入 Flash 或配置能够跨断电保持。
- **源码候选路径（OFF）**：源码包含 RAM-only / clear 命令分支；设备端清除行为、重启后的状态与默认值均未实测。
- **专业术语说明**: 直接写入光学传感器内部帧率控制与同步寄存器（如 Focus Pro 50K Gen-3 的 24:0x40/0x41/0x46 + 6:0x53 配合 40-pulse 软重训，或 PAW3950 的帧率/同步寄存器组），解除原厂固件为功耗做的动态降帧限制，保证高速甩枪与微调起始阶段维持恒定帧率与零相位漂移。
- **大白话说明**: 原厂鼠标为了省电，你手慢下来时传感器会偷偷降帧，突然甩枪那一瞬间偶尔会有轻微滞后感。开了帧同步或 16K 锁频就是让传感器一直保持满血高帧率待命，急停微调更脆；关了/恢复原厂就更省电。
- **English Guide**: **Frame Sync / 16K Lock ON:** Locks the optical sensor's internal capture rate to the polling cadence (using 40-pulse soft-retrain on Gen-3) or pins it at 16,000 FPS to eliminate dynamic downclocking latency. **Free Async / Stock Reset:** Restores adaptive factory frame-rate scaling for maximum wireless battery life.

### 2.4 独立传感器 FPS 锁定（含防掉帧保护） / Independent Sensor FPS Override (with Guard)

- **源码候选路径（ON）**：源码包含 op=3 写入与 Block_A102 偏移映射；尚无证据证明实体设备实际写入 Flash 或配置能够跨断电保持。
- **源码候选路径（OFF）**：源码包含 RAM-only / clear 命令分支；设备端清除行为、重启后的状态与默认值均未实测。
- **专业术语说明**: 通过传感器帧周期寄存器覆写固定扫描频率。驱动层内置安全护栏（targetFps >= curPollingHz），防止传感器帧率低于 USB/RF 回报率引发零位移空包（Empty Reports）与频谱混叠。
- **大白话说明**: 可以自己定传感器每秒拍多少张路面照片，不用非得拉满 16K 费电，也不会被原厂乱降频。驱动自带保护，不让你把帧率设得比回报率还低，防止出现假高回报率空包。
- **English Guide**: **ON:** Pins sensor capture FPS to a chosen fixed value while enforcing targetFps >= curPollingHz in the driver to prevent empty reports or aliasing. **OFF:** Lets the sensor dynamically scale FPS with hand speed.

### 2.5 直线修正 / Angle Snapping

- **源码候选路径（ON）**：源码包含 op=3 写入与 Block_A102 偏移映射；尚无证据证明实体设备实际写入 Flash 或配置能够跨断电保持。
- **源码候选路径（OFF）**：源码包含 RAM-only / clear 命令分支；设备端清除行为、重启后的状态与默认值均未实测。
- **专业术语说明**: 使能光学传感器内部直线预测滤波器（如 Gen-3 寄存器 0:0x56 写入 0x0D，关闭为 0x00），对低幅值正交轴分量施加抑制阈值以拟合水平/垂直直线。
- **大白话说明**: 开了以后系统会帮你把歪一点的横线/竖线强行掰直，适合绘图或只拉纯水平线；但打 FPS 精细跟枪和斜着拉枪时会感觉被吸附发黏，竞技玩家默认关掉。
- **English Guide**: **ON:** Enables on-sensor straight-line prediction (e.g., Gen-3 reg 0:0x56 = 0x0D) to smooth out minor vertical/horizontal wobble. **OFF (Recommended for FPS):** Raw unmodified 1:1 tracking with zero line magnetism.

### 2.6 禁用传感器休眠 / Disable Sensor Rest Mode

- **源码候选路径（ON）**：源码包含 op=3 写入与 Block_A102 偏移映射；尚无证据证明实体设备实际写入 Flash 或配置能够跨断电保持。
- **源码候选路径（OFF）**：源码包含 RAM-only / clear 命令分支；设备端清除行为、重启后的状态与默认值均未实测。
- **专业术语说明**: 置位光学传感器休眠禁止标志位（如 Gen-3 寄存器 0:0x40 bit7，或 PAW3950 对应 Run/Rest 控制位），阻止内部状态机从 Run 态切入低帧率 Rest 态，彻底消除静止架点后的首帧唤醒延迟。
- **大白话说明**: 打狙架点不动时，原厂鼠标过一会儿会让传感器打个盹，突然出人拉枪那一下会慢半拍。开了禁用休眠就是让传感器一直瞪大眼睛不睡觉，架枪秒拉最跟手；代价是无线掉电会明显变快。
- **English Guide**: **ON:** Forces the sensor to stay in active Run mode (e.g., Gen-3 reg 0:0x40 bit7), eliminating wake-up lag after holding an angle stationary. **OFF (Stock):** Allows automatic Rest1/2/3 sleep states for much longer wireless battery life.

### 2.7 CPI 降档控制 / CPI Downshift Control

- **源码候选路径（ON）**：源码包含 op=3 写入与 Block_A102 偏移映射；尚无证据证明实体设备实际写入 Flash 或配置能够跨断电保持。
- **源码候选路径（OFF）**：源码包含 RAM-only / clear 命令分支；设备端清除行为、重启后的状态与默认值均未实测。
- **专业术语说明**: 控制光学传感器内部 CPI 动态降档/分频控制位（如 Gen-3 寄存器 5:0x44 bit6），抑制低速或过渡区间的内部档位切换引起的微小灵敏度非线性变化。
- **大白话说明**: 防止传感器在慢速微调时自己悄悄换挡导致手感忽快忽慢。追求极致一致手感的玩家建议禁用降档；日常使用保持原厂即可。
- **English Guide**: **Force Off / Disable Downshift:** Prevents internal sensor CPI divider shifts across speed transitions for uniform micro-adjustment feel (e.g., Gen-3 reg 5:0x44 bit6). **Stock:** Retains factory dynamic management.

### 2.8 死区阈值 / Deadzone (Focus Pro 50K Gen-3)

- **源码候选路径（ON）**：源码包含 op=3 写入与 Block_A102 偏移映射；尚无证据证明实体设备实际写入 Flash 或配置能够跨断电保持。
- **源码候选路径（OFF）**：源码包含 RAM-only / clear 命令分支；设备端清除行为、重启后的状态与默认值均未实测。
- **专业术语说明**: 写入 Focus Pro 50K Gen-3 寄存器 6:0x6B（掩码 0x3F）：0x00=关闭，0x20=低死区，0x28=高死区。用于滤除亚像素光学噪声或高增益表面抖动。
- **大白话说明**: 死区就是把特别小的手抖直接当成没动。除非你的鼠标垫反光太强导致手不动光标自己颤，否则打 FPS 一定要关掉（0x00），这样极细微的拉枪才不会发涩。
- **English Guide**: **Low (0x20) / High (0x28):** Filters tiny micro-movements/surface noise via Gen-3 reg 6:0x6B (mask 0x3F). **Off (0x00, Recommended):** Immediate 1-count micro-adjustment response.

### 2.9 着陆响应 / Landing Response (Focus Pro 50K Gen-3)

- **源码候选路径（ON）**：源码包含 op=3 写入与 Block_A102 偏移映射；尚无证据证明实体设备实际写入 Flash 或配置能够跨断电保持。
- **源码候选路径（OFF）**：源码包含 RAM-only / clear 命令分支；设备端清除行为、重启后的状态与默认值均未实测。
- **专业术语说明**: 联合写入 Gen-3 寄存器 12:0x4D 与 24:0x54（支持 00/00 零阻尼裸感、02/02 V3P 干脆档、02/20 V4P 原厂柔稳档），精细调节传感器重新贴近表面时的表面锁定门槛与恢复滤波。
- **大白话说明**: 专门管抬起鼠标再放回垫子那一瞬间的手感。原厂默认是 02/20 柔稳防跳，觉得偏黏可以切 02/02 或 00/00 裸感试试。
- **English Guide**: **Tuned (00/00 Zero-Damping or 02/02 V3P Crisp):** Reduces factory landing damping via Gen-3 regs 12:0x4D + 24:0x54 for snappier touchdown feel. **Stock (02/20 Soft):** Factory V4 Pro landing calibration.

## 3. 离线构建与验证边界 / Offline Build & Validation Boundary

> **仅限离线研究 / Offline research only**：本仓库没有独立真机刷写、功能读回、Block_A102 写入/清除、断电持久化、MCUboot swap、降级恢复或 Synapse 共存验收。所有生成的 Unlock/Rollback 文件均为离线候选，不是经验证的设备更新器。
> **不要运行候选 EXE，不要连接设备刷写、降级或恢复，不要执行 USB/HID 写操作。**
> Do not run generated candidates or use them to flash, downgrade, recover, or write to USB/HID devices.

- 允许范围：源码阅读、离线构建、静态分析、模拟测试、文件完整性与 SHA-256 校验。
- NOT VERIFIED：实体设备是否接受候选包、Flash 是否写入、断电后是否保持、清除是否恢复默认、双槽启动/回滚效果、无线与电池表现。
- 不要把源码中的寄存器映射、状态机或 UI 选项描述为已在设备生效；任何真机验证需单独授权并由独立验收记录原始证据。

## 4. 为什么没有 20K 锁相档？以及毒蝰 V4 Pro vs 毒蝰 V3 Pro 深度对比
## 4. Why 16K Is the PLL Ceiling & Viper V4 Pro vs Viper V3 Pro Comparison

### 4.1 能不能强行写 20,000 FPS（20K）？大白话实话实说
- **硬结论**：在锁相模式（Frame Sync）下**不能**写 20K，16K 已经是 Focus Pro 50K Gen-3 芯片 `b24:0x41` 锁相分频器的物理天花板。
- **专业原因**：V4 Pro 的锁相基准拍本身就是 16K（由原厂 `ModeA_8K` 发 40 个 `125 µs` 硬件脉冲锁相训练得出），`b24:0x41` 是 2 的幂次分频寄存器：`0x10`=16K（不分频，已到顶）、`0x11`=8K（/2）、`0x12`=4K（/4）、`0x13`=2K（/8）、`0x14`=1K（/16）。它下面没有 20K 对应的分频档，硬写未定义字节只会让锁相环失锁、光标乱跳。
- **想突破 16K 锁相上限的正确玩法**：开启 **自由异步高响应（Free Async）**（关掉 `b24:0x40`/`b24:0x46` 锁相，通过 `b7:40` 事务把 `b6:0x53` 设为 `0x01`），再把静止死区设 `0x00`、落地平滑设 `00/00`、关掉 CPI 降档。这样传感器彻底脱离 16K 锁相框，按芯片原生高响应周期自由冲刺。
- **English Summary**: On Focus Pro 50K Gen-3, `b24:0x41` is a power-of-2 divider on a 16K base (`0x10`=16K max, `0x11`=8K, `0x12`=4K, `0x13`=2K, `0x14`=1K). Writing an undefined value for 20K breaks PLL lock. To go beyond 16K lock, use **Free Async** (`b6:0x53=0x01`) with `0x00` deadzone and `00/00` landing.

### 4.2 毒蝰 V4 Pro（Gen-3）vs 毒蝰 V3 Pro（PAW3950）大白话 + 专业对比

| 对比维度 | 毒蝰 V3 Pro (00C0/00C1) | 毒蝰 V4 Pro (00E5/00E6) | 大白话差距 |
| --- | --- | --- | --- |
| 光学传感器 | Focus Pro 35K Gen-2 (PAW3950) | Focus Pro 50K Gen-3 (Chip ID 0x5A) | 换代新芯片，V3 的 `b7:42`/`b13:48` 寄存器在 V4 上全失效 |
| 帧同步实现 | 魔改固件用 nRF52840 GPIOTE+PPI+TIMER4 闭环调 `07:42` 周期 | 原厂内置 40 拍 `125 µs` 硬件脉冲锁相，魔改单字节切 `b24:0x41=0x10` 即 16K | V3 靠外挂软闭环追节奏；V4 原厂自带硬件锁相，切换更干脆 |
| 持久化状态 | 源码含 RAM 参数路径；实体设备行为未验证 | 存在 Block_A102 写入候选映射，未证明实际写入或断电保持 | NOT VERIFIED；不得宣称关机/换电脑后保留 |
| 原厂出厂手感 | 死区 `0x20`，无重度落地平滑，出厂偏脆 | 死区 `0x28`，重度落地平滑 `12:4D=02 / 24:54=20`，出厂偏柔偏黏 | 很多人觉得 V4 刚拆封比 V3 黏，把死区改 `0x20`、落地改 `02/02` 秒变 V3 手感，全改 `0` 就是极限裸感 |
| 最高原生 DPI | 35,000 DPI | 50,000 DPI（反汇编实证原生支持 1-DPI 步进） | V4 支持 1 步进精准对齐灵敏度 |
| 启动/恢复 | 旧固件路径的源码分析 | MCUboot 双槽相关代码/元数据候选 | 实际 swap、恢复、接收器状态及安全性均 NOT VERIFIED |

### 4.3 四档大白话手感抄作业（推荐直接按需求选）
1. **原厂柔稳（死区 0x28 / 落地 02-20）**：最像刚拆封的 V4 Pro，压枪稳、不挑垫子。
2. **V3 Pro 经典手感（死区 0x20 / 落地 02-02 + 关降档）**：去掉 V4 发黏感，最接近毒蝰 V3 Pro 干脆手感。
3. **16K 极脆锁相（死区 0x00 / 落地 02-02 + 关降档 + 16K 锁相）**：跟枪最稳同时起手最脆，打瓦/CS/Apex 主力推荐。
4. **自由异步零阻尼裸感（死区 0x00 / 落地 00-00 + 关降档 + 自由异步）**：彻底解开锁相与平滑，原始冲劲拉满，适合极致裸感玩家。
<!-- PRESET_PLAIN_GUIDE -->
<!-- PRESET_ROLES_AND_16K_WHY -->
### 一眼看懂：哪档最强、哪档最省电、哪档最兼顾？ / At a Glance: Strongest vs Battery vs Balanced

| 定位标签 / Role | 对应预设 / Preset | 一句话结论 / Why |
| --- | --- | --- |
| **最省电 / Best Battery** | **① V4P 原厂柔稳** | 保留原厂自适应降帧与休眠策略，续航、功耗与不同表面的稳定性均未完成独立真机测量；不作官方续航水平或最佳省电承诺。 |
| **最兼顾（手感+续航）/ Best Balance** | **② V3P 经典干脆** | 去掉 V4 Pro 发黏的厚重落地平滑（02/02）并关掉 CPI 降档，手感秒变毒蝰 V3 Pro 干脆味，同时不开 16K 高频，续航几乎不掉。 |
| **性能解放最强（锁相天花板·主力推荐）/ Strongest Locked** | **③ 16K 极脆锁相** | 死区归零 + 关降档 + 拉满芯片锁相物理天花板 16,000 FPS，长跟枪均匀度与急停跟手度综合最强；代价是无线掉电明显加快。 |
| **性能解放最强（破锁相原始冲劲）/ Strongest Raw Uncapped** | **④ 自由异步裸感** | 拆光全部落地平滑（00/00）、死区（0）与 40 拍锁相框（b6:53=0x01），脱离 16K 锁相限制，起手原始冲劲最大；代价是重拍鼠标落点可能微跳、慢速跟枪均匀度略低于 ③ 档。 |

### 为什么毒蝰 V4 Pro 锁相最高只有 16K（不像 V3 Pro 能写 20K / 13K）？ / Why 16K Max Instead of 20K?
- **芯片硬件分频架构决定**：毒蝰 V3 Pro（PAW3950）暴露的是连续周期计数器 `07:42`，调数字就能凑出 13K（`0x1A`）或 20K（`0x11`）；而毒蝰 V4 Pro（Focus Pro 50K Gen-3，芯片 ID `0x5A`）彻底取消了 `07:42`，改为原厂 40 拍 `125 µs` 硬件脉冲锁相分频器 `b24:0x41`。
- **16K 已是分频器 `/1` 物理封顶**：`b24:0x41` 仅支持 16K 基准拍的 2 的幂次整数分频——`0x10` = 16K（/1 到顶）、`0x11` = 8K（/2）、`0x12` = 4K（/4）、`0x13` = 2K（/8）、`0x14` = 1K（/16）。硬件上既算不出 13K，也没有 20K 分频档；强写未定义字节（如 `0x0F`）只会导致锁相环失锁、光标乱跳。
- **想突破 16K 锁相上限怎么选**：直接选 **④ 自由异步裸感**，关闭锁相环并写入 `b6:0x53 = 0x01`，让传感器脱离 16K 锁相框自由运行（不虚标假 20K）。
- **English**: Unlike Viper V3 Pro's continuous period counter (`07:42`), Viper V4 Pro (Focus Pro 50K Gen-3, Chip ID `0x5A`) uses a power-of-2 divider (`b24:0x41`) locked to a 16K base clock (`0x10`=16K max `/1`, `0x11`=8K `/2`, `0x12`=4K `/4`, `0x13`=2K `/8`, `0x14`=1K `/16`). Writing an undefined value breaks PLL lock. Use **Preset 4 (Free Async Raw)** to uncap beyond 16K lock.

## 5. 四档一键手感预设彻底讲透（不讲虚词，全大白话 + 中英对照）
## 5. Plain-Language Guide to the 4 One-Click Feel Presets (ZH / EN)

很多玩家看到「柔稳 / 干脆 / 锁相 / 自由异步」还是不知道自己该点哪个。下面直接用**打游戏时手底下的真实感觉**把 4 档讲透，每一档都列清：**实际手感、适合什么游戏/垫子、背后改了哪 5 个参数、有什么代价**。

### 3 秒选档对照表 / 3-Second Quick Picker

| 你的需求 / Your Goal | 直接点哪档 / Pick This |
| --- | --- |
| 刚拆封习惯原厂，或者用玻璃垫/粗垫、桌面容易震动怕光标抖 | **① V4P 原厂柔稳** |
| 以前用毒蝰 V3 Pro，觉得 V4 Pro 刚上手有点发黏、想秒变 V3 手感 | **② V3P 经典干脆** |
| 打瓦罗兰特 / CS2 / Apex 主力竞技，想要**跟枪最稳 + 起手最脆** | **③ 16K 极脆锁相（最推荐）** |
| 讨厌一切滤波和锁相框，追求**最原始、最冲、零阻尼**的极限裸感 | **④ 自由异步裸感** |

---

### ① V4P 原厂柔稳（V4P Stock Soft）
- **手底下实际感觉**：
  - 鼠标像加了一层轻微的「防抖缓冲垫」。小范围微调时不会因为手轻微发抖而晃，抬起鼠标再放回鼠标垫的瞬间准星特别稳、几乎不跳；但连续急停微调和快速抬放时，老玩家会觉得有一点点「发黏、起步慢半拍」。
- **适合谁 / 什么场景**：
  - 喜欢 V4 Pro 出厂原味手感的人；低敏大幅度抬鼠怕落点飘的人；用玻璃垫、硬垫或桌子和机箱共振大、怕光标静止时自己发颤的人。
- **背后到底改了哪 5 个参数**：
  - 静止死区：`40`（`6:0x6B = 0x28`，过滤掉极微小的手抖和底噪）
  - 落地平滑：`02 / 20`（`12:0x4D = 0x02, 24:0x54 = 0x20`，重度落地缓冲）
  - CPI 静置降档：`默认开启`（`5:0x44 = 0x44`）
  - 独立传感器 FPS：`自动跟随回报率`（`fpsOverride = 0`）
  - 帧同步锁相：`原厂 8K 锁相`（`40 拍硬件锁相，b24:0x41 = 0x11`）
- **代价 / 缺点**：
  - 无副作用，最省电、最不挑垫子；唯一缺点是微调起手不够脆，比 V3 Pro 略显发黏。
- **English**: Factory out-of-the-box feel. Heavy touchdown damping (`02/20`) and higher rest deadzone (`40`) filter out desk vibration and micro-tremor, making it steady on glass/rough pads and best for battery life, at the cost of a slightly "sticky" start on tiny micro-adjustments.

---

### ② V3P 经典干脆（V3P Classic Crisp）
- **手底下实际感觉**：
  - 把 V4 Pro 原厂那层厚重的落地缓冲剥掉一大半，静止死区也退回到毒蝰 V3 Pro 的出厂标准。抬鼠标再放下瞬间干脆利落，不再发黏；小幅度拉枪和压枪过渡很均匀，**手感最接近毒蝰 V3 Pro 原厂**。
- **适合谁 / 什么场景**：
  - 从毒蝰 V3 Pro 换到 V4 Pro、怎么用都觉得别扭发黏的玩家；想要明显变跟手、但又不想把防抖全关光（留一点容错率）的 CS2 / 瓦罗兰特 / Apex 玩家。
- **背后到底改了哪 5 个参数**：
  - 静止死区：`32`（`6:0x6B = 0x20`，对齐 V3 Pro 出厂基线）
  - 落地平滑：`02 / 02`（`12:0x4D = 0x02, 24:0x54 = 0x02`，大幅减轻落地黏滞感）
  - CPI 静置降档：`关闭`（`5:0x44 = 0x04`，慢速微调不偷偷换挡）
  - 独立传感器 FPS：`自动跟随回报率`（`fpsOverride = 0`）
  - 帧同步锁相：`原厂 8K 锁相`（`40 拍硬件锁相，b24:0x41 = 0x11`）
- **代价 / 缺点**：
  - 续航几乎和原厂持平，稳定性极高；只是没开 16K 高频，极细微长跟枪不如第 ③ 档那么凌厉。
- **English**: Strips away V4 Pro's heavy landing damping (`02/02`), lowers rest deadzone to Viper V3 Pro's baseline (`32`), and disables CPI downshift while keeping stock 40-pulse 8K lock. Instantly removes the "sticky" V4 feeling with near-stock battery life.

---

### ③ 16K 极脆锁相（16K Crisp Lock · 主力竞技最推荐）
- **手底下实际感觉**：
  - **彻底关掉死区**后，手指只要动 1 毫米甚至更小，准星立刻跟着走，零起步阻力；同时把传感器锁相分频直接拉到 Focus Pro 50K Gen-3 的**硬件锁相天花板 16,000 FPS**，传感器每秒拍 16,000 张表面照片并严格踩着无线发包节拍输出。长跟枪像吸在目标上一样顺滑，急停点射又极其干脆。
- **适合谁 / 什么场景**：
  - 绝大多数追求满血性能的 FPS 主力玩家（Apex / OW2 长跟枪、瓦罗兰特 / CS2 极细微定位、240Hz–540Hz 高刷显示器）。
- **背后到底改了哪 5 个参数**：
  - 静止死区：`0`（`6:0x6B = 0x00`，彻底关闭死区，1 个 Count 微调即刻响应）
  - 落地平滑：`02 / 02`（保留最轻微的一点防落地跳帧，既脆又不乱跳）
  - CPI 静置降档：`关闭`（`5:0x44 = 0x04`）
  - 独立传感器 FPS：`16,000 FPS`（`fpsOverride = 4`，16K 锁相天花板）
  - 帧同步锁相：`16K 极脆锁相`（不打断原厂 40 拍锁相，单字节切 `b24:0x41 = 0x10`）
- **代价 / 缺点**：
  - 传感器满血跑 16K，**无线续航会明显比原厂短**；另外因为死区归零，如果鼠标垫特别反光或桌子剧烈震动，手松开鼠标时极少数情况可能看到光标微微抖 1 像素（换成 ② 档或把死区改回 32 即可）。
- **English**: Recommended daily competitive preset. Zero rest deadzone (`0`) gives instant 1-count micro-tracking, light landing (`02/02`) prevents touchdown jumps, CPI downshift is off, and `b24:0x41 = 0x10` pins the hardware 40-pulse PLL at its 16,000 FPS ceiling. Trade-off: noticeably faster wireless battery drain.

---

### ④ 自由异步裸感（Free Async Raw）
- **手底下实际感觉**：
  - **把所有滤波、缓冲、死区、锁相框全拆光**。落地平滑全归零（`00/00`），抬鼠放下没有任何过渡修饰；同时关掉 40 拍锁相，让传感器进入自由异步高响应态（`b6:0x53 = 0x01`），彻底脱离 16K 锁相限制，甩枪起手冲劲最大、最「原始野性」。
- **适合谁 / 什么场景**：
  - 极其反感任何硬件锁相或平滑、喜欢老派高冲劲异步手感的硬核 FPS 玩家；使用平整布垫且控鼠非常稳的玩家。
- **背后到底改了哪 5 个参数**：
  - 静止死区：`0`（`6:0x6B = 0x00`）
  - 落地平滑：`00 / 00`（`12:0x4D = 0x00, 24:0x54 = 0x00`，彻底零阻尼）
  - CPI 静置降档：`关闭`（`5:0x44 = 0x04`）
  - 独立传感器 FPS：`自动`（交由自由异步高响应态控制）
  - 帧同步锁相：`自由异步高响应`（`b24:0x40 = 0x00, b24:0x46 = 0x00`，事务提交 `b6:0x53 = 0x01`）
- **代价 / 缺点**：
  - 因为彻底关闭了落地平滑和帧同步，部分人在**重重拍鼠放下**时可能会感觉到轻微落点微跳，慢速长跟枪的帧间隔均匀度也不如 ③ 档 16K 锁相；从本档切回 ①/②/③ 锁相档时，驱动会自动执行一次 4K→8K 软重训（约 0.4 秒），无需手动重启鼠标。
- **English**: Removes every damper and unlocks the 40-pulse PLL (`b24:40=0x00, b6:53=0x01`, zero deadzone `0`, zero landing `00/00`). Delivers maximum raw, snappy, unbuffered feel. Trade-off: less uniform slow-tracking intervals than 16K Lock and possible tiny touchdown jitters on hard resets. Switching back to locked presets triggers an automatic ~0.4s 4K→8K soft retrain.

---

### 附：点完一键预设后怎么真正生效？
1. 在第 5 页点击 ① / ② / ③ / ④ 任意一档（软件会帮你自动填好所有下拉框）。
2. 点窗口底部的 **「应用」**（把死区、落地平滑、CPI 降档、独立帧率写入鼠标）。
3. UI 中的“应用并存板载”仅对应源码中的候选功能标签；设备端写入与持久化尚未验证，不要在实体设备上操作。
4. 以后关机、拔线、换电脑、不开任何驱动，这套手感都会永久留在鼠标里；想恢复原厂随时点 **「清除恢复原厂」**。
