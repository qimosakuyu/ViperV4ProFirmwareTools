# Viper V4 Pro (00E6/00E5) 离线固件构建工具（致敬与借鉴声明）

> **开源致敬与原作者声明（重要）**
>
> - **原作者**：**Qiye-Theideamaker**
> - **原始仓库**：https://github.com/Qiye-Theideamaker/ViperV4Pro-OpenConfig
> - 本仓库并非原创逆向成果，核心技术工作（Viper V4 Pro Suit2.bin MCUboot 结构分析、Focus Pro 50K Gen-3 寄存器映射、40 拍 Frame Sync 锁相分析、Block_A102 板载掉电持久化架构及 PatchBuilderV7.cs）**全部归功于原作者 Qiye-Theideamaker**。
> - 本仓库仅出于个人学习、自用硬件离线构建与多型号统一归档目的进行整理与二次打包，严格遵循原作者 LICENSE 的**个人非商业使用、必须清晰署名并保留原仓库链接、衍生作品同协议共享（Non-Commercial Share-Alike）**条款。严禁任何商业用途或去署名搬运。

## 功能概览（源自原作者 v1.09.00 Persistent Livehook）

- 目标硬件：Razer Viper V4 Pro（有线 0x00E5 / 无线接收器 0x00E6，Focus Pro 50K Gen-3）
- 官方基线：ViperV4Pro_00E600E5_FirmwareUpdater_v1.04.01_r1.exe
- 核心能力：
  - 0B:86 实时寄存器读写钩子 + Block_A102 板载 Flash 掉电持久化
  - Mode A–D 退出自动重放、传感器内部 FPS 与 USB 轮询率解耦（2K/4K/8K/16K）
  - Landing Smooth（落地平滑）、Rest Deadzone（静止死区）、16K 高频锁相 / 自由异步切换
- 配套调参软件：推荐使用基于原作者协议封装的纯 C 单文件驱动 [ViperV4ProConfig](https://github.com/qimosakuyu/ViperV4ProConfig)（支持大白话一键预设与 1-DPI 精调），或直接使用原作者的 [ViperV4Pro-OpenConfig](https://github.com/Qiye-Theideamaker/ViperV4Pro-OpenConfig)（ViperV4ProOpenConfig.exe）。由于 Gen-3 50K 传感器寄存器表与 PAW3950 不同，切勿套用 PAW3950 的寄存器预设。

## 离线复现与校验

```powershell
.\build_vv4pro_offline.ps1 -StockUpdaterExe "C:\path\to\ViperV4Pro_00E600E5_FirmwareUpdater_v1.04.01_r1.exe"
```

## 本地离线构建产物校验和（SHA-256）

- 解锁包：ViperV4Pro_00E600E5_FirmwareUpdater_v1.09.00_livehook_persist.exe
  - 大小：7530768 B
  - SHA-256：6946aaaac973c02c630dd013104c72bbe373a5908d36ba0f3dc13cc31f093da2
- 回滚包：ViperV4Pro_00E600E5_FirmwareUpdater_v1.09.01_StockRollback.exe
  - 大小：7530246 B
  - SHA-256：8ffb3aec005d061d96a434350d39062e7ca659594092bdbffec35e9583a513ef

本仓库仅保留开源构建源码、技术说明与校验清单，不包含官方原版升级程序二进制。
