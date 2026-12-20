# ViperV4ProFirmwareTools 毒蝰 V4 Pro 固件解放与持久化工具箱
# ViperV4ProFirmwareTools — Razer Viper V4 Pro Gen-3 Firmware Unlock Toolkit

## 1. 仓库定位与硬件范围 / Overview & Hardware Scope

- **适用型号 / Supported Models**: Razer Viper V4 Pro（毒蝰 V4 Pro，无线 0x00E6 / USB 0x00E5） / Razer Viper V4 Pro (Wireless 0x00E6 / USB 0x00E5)
- **光学传感器 / Optical Sensor**: Focus Pro 50K Gen-3 (PID 0x5A)
- **官方基线固件 / Stock Base Firmware**: v1.04.01_r1
- **配套仓库 / Companion Repo**: https://github.com/qimosakuyu/ViperV4ProConfig
- **开源协议 / License**: 原样保留原作者 Qiye-Theideamaker 的非商用/禁止转卖/署名协议（LICENSE） (Preserves Qiye-Theideamaker Non-Commercial, No-Repost, Attribution-Required License (LICENSE) verbatim)
- **开源致谢 / Upstream Attribution**: 本项目基于原作者 Qiye-Theideamaker（https://github.com/Qiye-Theideamaker/ViperV4Pro-OpenConfig）的开源固件补丁与 Gen-3 协议方案二次构建，原作者为 Qiye-Theideamaker，仅作离线打包与回滚包配套。致敬开源。
  - *EN*: Derived from original author Qiye-Theideamaker (https://github.com/Qiye-Theideamaker/ViperV4Pro-OpenConfig). All credit for the Focus Pro 50K Gen-3 protocol and livehook patch belongs to Qiye-Theideamaker.

## 2. 功能详解（开/关对比 + 专业术语 + 大白话 + English）

### 2.1 0B:86 实时 SPI 寄存器通道 / 0B:86 Livehook SPI Bridge

- **开了有什么用（ON）**: 刷入魔改解放固件：在原厂固件的厂商自定义 HID 命令 0B:86 上挂载安全白名单转发钩子，允许开源驱动实时读取和微调光学传感器底层寄存器，同时完整保留原厂无线/有线协议与雷云基础兼容。
- **关了有什么用（OFF）**: 刷回官方回滚包（Stock Rollback）：彻底清除魔改补丁，恢复 100% 雷蛇官方原版二进制固件，版本号递增以绕过降级拦截，随时一键回退。
- **专业术语说明**: 通过离线二进制差分与 Thumb/ARM 机器码注入，在 MCU 的 HID 报告分派路径中拦截 0B:86 私有子命令并路由至片上 SPI 传感器读写接口（带安全白名单与状态码校验）；配套回滚包仅保留原厂原始代码段并微调版本号以便官方刷写器直接覆盖还原。
- **大白话说明**: 官方固件把传感器很多隐藏开关锁死了，不让软件改。刷入魔改固件相当于给鼠标开了一扇安全的后门，让我们自己的轻量纯 C 驱动能直接调底层开关；不想玩了直接双击回滚包，一分钟恢复成 100% 官方原厂。
- **English Guide**: **Unlocked Livehook Firmware:** Injects a whitelisted 0B:86 HID-to-SPI bridge into the stock MCU firmware so lightweight open-source drivers can tune sensor registers directly without breaking stock USB/RF functions. **Stock Rollback:** Restores 100% unmodified official Razer firmware code cleanly.

### 2.2 板载 Flash 掉电持久化 / Onboard Flash Persistence (Block_A102)

- **开了有什么用（ON）**: 点击写入 Flash（op=3 保存）：把当前所有 Gen-3 底层寄存器参数永久烧录进鼠标主控的 Block_A102 扇区；拔线、关机、换电脑、不开任何驱动都会自动生效。
- **关了有什么用（OFF）**: 不写 Flash（仅 RAM 临时生效）或点击清除（op=3 0xFF）：只做临时测试，鼠标重启或断电后自动恢复出厂默认，安全试错零风险。
- **专业术语说明**: 通过魔改固件新增的 0B:86 op=3/op=4 指令，将打包后的寄存器配置结构体（flags/deadzone/landing/fpsOverride）写入主控片上 Flash 的 Block_A102 保留块（含 0xA5 有效魔数），每次 MCU 上电或传感器复位后由固件自动重放。
- **大白话说明**: 普通改寄存器关机就没了；开了板载持久化就是直接写进鼠标肚子里，去网吧、换电脑、彻底关掉驱动，你的魔改参数照样全生效。想试手感时先别写 Flash，试满意了再点保存。
- **English Guide**: **Save to Flash (op=3):** Permanently stores Gen-3 register overrides in MCU onboard Flash (Block_A102, magic 0xA5) so settings survive power cycles, reboots, and driver-free PCs. **RAM-Only / Clear (op=3 0xFF):** Safe temporary testing that resets to stock on reboot.

### 2.3 40 脉冲帧同步 / 16K 锁频 / 自由异步 / Frame Sync, 16K Lock & Free Async

- **开了有什么用（ON）**: 开启 Frame Sync（帧同步）或 16K 锁频：通过底层 SPI 寄存器强制传感器内部图像采集帧率与无线/有线回报节拍锁定，或锁死在 16000 FPS 高帧率，消除传感器动态降频带来的手感发飘。
- **关了有什么用（OFF）**: 切回 Free Async（自由异步）或 Stock Reset（恢复原厂）：恢复传感器原厂自适应变频策略，静态或慢速移动时自动降帧省电，无线续航回到官方水平。
- **专业术语说明**: 直接写入光学传感器内部帧率控制与同步寄存器（如 Focus Pro 50K Gen-3 的 24:0x40/0x41/0x46 + 6:0x53 配合 40-pulse 软重训，或 PAW3950 的帧率/同步寄存器组），解除原厂固件为功耗做的动态降帧限制，保证高速甩枪与微调起始阶段维持恒定帧率与零相位漂移。
- **大白话说明**: 原厂鼠标为了省电，你手慢下来时传感器会偷偷降帧，突然甩枪那一瞬间偶尔会有轻微滞后感。开了帧同步或 16K 锁频就是让传感器一直保持满血高帧率待命，急停微调更脆；关了/恢复原厂就更省电。
- **English Guide**: **Frame Sync / 16K Lock ON:** Locks the optical sensor's internal capture rate to the polling cadence (using 40-pulse soft-retrain on Gen-3) or pins it at 16,000 FPS to eliminate dynamic downclocking latency. **Free Async / Stock Reset:** Restores adaptive factory frame-rate scaling for maximum wireless battery life.

### 2.4 独立传感器 FPS 锁定（含防掉帧保护） / Independent Sensor FPS Override (with Guard)

- **开了有什么用（ON）**: 开启独立传感器 FPS：手动指定传感器底层扫描帧率（且驱动强制要求目标 FPS 不低于当前回报率 targetFps >= curPollingHz），兼顾恒定手感与可控功耗。
- **关了有什么用（OFF）**: 关闭覆盖（原厂自动）：交给传感器内部固件按移动速度自动升降扫描帧率。
- **专业术语说明**: 通过传感器帧周期寄存器覆写固定扫描频率。驱动层内置安全护栏（targetFps >= curPollingHz），防止传感器帧率低于 USB/RF 回报率引发零位移空包（Empty Reports）与频谱混叠。
- **大白话说明**: 可以自己定传感器每秒拍多少张路面照片，不用非得拉满 16K 费电，也不会被原厂乱降频。驱动自带保护，不让你把帧率设得比回报率还低，防止出现假高回报率空包。
- **English Guide**: **ON:** Pins sensor capture FPS to a chosen fixed value while enforcing targetFps >= curPollingHz in the driver to prevent empty reports or aliasing. **OFF:** Lets the sensor dynamically scale FPS with hand speed.

### 2.5 直线修正 / Angle Snapping

- **开了有什么用（ON）**: 开启直线修正：传感器内部算法会把接近水平或垂直的轻微手抖拉直，画直线、拉横向爆头线更稳。
- **关了有什么用（OFF）**: 关闭直线修正（FPS 推荐）：100% 输出真实手部微调轨迹，斜向微调和精细跟枪完全不被算法干预。
- **专业术语说明**: 使能光学传感器内部直线预测滤波器（如 Gen-3 寄存器 0:0x56 写入 0x0D，关闭为 0x00），对低幅值正交轴分量施加抑制阈值以拟合水平/垂直直线。
- **大白话说明**: 开了以后系统会帮你把歪一点的横线/竖线强行掰直，适合绘图或只拉纯水平线；但打 FPS 精细跟枪和斜着拉枪时会感觉被吸附发黏，竞技玩家默认关掉。
- **English Guide**: **ON:** Enables on-sensor straight-line prediction (e.g., Gen-3 reg 0:0x56 = 0x0D) to smooth out minor vertical/horizontal wobble. **OFF (Recommended for FPS):** Raw unmodified 1:1 tracking with zero line magnetism.

### 2.6 禁用传感器休眠 / Disable Sensor Rest Mode

- **开了有什么用（ON）**: 开启禁用休眠：传感器永不进入 Rest1/Rest2/Rest3 低功耗降频态，架枪几秒不动再瞬间拉枪零唤醒延迟。
- **关了有什么用（OFF）**: 关闭禁用休眠（原厂默认）：鼠标静止片刻后自动降频休眠，大幅延长无线续航，轻微移动即可唤醒。
- **专业术语说明**: 置位光学传感器休眠禁止标志位（如 Gen-3 寄存器 0:0x40 bit7，或 PAW3950 对应 Run/Rest 控制位），阻止内部状态机从 Run 态切入低帧率 Rest 态，彻底消除静止架点后的首帧唤醒延迟。
- **大白话说明**: 打狙架点不动时，原厂鼠标过一会儿会让传感器打个盹，突然出人拉枪那一下会慢半拍。开了禁用休眠就是让传感器一直瞪大眼睛不睡觉，架枪秒拉最跟手；代价是无线掉电会明显变快。
- **English Guide**: **ON:** Forces the sensor to stay in active Run mode (e.g., Gen-3 reg 0:0x40 bit7), eliminating wake-up lag after holding an angle stationary. **OFF (Stock):** Allows automatic Rest1/2/3 sleep states for much longer wireless battery life.

### 2.7 CPI 降档控制 / CPI Downshift Control

- **开了有什么用（ON）**: 关闭/抑制 CPI 自动降档：防止传感器在特定低速或高 DPI 工况下内部切换分频档位，保证整个速度区间内分辨率与响应一致。
- **关了有什么用（OFF）**: 维持原厂 CPI 降档策略：保持雷蛇出厂默认的内部动态分辨率/功耗管理行为。
- **专业术语说明**: 控制光学传感器内部 CPI 动态降档/分频控制位（如 Gen-3 寄存器 5:0x44 bit6），抑制低速或过渡区间的内部档位切换引起的微小灵敏度非线性变化。
- **大白话说明**: 防止传感器在慢速微调时自己悄悄换挡导致手感忽快忽慢。追求极致一致手感的玩家建议禁用降档；日常使用保持原厂即可。
- **English Guide**: **Force Off / Disable Downshift:** Prevents internal sensor CPI divider shifts across speed transitions for uniform micro-adjustment feel (e.g., Gen-3 reg 5:0x44 bit6). **Stock:** Retains factory dynamic management.

### 2.8 死区阈值 / Deadzone (Focus Pro 50K Gen-3)

- **开了有什么用（ON）**: 设为 Low (0x20) 或 High (0x28)：过滤极微小的传感器底噪或桌面震动，防止高敏下光标静止微颤。
- **关了有什么用（OFF）**: 设为 Off (0x00，推荐)：完全关闭死区过滤，哪怕 1 个 Count 的极细微压枪与微调也立刻响应。
- **专业术语说明**: 写入 Focus Pro 50K Gen-3 寄存器 6:0x6B（掩码 0x3F）：0x00=关闭，0x20=低死区，0x28=高死区。用于滤除亚像素光学噪声或高增益表面抖动。
- **大白话说明**: 死区就是把特别小的手抖直接当成没动。除非你的鼠标垫反光太强导致手不动光标自己颤，否则打 FPS 一定要关掉（0x00），这样极细微的拉枪才不会发涩。
- **English Guide**: **Low (0x20) / High (0x28):** Filters tiny micro-movements/surface noise via Gen-3 reg 6:0x6B (mask 0x3F). **Off (0x00, Recommended):** Immediate 1-count micro-adjustment response.

### 2.9 着陆响应 / Landing Response (Focus Pro 50K Gen-3)

- **开了有什么用（ON）**: 切换增强着陆档位（02/02 或 02/20）：调整抬鼠重新落回鼠标垫那一瞬间的追踪恢复特性，抑制落点跳帧。
- **关了有什么用（OFF）**: 默认原厂档位（00/00）：保持 Focus Pro 50K Gen-3 出厂标定的落地恢复行为。
- **专业术语说明**: 联合写入 Gen-3 寄存器 12:0x4D 与 24:0x54（支持 00/00 原厂、02/02 中档、02/20 强抑制），精细调节传感器重新贴近表面时的表面锁定门槛与恢复滤波。
- **大白话说明**: 专门管抬起鼠标再放回垫子那一瞬间的手感。觉得抬鼠放下时准星会咯噔跳一下的，可以切档试试；平时没异常就保持 00/00 原厂。
- **English Guide**: **Tuned (02/02 or 02/20):** Adjusts surface re-lock behavior on mouse touchdown via Gen-3 regs 12:0x4D + 24:0x54 to suppress landing jumps. **Stock (00/00):** Factory landing calibration.

## 3. 使用说明与安全回滚 / Usage & Safe Rollback Guide

### 中文刷写与回滚步骤
1. 从 Releases 下载对应型号的解放固件 EXE 与官方回滚包 EXE，先核对 `release-checksums.json` 中的 SHA-256。
2. 刷写前请关闭雷云（Razer Synapse）和所有鼠标控制软件，确保鼠标与接收器电量充足且直连主板 USB 口（不要经过不稳定拓展坞）。
3. 按刷写器提示分别完成接收器与鼠标本体的更新；刷写过程中切勿拔线或断电。
4. 刷完后配合配套轻量驱动（https://github.com/qimosakuyu/ViperV4ProConfig）即可调节所有解锁的底层寄存器功能。
5. **一键回滚官方原厂**：任何时候想恢复原厂固件，直接运行配套的 `Rollback` / `StockRollback` 官方回滚包即可 100% 还原官方代码段。

### English Flashing & Rollback Guide
1. Download both the unlocked firmware updater EXE and the Stock Rollback EXE from Releases, and verify their SHA-256 checksums against `release-checksums.json`.
2. Close Razer Synapse and any mouse utilities before flashing. Plug the mouse/dongle directly into a motherboard USB port with sufficient battery charge.
3. Follow the on-screen updater prompts for dongle and mouse. Never unplug during flashing.
4. Pair with the companion lightweight driver (https://github.com/qimosakuyu/ViperV4ProConfig) to configure unlocked sensor features.
5. **Stock Rollback**: Run the companion `Rollback` / `StockRollback` updater at any time to restore 100% unmodified official firmware.

> **验证说明 / Verification Notice**: 所有构建、反汇编/模拟测试及校验均在离线环境完成；未标注实机验证的版本默认 `physical_confirmation: false`，刷机前请务必保留对应官方回滚包。 / All builds, emulation tests, and checksum audits are performed offline; unless explicitly stated otherwise, `physical_confirmation: false`—always keep the stock rollback package on hand.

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
| 光学传感器 | Focus Pro 35K Gen-2 (PAW3950) | Focus Pro 50K Gen-3 (PID 0x5A) | 换代新芯片，V3 的 `b7:42`/`b13:48` 寄存器在 V4 上全失效 |
| 帧同步实现 | 魔改固件用 nRF52840 GPIOTE+PPI+TIMER4 闭环调 `07:42` 周期 | 原厂内置 40 拍 `125 µs` 硬件脉冲锁相，魔改单字节切 `b24:0x41=0x10` 即 16K | V3 靠外挂软闭环追节奏；V4 原厂自带硬件锁相，切换更干脆 |
| 掉电持久化 | 0B:86 寄存器改完在 RAM 生效，断电/换电脑需重下发 | 复用原厂 `Block_A102 +0x34..+0x3B`（CRC16 保护）写片上 Flash | V4 改完刻进鼠标肚子里，关机/去网吧不开驱动全保留 |
| 原厂出厂手感 | 死区 `0x20`，无重度落地平滑，出厂偏脆 | 死区 `0x28`，重度落地平滑 `12:4D=02 / 24:54=20`，出厂偏柔偏黏 | 很多人觉得 V4 刚拆封比 V3 黏，把死区改 `0x20`、落地改 `02/02` 秒变 V3 手感，全改 `0` 就是极限裸感 |
| 最高原生 DPI | 35,000 DPI | 50,000 DPI（反汇编实证原生支持 1-DPI 步进） | V4 支持 1 步进精准对齐灵敏度 |
| 固件安全边界 | nRF52840 直接刷写，无双槽 | MCUboot 双槽自动 swap（仅 SHA-256 TLV），接收器纯原厂不动 | V4 有官方双槽护体，回滚更稳 |

### 4.3 四档大白话手感抄作业（推荐直接按需求选）
1. **原厂柔稳（死区 0x28 / 落地 02-20）**：最像刚拆封的 V4 Pro，压枪稳、不挑垫子。
2. **V3 Pro 经典手感（死区 0x20 / 落地 02-02 + 关降档）**：去掉 V4 发黏感，最接近毒蝰 V3 Pro 干脆手感。
3. **16K 极脆锁相（死区 0x00 / 落地 02-02 + 关降档 + 16K 锁相）**：跟枪最稳同时起手最脆，打瓦/CS/Apex 主力推荐。
4. **自由异步零阻尼裸感（死区 0x00 / 落地 00-00 + 关降档 + 自由异步）**：彻底解开锁相与平滑，原始冲劲拉满，适合极致裸感玩家。
