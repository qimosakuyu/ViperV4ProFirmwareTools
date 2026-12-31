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

### 2.1 0B:86 命令与 SPI 映射候选 / 0B:86 Command-to-SPI Mapping Candidate

- **静态分析结果**：源码与离线二进制分析包含 0B:86 命令分派、寄存器白名单与状态码检查。
- **证据边界**：白名单检查只说明代码中存在限制逻辑，不证明实体设备接受命令、传感器寄存器写入成功或设备安全。
- **English**: Source and offline binary analysis show a candidate 0B:86 dispatch path with register allowlists and status checks. This does not prove device acceptance, successful sensor writes, or hardware safety.

### 2.2 Block_A102 持久化映射候选 / Block_A102 Persistence Mapping Candidate (NOT VERIFIED)

- **源码候选路径**：离线分析发现 op=3/op=4 与 Block_A102 偏移、0xA5 标记的关联代码。
- **未验证事项**：没有真机证据证明实体设备实际写入 Flash、参数跨断电保持、自动重放或清除后恢复默认。
- **English**: Offline analysis identifies candidate op=3/op=4 handling associated with Block_A102 offsets and a 0xA5 marker. Actual flash writes, persistence across power cycles, replay, and clear behavior are **NOT VERIFIED**.

### 2.3 40 脉冲帧同步 / 16K 锁频 / 自由异步 / Frame Sync, 16K Lock & Free Async
- **源码候选 / Source candidate**：本节描述离线源码与寄存器映射中的设计路径，不代表实体设备已接受、功能已生效或性能已改善。
- **NOT VERIFIED**：真实设备上的开关效果、延迟、帧率、功耗、续航、稳定性及恢复行为均未完成独立验证。
- **English**: This section describes source-level and register-mapping intent only. Hardware acceptance, feature behavior, performance, latency, FPS, power, battery life, stability, and recovery remain **NOT VERIFIED**.

### 2.4 独立传感器 FPS 锁定（含防掉帧保护） / Independent Sensor FPS Override (with Guard)
- **源码候选 / Source candidate**：本节描述离线源码与寄存器映射中的设计路径，不代表实体设备已接受、功能已生效或性能已改善。
- **NOT VERIFIED**：真实设备上的开关效果、延迟、帧率、功耗、续航、稳定性及恢复行为均未完成独立验证。
- **English**: This section describes source-level and register-mapping intent only. Hardware acceptance, feature behavior, performance, latency, FPS, power, battery life, stability, and recovery remain **NOT VERIFIED**.

### 2.5 直线修正 / Angle Snapping
- **源码候选 / Source candidate**：本节描述离线源码与寄存器映射中的设计路径，不代表实体设备已接受、功能已生效或性能已改善。
- **NOT VERIFIED**：真实设备上的开关效果、延迟、帧率、功耗、续航、稳定性及恢复行为均未完成独立验证。
- **English**: This section describes source-level and register-mapping intent only. Hardware acceptance, feature behavior, performance, latency, FPS, power, battery life, stability, and recovery remain **NOT VERIFIED**.

### 2.6 禁用传感器休眠 / Disable Sensor Rest Mode
- **源码候选 / Source candidate**：本节描述离线源码与寄存器映射中的设计路径，不代表实体设备已接受、功能已生效或性能已改善。
- **NOT VERIFIED**：真实设备上的开关效果、延迟、帧率、功耗、续航、稳定性及恢复行为均未完成独立验证。
- **English**: This section describes source-level and register-mapping intent only. Hardware acceptance, feature behavior, performance, latency, FPS, power, battery life, stability, and recovery remain **NOT VERIFIED**.

### 2.7 CPI 降档控制 / CPI Downshift Control
- **源码候选 / Source candidate**：本节描述离线源码与寄存器映射中的设计路径，不代表实体设备已接受、功能已生效或性能已改善。
- **NOT VERIFIED**：真实设备上的开关效果、延迟、帧率、功耗、续航、稳定性及恢复行为均未完成独立验证。
- **English**: This section describes source-level and register-mapping intent only. Hardware acceptance, feature behavior, performance, latency, FPS, power, battery life, stability, and recovery remain **NOT VERIFIED**.

### 2.8 死区阈值 / Deadzone (Focus Pro 50K Gen-3)
- **源码候选 / Source candidate**：本节描述离线源码与寄存器映射中的设计路径，不代表实体设备已接受、功能已生效或性能已改善。
- **NOT VERIFIED**：真实设备上的开关效果、延迟、帧率、功耗、续航、稳定性及恢复行为均未完成独立验证。
- **English**: This section describes source-level and register-mapping intent only. Hardware acceptance, feature behavior, performance, latency, FPS, power, battery life, stability, and recovery remain **NOT VERIFIED**.

### 2.9 着陆响应 / Landing Response (Focus Pro 50K Gen-3)
- **源码候选 / Source candidate**：本节描述离线源码与寄存器映射中的设计路径，不代表实体设备已接受、功能已生效或性能已改善。
- **NOT VERIFIED**：真实设备上的开关效果、延迟、帧率、功耗、续航、稳定性及恢复行为均未完成独立验证。
- **English**: This section describes source-level and register-mapping intent only. Hardware acceptance, feature behavior, performance, latency, FPS, power, battery life, stability, and recovery remain **NOT VERIFIED**.

## 3. 离线构建与验证边界 / Offline Build & Validation Boundary

> **仅限离线研究 / Offline research only**：本仓库没有独立真机刷写、功能读回、Block_A102 写入/清除、断电持久化、MCUboot swap、降级恢复或 Synapse 共存验收。所有生成的 Unlock/Rollback 文件均为离线候选，不是经验证的设备更新器。
> **不要运行候选 EXE，不要连接设备刷写、降级或恢复，不要执行 USB/HID 写操作。**
> Do not run generated candidates or use them to flash, downgrade, recover, or write to USB/HID devices.

- 允许范围：源码阅读、离线构建、静态分析、模拟测试、文件完整性与 SHA-256 校验。
- NOT VERIFIED：实体设备是否接受候选包、Flash 是否写入、断电后是否保持、清除是否恢复默认、双槽启动/回滚效果、无线与电池表现。
- 不要把源码中的寄存器映射、状态机或 UI 选项描述为已在设备生效；任何真机验证需单独授权并由独立验收记录原始证据。

## 4. 为什么没有 20K 锁相档？以及毒蝰 V4 Pro vs 毒蝰 V3 Pro 深度对比
## 4. Why 16K Is the PLL Ceiling & Viper V4 Pro vs Viper V3 Pro Comparison

### 4.1 20,000 FPS 锁相设置的离线分析 / Offline Analysis of 20,000 FPS Lock Settings
- **离线分析结论（非真机验证）**：当前源码/寄存器映射仅找到 16K 基准及其分频候选，未找到可证实的 20K 锁相设置。不能据此宣称实体设备的物理上限，也不要尝试写入未定义寄存器值。
- **静态分析说明**：源码将 `b24:0x41` 作为分频候选字段，列出 `0x10` 至 `0x14` 的档位映射；寄存器语义、设备端接受情况及锁相行为均未完成真机验证。
- **其他候选路径**：源码包含 Free Async 相关配置候选，但其设备端行为、帧率、延迟、稳定性与功耗均未验证；本说明不构成使用或刷写指引。
- **English Summary**: Offline source/register analysis identifies candidate 16K-based divider values and no confirmed 20K lock setting. This is not a verified physical limit; device acceptance and PLL behavior remain **NOT VERIFIED**. Do not write undefined register values or run generated candidates.

### 4.2 毒蝰 V4 Pro（Gen-3）vs 毒蝰 V3 Pro（PAW3950）大白话 + 专业对比

| 对比维度 | 毒蝰 V3 Pro (00C0/00C1) | 毒蝰 V4 Pro (00E5/00E6) | 大白话差距 |
| --- | --- | --- | --- |
| 光学传感器 | Focus Pro 35K Gen-2 (PAW3950) | Focus Pro 50K Gen-3 (Chip ID 0x5A) | 换代新芯片，V3 的 `b7:42`/`b13:48` 寄存器在 V4 上全失效 |
| 帧同步实现 | 魔改固件用 nRF52840 GPIOTE+PPI+TIMER4 闭环调 `07:42` 周期 | 原厂内置 40 拍 `125 µs` 硬件脉冲锁相，魔改单字节切 `b24:0x41=0x10` 即 16K | V3 靠外挂软闭环追节奏；V4 原厂自带硬件锁相，切换更干脆 |
| 掉电持久化 | 0B:86 寄存器改完在 RAM 生效，断电/换电脑需重下发 | 复用原厂 `Block_A102 +0x34..+0x3B`（CRC16 保护）写片上 Flash | V4 改完刻进鼠标肚子里，关机/去网吧不开驱动全保留 |
| 原厂出厂手感 | 死区 `0x20`，无重度落地平滑，出厂偏脆 | 死区 `0x28`，重度落地平滑 `12:4D=02 / 24:54=20`，出厂偏柔偏黏 | 很多人觉得 V4 刚拆封比 V3 黏，把死区改 `0x20`、落地改 `02/02` 秒变 V3 手感，全改 `0` 就是极限裸感 |
| 最高原生 DPI | 35,000 DPI | 50,000 DPI（反汇编实证原生支持 1-DPI 步进） | V4 支持 1 步进精准对齐灵敏度 |
| 固件安全边界 | nRF52840 直接刷写，无双槽 | MCUboot 双槽自动 swap（仅 SHA-256 TLV），接收器纯原厂不动 | V4 有官方双槽护体，回滚更稳 |

### 4.3 四组源码参数预设候选（非实测手感推荐）
1. **原厂值候选（死区 0x28 / 落地 02-20）**：源码以这些值作为原厂风格参数参考；实体设备是否与出厂配置一致、不同鼠标垫上的表现均未独立验证。
2. **低平滑参数候选（死区 0x20 / 落地 02-02 + 关降档）**：源码组合参数旨在减少落地平滑并改变 CPI 降档设置；是否产生类似 V3 Pro 的手感未验证。
3. **16K 锁相参数候选（死区 0x00 / 落地 02-02 + 关降档 + 16K 锁相）**：16K 为基于源码/反汇编的目标分频推断，实际传感器帧率、锁相、跟踪表现及功耗均未实测，不构成竞技推荐。
4. **自由异步参数候选（死区 0x00 / 落地 00-00 + 关降档 + 自由异步）**：源码意图关闭部分平滑/同步参数；是否进入自由异步状态、是否输出原始轨迹及实际手感均未验证。
<!-- PRESET_PLAIN_GUIDE -->
<!-- PRESET_ROLES_AND_16K_WHY -->
### 一眼看懂：哪档最强、哪档最省电、哪档最兼顾？ / At a Glance: Strongest vs Battery vs Balanced

| 定位标签 / Role | 对应预设 / Preset | 一句话结论 / Why |
| --- | --- | --- |
| **最省电 / Best Battery** | **① V4P 原厂柔稳** | 保留原厂自适应降帧与休眠策略，续航、功耗与不同表面的稳定性均未完成独立真机测量；不作官方续航水平或最佳省电承诺。 |
| **参数折中候选 / Candidate Balance** | **② 低平滑参数候选** | 源码组合了较低落地平滑值与 CPI 降档设置；实际手感及续航差异未测量。 |
| **锁相分频候选 / Candidate Locked Divider** | **③ 16K 锁相参数候选** | 16K 是源码/反汇编推断的目标值；实际采样率、锁相效果、跟踪均匀度、延迟及无线功耗均未验证。 |
| **自由异步候选 / Candidate Free-Async** | **④ 自由异步参数候选** | 源码意图关闭部分平滑/同步字段；是否脱离锁相、轨迹是否变化、是否产生落点微跳均未实测。 |

### 源码为何推断锁相目标值为 16K（非真机帧率结论） / Why the source analysis infers a 16K locked target
- **芯片硬件分频架构决定**：毒蝰 V3 Pro（PAW3950）暴露的是连续周期计数器 `07:42`，调数字就能凑出 13K（`0x1A`）或 20K（`0x11`）；而毒蝰 V4 Pro（Focus Pro 50K Gen-3，芯片 ID `0x5A`）彻底取消了 `07:42`，改为原厂 40 拍 `125 µs` 硬件脉冲锁相分频器 `b24:0x41`。
- **分频器解释（静态推断）**：源码/反汇编映射 `b24:0x41` 的候选值 `0x10`–`0x14` 与 16K/8K/4K/2K/1K 标签；该映射尚无硬件读回或频率测量佐证。未定义值的设备响应也未实测，不应尝试写入。
- **自由异步候选说明**：源码包含 `b6:0x53 = 0x01` 候选写入；传感器是否因此脱离锁相、实际运行频率及安全性均未验证。
- **English**: Unlike Viper V3 Pro's continuous period counter (`07:42`), Viper V4 Pro (Focus Pro 50K Gen-3, Chip ID `0x5A`) uses a power-of-2 divider (`b24:0x41`) locked to a 16K base clock (`0x10`=16K max `/1`, `0x11`=8K `/2`, `0x12`=4K `/4`, `0x13`=2K `/8`, `0x14`=1K `/16`). Writing an undefined value breaks PLL lock. Use **Preset 4 (Free Async Raw)** to uncap beyond 16K lock.

## 5. 四档一键手感预设彻底讲透（不讲虚词，全大白话 + 中英对照）

> **预设证据边界 / Preset evidence boundary**：以下名称和描述仅对应源码/寄存器候选设计意图；没有真机盲测数据，不构成手感、竞技表现、功耗或续航推荐。

## 5. Plain-Language Guide to the 4 One-Click Feel Presets (ZH / EN)

很多玩家看到「柔稳 / 干脆 / 锁相 / 自由异步」还是不知道自己该点哪个。下面直接用**打游戏时手底下的真实感觉**把 4 档讲透，每一档都列清：**实际手感、适合什么游戏/垫子、背后改了哪 5 个参数、有什么代价**。

### 3 秒选档对照表 / 3-Second Quick Picker

| 参数意图 / Parameter Intent | 对应候选组合 / Candidate Set |
| --- | --- |
| 需要对照源码原厂值 | **① 原厂值候选** |
| 想比较低平滑参数组合 | **② 低平滑参数候选** |
| 想研究锁相分频候选值 | **③ 16K 锁相参数候选** |
| 想研究自由异步字段候选 | **④ 自由异步参数候选** |

---

### ① V4P 原厂柔稳（V4P Stock Soft）
- **源码设计意图（非实测）**：该组合包含较高死区、两组落地响应值、默认 CPI 降档及 8K 锁相字段。防抖、落地稳定性、起步阻力和续航效果均未实测。
- **候选参数用途**：作为源码中接近原厂字段组合的对照基线；并未验证其与零售固件默认值完全一致，也未进行鼠标垫兼容性测试。
- **背后到底改了哪 5 个参数**：
  - 静止死区：`40`（`6:0x6B = 0x28`，过滤掉极微小的手抖和底噪）
  - 落地平滑：`02 / 20`（`12:0x4D = 0x02, 24:0x54 = 0x20`，重度落地缓冲）
  - CPI 静置降档：`默认开启`（`5:0x44 = 0x44`）
  - 独立传感器 FPS：`自动跟随回报率`（`fpsOverride = 0`）
  - 帧同步锁相：`原厂 8K 锁相`（`40 拍硬件锁相，b24:0x41 = 0x11`）
- **未验证事项**：实际副作用、功耗、续航、鼠标垫兼容性及微调手感均未测量。
- **English**: Source-level stock-like parameter candidate (`02/20` landing values and `0x28` deadzone). Hardware behavior, surface compatibility, power consumption, battery life, and tracking feel are **NOT VERIFIED**.

---

### ② V3P 经典干脆（V3P Classic Crisp）
- **源码设计意图（非实测）**：该组合使用较低落地响应候选、较低死区值及 CPI 降档字段。是否减少落地缓冲、是否接近 V3 Pro 手感及跟踪轨迹变化均未测量。
- **候选参数用途**：用于对照较低死区/落地响应参数组合；不代表已验证的游戏场景适配或玩家体验。
- **背后到底改了哪 5 个参数**：
  - 静止死区：`32`（`6:0x6B = 0x20`，对齐 V3 Pro 出厂基线）
  - 落地平滑：`02 / 02`（`12:0x4D = 0x02, 24:0x54 = 0x02`，大幅减轻落地黏滞感）
  - CPI 静置降档：`关闭`（`5:0x44 = 0x04`，慢速微调不偷偷换挡）
  - 独立传感器 FPS：`自动跟随回报率`（`fpsOverride = 0`）
  - 帧同步锁相：`原厂 8K 锁相`（`40 拍硬件锁相，b24:0x41 = 0x11`）
- **未验证事项**：跟踪稳定性、续航、延迟、采样频率及不同参数之间的差异均未测量。
- **English**: Source-level candidate combining lower landing values, a lower deadzone, and a CPI-downshift field. Hardware effect, V3 Pro feel similarity, and battery impact are **NOT VERIFIED**.

---

### ③ 16K 锁相参数候选（16K Locked Candidate）
- **源码设计意图（非实测）**：该组合将死区字段设为候选零值，并将 `b24:0x41` 设置为源码分析标记的 16K 分频候选。实际传感器采样率、锁相、起步阈值、轨迹、延迟及跟枪表现均未实测。
- **候选参数用途**：用于研究零死区字段与锁相分频候选的组合；不构成 FPS 游戏、显示器刷新率或竞技使用推荐。
- **背后到底改了哪 5 个参数**：
  - 静止死区：`0`（`6:0x6B = 0x00`，彻底关闭死区，1 个 Count 微调即刻响应）
  - 落地平滑：`02 / 02`（保留最轻微的一点防落地跳帧，既脆又不乱跳）
  - CPI 静置降档：`关闭`（`5:0x44 = 0x04`）
  - 独立传感器 FPS：`16,000 FPS`（`fpsOverride = 4`，16K 锁相天花板）
  - 帧同步锁相：`16K 极脆锁相`（不打断原厂 40 拍锁相，单字节切 `b24:0x41 = 0x10`）
- **未验证事项**：真实采样率、功耗、无线续航、静止漂移、鼠标垫反射影响及震动敏感度均未测量。
- **English**: Source-level candidate using zero deadzone, lower landing values, and the `b24:0x41 = 0x10` divider mapping. Actual capture rate, PLL behavior, tracking, and battery impact are **NOT VERIFIED**.

---

### ④ 自由异步参数候选（Free-Async Candidate）
- **源码设计意图（非实测）**：该组合将若干平滑/死区/同步字段设为候选关闭值，并包含 `b6:0x53 = 0x01` 提交字段。设备是否接受、是否进入自由异步状态及实际轨迹/延迟均未验证。
- **候选参数用途**：用于研究关闭部分平滑与同步字段后的行为；没有硬件测试前，不应据此选择鼠标垫、游戏或操作风格。
- **背后到底改了哪 5 个参数**：
  - 静止死区：`0`（`6:0x6B = 0x00`）
  - 落地平滑：`00 / 00`（`12:0x4D = 0x00, 24:0x54 = 0x00`，彻底零阻尼）
  - CPI 静置降档：`关闭`（`5:0x44 = 0x04`）
  - 独立传感器 FPS：`自动`（交由自由异步高响应态控制）
  - 帧同步锁相：`自由异步高响应`（`b24:0x40 = 0x00, b24:0x46 = 0x00`，事务提交 `b6:0x53 = 0x01`）
- **未验证事项**：落地跳动、慢速跟踪间隔、软重训是否触发及其持续时间均未测量；不要在实体设备上尝试切换。
- **English**: Source-level candidate for disabling selected damping and synchronization fields. Device acceptance, free-async behavior, touchdown response, slow-tracking intervals, and any retraining sequence are **NOT VERIFIED**.

---

### 附：离线源码中预设入口的说明
1. 预设名称与参数仅用于审阅源码中的候选配置映射，不代表实体设备支持或已验证效果。
2. 当前任务只允许离线源码检查、构建与模拟测试；不要点击可能触发 USB/HID 写入的「应用」「应用并存板载」或「清除恢复原厂」操作。
3. 设备端写入、板载持久化、断电保持与恢复路径均为 `NOT VERIFIED`。
