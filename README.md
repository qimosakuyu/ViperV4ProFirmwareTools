# ViperV4ProFirmwareTools

**ViperV4ProFirmwareTools 毒蝰 V4 Pro 固件解放与持久化工具箱**  
**ViperV4ProFirmwareTools — Razer Viper V4 Pro Gen-3 Firmware Unlock Toolkit**

<!-- BILINGUAL_GUIDE_LINK -->
> **完整中英使用说明与功能详解（含开/关对比 + 专业术语 + 大白话）**: 请阅读 [USAGE_AND_FEATURES_ZH_EN.md](./USAGE_AND_FEATURES_ZH_EN.md)  
> **Full Bilingual Usage & Feature Guide (ON/OFF + Technical + Plain Language)**: See [USAGE_AND_FEATURES_ZH_EN.md](./USAGE_AND_FEATURES_ZH_EN.md) | 中文技术说明见 [README.zh-CN.md](./README.zh-CN.md)

## 硬件与固件信息 / Hardware & Firmware Info

- **Model / 型号**: Razer Viper V4 Pro（毒蝰 V4 Pro，无线 0x00E6 / USB 0x00E5） (Razer Viper V4 Pro (Wireless 0x00E6 / USB 0x00E5))
- **Sensor / 传感器**: Focus Pro 50K Gen-3 (PID 0x5A)
- **Stock Base / 官方基线**: v1.04.01_r1
- **Companion Driver / 配套驱动**: https://github.com/qimosakuyu/ViperV4ProConfig
- **License / 协议**: 原样保留原作者 Qiye-Theideamaker 的非商用/禁止转卖/署名协议（LICENSE）

## 开源致谢 / Upstream Attribution

- 本项目基于原作者 Qiye-Theideamaker（https://github.com/Qiye-Theideamaker/ViperV4Pro-OpenConfig）的开源固件补丁与 Gen-3 协议方案二次构建，原作者为 Qiye-Theideamaker，仅作离线打包与回滚包配套。致敬开源。
- Derived from original author Qiye-Theideamaker (https://github.com/Qiye-Theideamaker/ViperV4Pro-OpenConfig). All credit for the Focus Pro 50K Gen-3 protocol and livehook patch belongs to Qiye-Theideamaker.

## 核心解锁功能速览 / Key Features at a Glance

- **0B:86 实时 SPI 寄存器通道 / 0B:86 Livehook SPI Bridge**: 官方固件把传感器很多隐藏开关锁死了，不让软件改。刷入魔改固件相当于给鼠标开了一扇安全的后门，让我们自己的轻量纯 C 驱动能直接调底层开关；不想玩了直接双击回滚包，一分钟恢复成 100% 官方原厂。
- **板载 Flash 掉电持久化 / Onboard Flash Persistence (Block_A102)**: 普通改寄存器关机就没了；开了板载持久化就是直接写进鼠标肚子里，去网吧、换电脑、彻底关掉驱动，你的魔改参数照样全生效。想试手感时先别写 Flash，试满意了再点保存。
- **40 脉冲帧同步 / 16K 锁频 / 自由异步 / Frame Sync, 16K Lock & Free Async**: 原厂鼠标为了省电，你手慢下来时传感器会偷偷降帧，突然甩枪那一瞬间偶尔会有轻微滞后感。开了帧同步或 16K 锁频就是让传感器一直保持满血高帧率待命，急停微调更脆；关了/恢复原厂就更省电。
- **独立传感器 FPS 锁定（含防掉帧保护） / Independent Sensor FPS Override (with Guard)**: 可以自己定传感器每秒拍多少张路面照片，不用非得拉满 16K 费电，也不会被原厂乱降频。驱动自带保护，不让你把帧率设得比回报率还低，防止出现假高回报率空包。
- **直线修正 / Angle Snapping**: 开了以后系统会帮你把歪一点的横线/竖线强行掰直，适合绘图或只拉纯水平线；但打 FPS 精细跟枪和斜着拉枪时会感觉被吸附发黏，竞技玩家默认关掉。
- **禁用传感器休眠 / Disable Sensor Rest Mode**: 打狙架点不动时，原厂鼠标过一会儿会让传感器打个盹，突然出人拉枪那一下会慢半拍。开了禁用休眠就是让传感器一直瞪大眼睛不睡觉，架枪秒拉最跟手；代价是无线掉电会明显变快。
- **CPI 降档控制 / CPI Downshift Control**: 防止传感器在慢速微调时自己悄悄换挡导致手感忽快忽慢。追求极致一致手感的玩家建议禁用降档；日常使用保持原厂即可。
- **死区阈值 / Deadzone (Focus Pro 50K Gen-3)**: 死区就是把特别小的手抖直接当成没动。除非你的鼠标垫反光太强导致手不动光标自己颤，否则打 FPS 一定要关掉（0x00），这样极细微的拉枪才不会发涩。
- **着陆响应 / Landing Response (Focus Pro 50K Gen-3)**: 专门管抬起鼠标再放回垫子那一瞬间的手感。觉得抬鼠放下时准星会咯噔跳一下的，可以切档试试；平时没异常就保持 00/00 原厂。

详细开/关效果、专业术语说明、大白话解读及中英刷写/回滚步骤，请直接查看 [USAGE_AND_FEATURES_ZH_EN.md](./USAGE_AND_FEATURES_ZH_EN.md)。
<!-- PRESET_PLAIN_GUIDE -->
## 四档一键手感预设速查（大白话版） / 4 One-Click Feel Presets

- **① V4P 原厂柔稳**（死区 40 / 落地 02-20 / 8K 锁相）：原厂出厂味，最稳最省电，玻璃垫或桌子易震动不飘；缺点是微调起手略黏。
- **② V3P 经典干脆**（死区 32 / 落地 02-02 / 关降档 / 8K 锁相）：去掉 V4 发黏感，最像毒蝰 V3 Pro 原厂干脆手感，续航接近原厂。
- **③ 16K 极脆锁相（主力推荐）**（死区 0 / 落地 02-02 / 关降档 / 16K 锁相）：1 像素微调零阻力 + 芯片锁相天花板 16,000 FPS，跟枪最稳且起手最脆；代价是无线更费电。
- **④ 自由异步裸感**（死区 0 / 落地 00-00 / 关降档 / 自由异步）：拆光全部平滑与锁相框，原始冲劲拉满；代价是重拍鼠标落地可能微跳，慢速跟枪均匀度略低于 16K 锁相。

详细逐项对比（实际手感、适合游戏/垫子、背后 5 个寄存器参数、代价及中英双语步骤）见：[USAGE_AND_FEATURES_ZH_EN.md](./USAGE_AND_FEATURES_ZH_EN.md#5-四档一键手感预设彻底讲透不讲虚词全大白话--中英对照)
