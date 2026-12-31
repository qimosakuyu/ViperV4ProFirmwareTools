// ============================================================================
// ViperV4Pro-OpenConfig — 非盈利开源研究项目 / Non-Profit Research Project
// Original Author: Qiye-Theideamaker
// Original Repo:   https://github.com/Qiye-Theideamaker/ViperV4Pro-OpenConfig
// Copyright (c) 2026 Qiye-Theideamaker. All Rights Reserved.
//
// 【严禁商用 · 严禁转载 · 允许署名二次开发】
// 1. 本项目为纯非盈利项目，严禁任何形式的商用、售卖、付费代刷或盈利活动；
// 2. 未经作者书面授权，严禁原样转载、搬运或二次分发本源码及文档；
// 3. 允许二次开发，但必须显著注释来源于原作者 Qiye-Theideamaker 及原仓库，
//    且二次开发产物同样严禁商用盈利。详见仓库根目录 LICENSE。
//
// [STRICTLY NON-COMMERCIAL · NO REPOSTING · ATTRIBUTION REQUIRED]
// Commercial use and unauthorized reposting are prohibited. Derivative works
// are permitted ONLY with clear attribution to Qiye-Theideamaker & the repo
// above, and derivative outputs MUST remain non-commercial. See LICENSE.
// ============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Resources;
using System.Security.Cryptography;
using System.Text;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

class PatchBuilderV7
{
    // === 发布版本常量（v1.13.00 融合正式版：保留本地全部 8 项防砖护栏 + 上游 v1.13.00 核心增量） ===
    const byte FW_VER_MAJOR = 0x01;
    const byte FW_VER_MINOR = 0x0D; // 13
    const byte FW_VER_PATCH = 0x00; // 00 -> 1.13.00
    const string FW_VER_STR = "1.13.00";
    const string RB_VER_STR = "1.13.99";

    const uint FLASH_BASE = 0x0801C000;
    const int HDR_SIZE = 0x200;
    const int ORIG_IMG_SIZE = 0xC95D8;
    const int PAYLOAD_FILE_OFF = 0xC97D8;
    const uint PAYLOAD_RT_ADDR = FLASH_BASE + PAYLOAD_FILE_OFF; // 0x080E57D8

    const int CMD86_TBH_OFF = 0x395C6;
    const int CMD8E_OFF = 0x396E2;
    const uint CMD8E_RT_ADDR = FLASH_BASE + CMD8E_OFF;
    const int DEVVER_OFF = 0xC2125;
    const int SFX_ZIP_START = 0x1FA45;
    const int SFX_ZIP_SIZE_OFF = 0x1FA3D;
    const int PE_SEC_DIR_OFF = 0x118;
    const int PE_CHECKSUM_OFF = 0xD8;

    // 4 处活动模式 Mode A..D 结尾的 bl sensor_sleep (0x08079C3C) 调用点
    // （刻意不挂钩 Mode E 低功耗/充电切换态 0x0807AB0C，避免插线充电再拔线切回无线时干扰原厂状态机导致断触）
    static readonly uint[] MODE_SLEEP_CALLS = new uint[] {
        0x0807A080, 0x0807A31E, 0x0807A5C4, 0x0807A868
    };

    // 5 个纯无参传感器模式函数入口（仅控制传感器内部 FPS，与 USB 轮询率解耦）
    const uint ADDR_MODE_A_8K = 0x08079DE8;
    const uint ADDR_MODE_B_4K = 0x0807A09C;
    const uint ADDR_MODE_C_2K = 0x0807A340;
    const uint ADDR_MODE_D_1K = 0x0807A5E4;
    const uint ADDR_MODE_E_LP = 0x0807A888;
    static readonly uint[] MODE_ENTRIES = new uint[] {
        ADDR_MODE_A_8K, ADDR_MODE_B_4K, ADDR_MODE_C_2K, ADDR_MODE_D_1K, ADDR_MODE_E_LP
    };
    // 6 处活动模式 Mode A..D 调用点（不劫持 Mode E 0x08052B68 / 0x08052B96，保障低功耗/充电切换稳定）
    static readonly uint[,] MODE_CALL_SITES = new uint[,] {
        { 0x08052AA0, 0 }, { 0x08052B00, 0 },
        { 0x08052B38, 1 },
        { 0x08052B4E, 2 },
        { 0x08052B7C, 3 }, { 0x08052BA8, 3 },
    };

    const uint ADDR_SENSOR_WRITE  = 0x08079AE0;
    const uint ADDR_SENSOR_WAKE   = 0x08079B5C;
    const uint ADDR_SENSOR_SLEEP  = 0x08079C3C;
    const uint ADDR_SENSOR_READ   = 0x08079D0C;
    const uint ADDR_FLASH_SAVE    = 0x08055F24;
    const uint ADDR_HANDLE_PTR    = 0x0400AA9C;
    const uint ADDR_PERSIST_SLOT  = 0x04008BE4; // Block_A102 + 0x34 (零引用，CRC16 保护)

    static int Main(string[] args)
    {
        try
        {
            string stockExe = null;
            string outDir = null;
            if (args.Length >= 1 && File.Exists(args[0])) stockExe = Path.GetFullPath(args[0]);
            if (args.Length >= 2) outDir = Path.GetFullPath(args[1]);

            if (string.IsNullOrEmpty(stockExe))
            {
                string[] found = Directory.GetFiles(Environment.CurrentDirectory, "ViperV4Pro*1.04.01*.exe");
                if (found.Length == 0) found = Directory.GetFiles(AppDomain.CurrentDomain.BaseDirectory, "ViperV4Pro*1.04.01*.exe");
                if (found.Length > 0) stockExe = found[0];
            }

            if (string.IsNullOrEmpty(stockExe) || !File.Exists(stockExe))
            {
                Console.WriteLine("Razer Viper V4 Pro v" + FW_VER_STR + " Persistent Livehook (+16K Async) Offline Patch Builder");
                Console.WriteLine("==========================================================================");
                Console.WriteLine("Usage:");
                Console.WriteLine("  1) Drag & drop official 'ViperV4Pro_00E600E5_FirmwareUpdater_v1.04.01_r1.exe' onto PatchBuilderV7.exe");
                Console.WriteLine("  2) Or run: PatchBuilderV7.exe <stock_v1.04.01_updater.exe> [output_patched_dir]");
                return 1;
            }

            if (string.IsNullOrEmpty(outDir))
                outDir = Path.Combine(Path.GetDirectoryName(stockExe), "patched");
            Directory.CreateDirectory(outDir);

            string tmpDir = Path.Combine(outDir, ".viperv4_patch_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tmpDir);
            try
            {
                string stockRes = Path.Combine(tmpDir, "DeviceUpdater.resources");
                string stockSuit2 = Path.Combine(tmpDir, "Suit2.bin");
                string patchedSuit2 = Path.Combine(tmpDir, "Suit2_v" + FW_VER_STR + "_persist.bin");
                string patchedRes = Path.Combine(tmpDir, "DeviceUpdater_v" + FW_VER_STR + ".resources");
                string rollbackRes = Path.Combine(tmpDir, "DeviceUpdater_v" + RB_VER_STR + "_Rollback.resources");

                string livehookExe = Path.Combine(tmpDir, "ViperV4Pro_00E600E5_FirmwareUpdater_v" + FW_VER_STR + "_livehook_persist.exe");
                string rollbackExe = Path.Combine(tmpDir, "ViperV4Pro_00E600E5_FirmwareUpdater_v" + RB_VER_STR + "_StockRollback.exe");
                string stagedManifestPath = Path.Combine(tmpDir, "firmware_manifest.json");
                string finalLivehookExe = Path.Combine(outDir, Path.GetFileName(livehookExe));
                string finalRollbackExe = Path.Combine(outDir, Path.GetFileName(rollbackExe));
                string finalManifestPath = Path.Combine(outDir, "firmware_manifest.json");
                EnsureNewOutput(finalLivehookExe);
                EnsureNewOutput(finalRollbackExe);
                EnsureNewOutput(finalManifestPath);

                Console.WriteLine("Input stock updater: " + stockExe);
                ExtractFromStockUpdater(stockExe, stockRes, stockSuit2);

                byte[] suit2 = File.ReadAllBytes(stockSuit2);
                VerifyStockSuit2(suit2);

                uint applyAndSleepRt;
                uint[] modeDispatchRts;
                byte[] payload = AssemblePayload(PAYLOAD_RT_ADDR, out applyAndSleepRt, out modeDispatchRts);
                Console.WriteLine("Assembled v{0} payload: {1} bytes (0x{1:X}), mode_hook_and_sleep @ 0x{2:X8}", FW_VER_STR, payload.Length, applyAndSleepRt);
                if ((payload.Length & 3) != 0) throw new Exception("Payload must be 4-byte aligned");

                // 1. cmd 0x86 TBH -> 0x0094 (cmd 0x8e slot)
                suit2[CMD86_TBH_OFF] = 0x94;
                suit2[CMD86_TBH_OFF + 1] = 0x00;

                // 2. cmd 0x8e trampoline -> b.w PAYLOAD_RT_ADDR + 4x nop
                byte[] tramp = EncodeBW(CMD8E_RT_ADDR, PAYLOAD_RT_ADDR);
                Array.Copy(tramp, 0, suit2, CMD8E_OFF, 4);
                for (int i = 4; i < 12; i += 2) { suit2[CMD8E_OFF + i] = 0x00; suit2[CMD8E_OFF + i + 1] = 0xBF; }

                // 3. 挂钩 4 处 Mode A..D 结尾的 bl sensor_sleep -> bl applyAndSleepRt（排除 Mode E 以保充电/低功耗稳定）
                foreach (uint callRt in MODE_SLEEP_CALLS)
                {
                    int off = (int)(callRt - FLASH_BASE);
                    ushort orig1 = BitConverter.ToUInt16(suit2, off);
                    ushort orig2 = BitConverter.ToUInt16(suit2, off + 2);
                    bool isBl;
                    uint origTgt = DecodeBranch32(callRt, orig1, orig2, out isBl);
                    if (!isBl || origTgt != ADDR_SENSOR_SLEEP)
                        throw new Exception(string.Format("Expected bl sensor_sleep at 0x{0:X8}, got 0x{1:X8}", callRt, origTgt));
                    byte[] newBl = EncodeBL(callRt, applyAndSleepRt);
                    Array.Copy(newBl, 0, suit2, off, 4);
                }

                // 3b. 挂钩 6 处 Mode A..D 调用点，支持传感器内部 FPS 与 USB 轮询率独立解耦（离线候选逻辑，排除 Mode E；断电行为未验证）
                for (int ci = 0; ci < MODE_CALL_SITES.GetLength(0); ci++)
                {
                    uint callRt = MODE_CALL_SITES[ci, 0];
                    int mIdx = (int)MODE_CALL_SITES[ci, 1];
                    int off = (int)(callRt - FLASH_BASE);
                    bool isBl;
                    uint origTgt = DecodeBranch32(callRt, BitConverter.ToUInt16(suit2, off), BitConverter.ToUInt16(suit2, off + 2), out isBl);
                    if (!isBl || origTgt != MODE_ENTRIES[mIdx])
                        throw new Exception(string.Format("Expected bl Mode[{0}] (0x{1:X8}) at 0x{2:X8}, got 0x{3:X8}", mIdx, MODE_ENTRIES[mIdx], callRt, origTgt));
                    byte[] newBl = EncodeBL(callRt, modeDispatchRts[mIdx]);
                    Array.Copy(newBl, 0, suit2, off, 4);
                }

                // 4. 固件版本 -> FW_VER_STR（保留原厂 DEVVER_OFF 锚点校验 + 单点常量控制）
                if (suit2[DEVVER_OFF] != 0x01 || suit2[DEVVER_OFF + 1] != 0x04 || suit2[DEVVER_OFF + 2] != 0x01 || suit2[DEVVER_OFF + 3] != 0x00) throw new InvalidOperationException("Unexpected DEVVER_OFF anchor bytes");
                suit2[DEVVER_OFF + 0] = FW_VER_MAJOR;
                suit2[DEVVER_OFF + 1] = FW_VER_MINOR;
                suit2[DEVVER_OFF + 2] = FW_VER_PATCH;
                suit2[DEVVER_OFF + 3] = 0x00;

                // 5. 写入 payload 到 0xC97D8，并更新 MCUboot img_size 与 SHA-256 TLV
                int newImgSize = ORIG_IMG_SIZE + payload.Length;
                int newTlvOff = HDR_SIZE + newImgSize;
                if (newTlvOff < PAYLOAD_FILE_OFF || newTlvOff + 40 > 0xE5FE8 || newTlvOff + 40 > suit2.Length)
                    throw new InvalidOperationException("Suit2 payload + TLV exceeds image bounds");
                Array.Copy(payload, 0, suit2, PAYLOAD_FILE_OFF, payload.Length);
                Array.Copy(BitConverter.GetBytes((uint)newImgSize), 0, suit2, 12, 4);

                byte[] sha256;
                using (var sha = SHA256.Create()) sha256 = sha.ComputeHash(suit2, 0, newTlvOff);

                suit2[newTlvOff + 0] = 0x07; suit2[newTlvOff + 1] = 0x69;
                suit2[newTlvOff + 2] = 0x28; suit2[newTlvOff + 3] = 0x00;
                suit2[newTlvOff + 4] = 0x10; suit2[newTlvOff + 5] = 0x00;
                suit2[newTlvOff + 6] = 0x20; suit2[newTlvOff + 7] = 0x00;
                Array.Copy(sha256, 0, suit2, newTlvOff + 8, 32);

                File.WriteAllBytes(patchedSuit2, suit2);

                // 6. 静态反汇编全面验证
                VerifyPatchedSuit2(suit2, payload.Length, applyAndSleepRt, modeDispatchRts);

                // 7. 打包正式版更新器与通用原厂回滚包
                BuildResources(stockRes, patchedSuit2, patchedRes, FW_VER_STR);
                BuildResources(stockRes, stockSuit2, rollbackRes, RB_VER_STR);
                RepackUpdater(stockExe, patchedRes, livehookExe);
                RepackUpdater(stockExe, rollbackRes, rollbackExe);
                VerifyUpdater(stockExe, livehookExe, patchedSuit2, FW_VER_STR);
                VerifyUpdater(stockExe, rollbackExe, stockSuit2, RB_VER_STR);

                // 8. Stage the manifest beside both verified EXEs; publish it last as the completion record.
                WriteManifest(tmpDir, livehookExe, rollbackExe);
                if (!File.Exists(stagedManifestPath)) throw new IOException("Staged firmware manifest was not created");
                PublishOutputSet(
                    new string[] { livehookExe, rollbackExe, stagedManifestPath },
                    new string[] { finalLivehookExe, finalRollbackExe, finalManifestPath });

                Console.WriteLine("=== v" + FW_VER_STR + " OFFLINE CANDIDATE BUILD & VERIFIED OUTPUT SET PASSED ===");
                Console.WriteLine("Output directory: " + outDir);
                return 0;
            }
            finally
            {
                try { Directory.Delete(tmpDir, true); } catch { }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("ERROR: " + ex.Message);
            return 2;
        }
    }

    static void ExtractFromStockUpdater(string stockExePath, string outResPath, string outSuit2Path)
    {
        byte[] exeBytes = File.ReadAllBytes(stockExePath);
        if (exeBytes.Length < SFX_ZIP_START + 1024) throw new Exception("Input file is not a valid Razer Viper V4 Pro v1.04.01 updater.");
        uint zipSize = BitConverter.ToUInt32(exeBytes, SFX_ZIP_SIZE_OFF);
        if (zipSize == 0 || zipSize > (uint)(exeBytes.Length - SFX_ZIP_START)) throw new Exception("Embedded ZIP offset mismatch (only v1.04.01_r1 updater is supported).");

        byte[] resBytes = null;
        using (var ms = new MemoryStream(exeBytes, SFX_ZIP_START, (int)zipSize, false))
        using (var za = new ZipArchive(ms, ZipArchiveMode.Read))
        {
            foreach (var e in za.Entries)
                if (e.FullName.Equals("DeviceUpdater.resources", StringComparison.OrdinalIgnoreCase))
                    using (var s = e.Open()) using (var rms = new MemoryStream()) { s.CopyTo(rms); resBytes = rms.ToArray(); }
        }
        if (resBytes == null) throw new Exception("DeviceUpdater.resources not found inside stock updater.");
        File.WriteAllBytes(outResPath, resBytes);

        var chunks = new byte[920][];
        using (var rr = new ResourceReader(outResPath))
        {
            var en = rr.GetEnumerator();
            while (en.MoveNext())
            {
                string k = (string)en.Key;
                int idx;
                if (k.StartsWith("Suit2FWData") && int.TryParse(k.Substring(11), out idx) && idx >= 0 && idx < chunks.Length)
                    chunks[idx] = (byte[])en.Value;
            }
        }
        using (var ms = new MemoryStream())
        {
            for (int i = 0; i < 920; i++)
            {
                if (chunks[i] == null) throw new Exception("Missing Suit2FWData chunk " + i);
                ms.Write(chunks[i], 0, chunks[i].Length);
            }
            byte[] s2 = ms.ToArray();
            if (Sha256Hex(s2) != "069B584A7E4D49FBC27CC44CF2704B933694F71C1B8F01006E53BAA1BA7A3472")
                throw new Exception("Stock Suit2.bin SHA-256 mismatch! Only official v1.04.01_r1 firmware is supported.");
            File.WriteAllBytes(outSuit2Path, s2);
        }
        Console.WriteLine("Extracted verified stock v1.04.01 Suit2.bin (942,080 bytes).");
    }

    static void WriteManifest(string outDir, string livehookExe, string rollbackExe)
    {
        string lhSha = Sha256Hex(File.ReadAllBytes(livehookExe));
        string rbSha = Sha256Hex(File.ReadAllBytes(rollbackExe));
        string json = "{\n" +
            "  \"channel\": \"ViperConfig4 Release Channel\",\n" +
            "  \"officialSupportUrl\": \"https://mysupport.razer.com/app/answers/detail/a_id/20803/\",\n" +
            "  \"officialStockVersion\": \"1.04.01\",\n" +
            "  \"releases\": [\n" +
            "    {\n" +
            "      \"version\": \"" + FW_VER_STR + "\",\n" +
            "      \"title\": \"v" + FW_VER_STR + " Livehook 离线研究候选（帧同步/传感器配置映射；真机 NOT VERIFIED）\",\n" +
            "      \"date\": \"2026-12-27\",\n" +
            "      \"type\": \"custom\",\n" +
            "      \"file\": \"ViperV4Pro_00E600E5_FirmwareUpdater_v" + FW_VER_STR + "_livehook_persist.exe\",\n" +
            "      \"sha256\": \"" + lhSha + "\",\n" +
            "      \"notes\": [\n" +
            "        \"源码包含多档帧同步与配置重放候选逻辑；实体设备是否接受、切档行为、断电保持和性能表现均未完成真机验证。\",\n" +
            "        \"源码包含槽位清理命令路径；设备端槽位布局、写入和清理效果均未实测。\",\n" +
            "        \"本清单只描述离线源码检查点，不构成防砖、安全性、兼容性或真机生效保证。\"\n" +
            "      ]\n" +
            "    }\n" +
            "  ],\n" +
            "  \"rollback\": {\n" +
            "    \"targetStockVersion\": \"1.04.01\",\n" +
            "    \"updaterCompareVersion\": \"" + RB_VER_STR + "\",\n" +
            "    \"title\": \"离线原厂恢复候选 v1.04.01 (" + RB_VER_STR + ")\",\n" +
            "    \"file\": \"ViperV4Pro_00E600E5_FirmwareUpdater_v" + RB_VER_STR + "_StockRollback.exe\",\n" +
            "    \"sha256\": \"" + rbSha + "\",\n" +
            "    \"notes\": [\n" +
            "      \"内嵌与雷蛇官方 v1.04.01_r1 逐字节完全一致的原厂 Suit2.bin 鼠标固件镜像。\",\n" +
            "      \"候选内容来自离线校验的官方原版 Suit2.bin；设备是否接受降级及恢复效果均未完成真机验证。\",\n" +
            "      \"本候选不提供已验证的刷写步骤，不要据此运行更新器或执行设备写入。\"\n" +
            "    ]\n" +
            "  }\n" +
            "}\n";
        WriteNewFile(Path.Combine(outDir, "firmware_manifest.json"), new UTF8Encoding(false).GetBytes(json));
        Console.WriteLine("Wrote patched\\firmware_manifest.json");
    }

    static void EnsureNewOutput(string path)
    {
        try { File.GetAttributes(path); throw new IOException("Refusing to overwrite existing output: " + path); }
        catch (FileNotFoundException) { }
        catch (DirectoryNotFoundException) { }
    }

    static void WriteNewFile(string path, byte[] bytes)
    {
        using (var fs = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None))
        {
            fs.Write(bytes, 0, bytes.Length);
            fs.Flush(true);
        }
    }

    const uint FILE_READ_ATTRIBUTES = 0x00000080;
    const uint DELETE_ACCESS = 0x00010000;
    const uint FILE_SHARE_ALL = 0x00000007;
    const uint OPEN_EXISTING = 3;
    const uint FILE_FLAG_OPEN_REPARSE_POINT = 0x00200000;
    const uint FILE_ATTRIBUTE_REPARSE_POINT = 0x00000400;
    const int FileDispositionInfo = 4;

    [StructLayout(LayoutKind.Sequential)]
    struct BY_HANDLE_FILE_INFORMATION
    {
        public uint FileAttributes;
        public System.Runtime.InteropServices.ComTypes.FILETIME CreationTime;
        public System.Runtime.InteropServices.ComTypes.FILETIME LastAccessTime;
        public System.Runtime.InteropServices.ComTypes.FILETIME LastWriteTime;
        public uint VolumeSerialNumber;
        public uint FileSizeHigh;
        public uint FileSizeLow;
        public uint NumberOfLinks;
        public uint FileIndexHigh;
        public uint FileIndexLow;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct FILE_DISPOSITION_INFO
    {
        [MarshalAs(UnmanagedType.Bool)]
        public bool DeleteFile;
    }

    struct FileIdentity : IEquatable<FileIdentity>
    {
        public uint VolumeSerialNumber;
        public uint FileIndexHigh;
        public uint FileIndexLow;
        public bool Equals(FileIdentity other)
        {
            return VolumeSerialNumber == other.VolumeSerialNumber &&
                   FileIndexHigh == other.FileIndexHigh && FileIndexLow == other.FileIndexLow;
        }
    }

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true, EntryPoint = "CreateFileW")]
    static extern SafeFileHandle CreateFileW(string fileName, uint desiredAccess, uint shareMode,
        IntPtr securityAttributes, uint creationDisposition, uint flagsAndAttributes, IntPtr templateFile);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    static extern bool GetFileInformationByHandle(SafeFileHandle handle, out BY_HANDLE_FILE_INFORMATION info);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    static extern bool SetFileInformationByHandle(SafeFileHandle handle, int fileInformationClass,
        ref FILE_DISPOSITION_INFO info, uint bufferSize);

    static FileIdentity GetFileIdentity(string path)
    {
        using (SafeFileHandle handle = CreateFileW(path, FILE_READ_ATTRIBUTES, FILE_SHARE_ALL,
            IntPtr.Zero, OPEN_EXISTING, FILE_FLAG_OPEN_REPARSE_POINT, IntPtr.Zero))
        {
            if (handle.IsInvalid) throw new IOException("Cannot open file identity handle: " + path, Marshal.GetLastWin32Error());
            BY_HANDLE_FILE_INFORMATION info;
            if (!GetFileInformationByHandle(handle, out info))
                throw new IOException("Cannot read file identity: " + path, Marshal.GetLastWin32Error());
            if ((info.FileAttributes & FILE_ATTRIBUTE_REPARSE_POINT) != 0)
                throw new IOException("Reparse-point output is not allowed: " + path);
            return new FileIdentity {
                VolumeSerialNumber = info.VolumeSerialNumber,
                FileIndexHigh = info.FileIndexHigh,
                FileIndexLow = info.FileIndexLow
            };
        }
    }

    static bool DeleteFileIfIdentityMatches(string path, FileIdentity expected)
    {
        using (SafeFileHandle handle = CreateFileW(path, DELETE_ACCESS | FILE_READ_ATTRIBUTES, FILE_SHARE_ALL,
            IntPtr.Zero, OPEN_EXISTING, FILE_FLAG_OPEN_REPARSE_POINT, IntPtr.Zero))
        {
            if (handle.IsInvalid)
            {
                int error = Marshal.GetLastWin32Error();
                if (error == 2 || error == 3) return true; // already absent
                throw new IOException("Cannot open published file for identity-checked cleanup: " + path, error);
            }
            BY_HANDLE_FILE_INFORMATION info;
            if (!GetFileInformationByHandle(handle, out info))
                throw new IOException("Cannot read published file identity: " + path, Marshal.GetLastWin32Error());
            if ((info.FileAttributes & FILE_ATTRIBUTE_REPARSE_POINT) != 0) return false;
            var actual = new FileIdentity {
                VolumeSerialNumber = info.VolumeSerialNumber,
                FileIndexHigh = info.FileIndexHigh,
                FileIndexLow = info.FileIndexLow
            };
            if (!actual.Equals(expected)) return false;
            var disposition = new FILE_DISPOSITION_INFO { DeleteFile = true };
            if (!SetFileInformationByHandle(handle, FileDispositionInfo, ref disposition,
                (uint)Marshal.SizeOf(typeof(FILE_DISPOSITION_INFO))))
                throw new IOException("Cannot delete owned published file by handle: " + path, Marshal.GetLastWin32Error());
            return true;
        }
    }

    sealed class PublishedFile
    {
        public string Path;
        public FileIdentity Identity;
        public bool MoveCompleted;
    }

    internal static void PublishOutputSetForTest(string[] stagedPaths, string[] finalPaths, Action<int, string> afterMove)
    {
        PublishOutputSet(stagedPaths, finalPaths, null, afterMove);
    }

    internal static void PublishOutputSetForTest(string[] stagedPaths, string[] finalPaths,
        Action<int, string> beforeMove, Action<int, string> afterMove)
    {
        PublishOutputSet(stagedPaths, finalPaths, beforeMove, afterMove);
    }

    static void PublishOutputSet(string[] stagedPaths, string[] finalPaths)
    {
        PublishOutputSet(stagedPaths, finalPaths, null, null);
    }

    static void PublishOutputSet(string[] stagedPaths, string[] finalPaths, Action<int, string> afterMove)
    {
        PublishOutputSet(stagedPaths, finalPaths, null, afterMove);
    }

    static void PublishOutputSet(string[] stagedPaths, string[] finalPaths,
        Action<int, string> beforeMove, Action<int, string> afterMove)
    {
        if (stagedPaths == null || finalPaths == null || stagedPaths.Length == 0 || stagedPaths.Length != finalPaths.Length)
            throw new ArgumentException("Staged/final output arrays must have the same non-zero length");
        for (int i = 0; i < finalPaths.Length; i++) EnsureNewOutput(finalPaths[i]);
        var published = new List<PublishedFile>();
        try
        {
            for (int i = 0; i < stagedPaths.Length; i++)
            {
                if (!File.Exists(stagedPaths[i])) throw new FileNotFoundException("Staged output missing", stagedPaths[i]);
                FileIdentity stagedIdentity = GetFileIdentity(stagedPaths[i]);
                byte[] stagedBytes = File.ReadAllBytes(stagedPaths[i]);
                string expectedSha = Sha256Hex(stagedBytes);
                if (!GetFileIdentity(stagedPaths[i]).Equals(stagedIdentity))
                    throw new IOException("Staged output identity changed before move: " + stagedPaths[i]);

                var item = new PublishedFile { Path = finalPaths[i], Identity = stagedIdentity, MoveCompleted = false };
                published.Add(item); // record intent, but rollback may touch the path only after Move succeeds
                if (beforeMove != null) beforeMove(i, finalPaths[i]);
                // Recheck after the injectable race point; a competing same-inode hard link
                // is still an existing directory entry and must not be treated as ours.
                EnsureNewOutput(finalPaths[i]);
                File.Move(stagedPaths[i], finalPaths[i]);
                item.MoveCompleted = true;
                if (afterMove != null) afterMove(i, finalPaths[i]);

                if (!GetFileIdentity(finalPaths[i]).Equals(stagedIdentity))
                    throw new IOException("Published output identity mismatch: " + finalPaths[i]);
                var info = new FileInfo(finalPaths[i]);
                if (info.Length != stagedBytes.Length || Sha256Hex(File.ReadAllBytes(finalPaths[i])) != expectedSha)
                    throw new IOException("Published output readback mismatch: " + finalPaths[i]);
            }
        }
        catch (Exception publishError)
        {
            var cleanupErrors = new List<string>();
            for (int i = published.Count - 1; i >= 0; i--)
            {
                PublishedFile item = published[i];
                try
                {
                    // A failed Move never transferred ownership of the destination path.
                    // In particular, do not delete an external hard link to the staged inode.
                    if (item.MoveCompleted)
                    {
                        bool removed = DeleteFileIfIdentityMatches(item.Path, item.Identity);
                        if (!removed)
                            cleanupErrors.Add("Ownership changed; preserved " + item.Path);
                    }
                }
                catch (Exception cleanupError) { cleanupErrors.Add(item.Path + ": " + cleanupError.Message); }
            }
            if (cleanupErrors.Count > 0) throw new AggregateException("Output-set publication failed and rollback was incomplete: " + String.Join("; ", cleanupErrors), publishError);
            throw;
        }
    }

    static void VerifyStockSuit2(byte[] s2)
    {
        if (s2.Length != 942080) throw new Exception("Bad Suit2 size");
        if (BitConverter.ToUInt32(s2, 0) != 0x96F3B83D) throw new Exception("Bad MCUboot magic");
        if (BitConverter.ToUInt32(s2, 12) != ORIG_IMG_SIZE) throw new Exception("Bad orig img_size");
        if (BitConverter.ToUInt16(s2, CMD86_TBH_OFF) != 0x001C) throw new Exception("Bad cmd 0x86 TBH");
    }

    static byte[] AssemblePayload(uint baseAddr, out uint modeHookRtAddr, out uint[] modeDispatchRts)
    {
        var code = new List<byte>();
        var labels = new Dictionary<string, int>();
        var fixups = new List<Tuple<int, string, string>>(); // off, kind, targetLabel

        Action<ushort> emit16 = (hw) => { code.Add((byte)(hw & 0xFF)); code.Add((byte)((hw >> 8) & 0xFF)); };
        Action<uint> emitBL = (tgt) => { code.AddRange(EncodeBL(baseAddr + (uint)code.Count, tgt)); };
        Action<uint> emitBW = (tgt) => { code.AddRange(EncodeBW(baseAddr + (uint)code.Count, tgt)); };
        Action<string> label = (n) => { labels[n] = code.Count; };
        Action<string, string> br16 = (kind, tgt) => { fixups.Add(Tuple.Create(code.Count, kind, tgt)); emit16(0xBF00); };
        Action<string> blLocal = (tgt) => { fixups.Add(Tuple.Create(code.Count, "bl_local", tgt)); emit16(0xBF00); emit16(0xBF00); };

        // ============================================================
        // 函数 1: cmd 0x86 handler (op=1 write, 2 read, 3 persist+apply, 4 read persist)
        // r4 = 0x04008670, 栈已由 Class 11 push {r4, r5, r6, lr}
        // First filter cmd_id ([r4, #7]): only 0x86 enters livehook; stock 0x8E executes original code!
        // ============================================================
        emit16(0x79E0); // ldrb r0, [r4, #7] (cmd_id)
        emit16(0x2886); // cmp r0, #0x86
        br16("beq", "cmd86_entry");
        emit16(0x2304); // movs r3, #4 (exact stock cmd 0x8E code)
        emit16(0x60A3); // str r3, [r4, #8]
        emit16(0x2312); // movs r3, #0x12
        emit16(0x021B); // lsls r3, r3, #8 (0x1200)
        emit16(0x3308); // adds r3, #0x08  (0x1208 — exact stock cmd 0x8E value in pure 16-bit Thumb)
        emit16(0x81A3); // strh r3, [r4, #0xC]
        emitBW(0x080555FEu); // b.w Class 11 common exit
        label("cmd86_entry");
        emit16(0x7A20); // ldrb r0, [r4, #8] (op)
        emit16(0x2801); // cmp r0, #1
        br16("beq", "op_rw");
        emit16(0x2802); // cmp r0, #2
        br16("beq", "op_rw");
        emit16(0x2803); // cmp r0, #3
        br16("beq", "op_persist_write");
        emit16(0x2804); // cmp r0, #4
        br16("beq", "op_persist_read");
        emit16(0x281F); // cmp r0, #0x1F
        br16("bne", "op_bad");
        br16("b", "op_auth");
        label("op_bad");
        emit16(0x2305); // movs r3, #5
        emit16(0x7023); // strb r3, [r4, #0]
        emit16(0xBD70); // pop {r4, r5, r6, pc}

        // --- op == 1 / 2: 实时单寄存器读写 ---
        label("op_rw");
        emit16(0x7963); // ldrb r3, [r4, #5] (data_size)
        emit16(0x2B04); // cmp r3, #4
        br16("bcc", "op_bad");
        emit16(0x7A63); // ldrb r3, [r4, #9] (bank)
        emit16(0x2B18); // cmp r3, #0x18
        br16("bhi", "op_bad");
        emit16(0x7AA3); // ldrb r3, [r4, #10] (reg)
        emit16(0x2B7F); // cmp r3, #0x7F
        br16("bcs", "op_bad");
        br16("ldr_r3_pool", "pool_handle_ptr");
        emit16(0x681D); // ldr r5, [r3, #0]
        emit16(0x2D00); // cmp r5, #0
        br16("bne", "rw_handle_ok");
        emit16(0x2303); // movs r3, #3
        emit16(0x7023); // strb r3, [r4, #0]
        emit16(0xBD70); // pop {r4, r5, r6, pc}

        label("rw_handle_ok");
        emitBL(ADDR_SENSOR_WAKE);
        emit16(0x4628); // mov r0, r5
        emit16(0x217F); // movs r1, #0x7f
        emit16(0x7A62); // ldrb r2, [r4, #9] (bank)
        emitBL(ADDR_SENSOR_WRITE);
        emit16(0x4606); // mov r6, r0

        emit16(0x7A23); // ldrb r3, [r4, #8] (op)
        emit16(0x2B01); // cmp r3, #1
        br16("bne", "rw_read");
        emit16(0x4628); // mov r0, r5
        emit16(0x7AA1); // ldrb r1, [r4, #10] (reg)
        emit16(0x7AE2); // ldrb r2, [r4, #11] (val)
        emitBL(ADDR_SENSOR_WRITE);
        emit16(0x4306); // orrs r6, r0
        br16("b", "rw_restore_bank");

        label("rw_read");
        emit16(0x4628); // mov r0, r5
        emit16(0x7AA1); // ldrb r1, [r4, #10] (reg)
        emit16(0x1C22); // adds r2, r4, #0
        emit16(0x320B); // adds r2, #11
        emitBL(ADDR_SENSOR_READ);
        emit16(0x4306); // orrs r6, r0

        label("rw_restore_bank");
        emit16(0x4628); // mov r0, r5
        emit16(0x217F); // movs r1, #0x7f
        emit16(0x2200); // movs r2, #0
        emitBL(ADDR_SENSOR_WRITE);
        emit16(0x4306); // orrs r6, r0
        emitBL(ADDR_SENSOR_SLEEP);
        emit16(0x2E00); // cmp r6, #0
        br16("bne", "rw_fail");
        emit16(0x23AA); // movs r3, #0xAA
        emit16(0x7223); // strb r3, [r4, #8]
        emit16(0xBD70); // pop {r4, r5, r6, pc}
        label("rw_fail");
        emit16(0x2303); // movs r3, #3
        emit16(0x7023); // strb r3, [r4, #0]
        emit16(0xBD70); // pop {r4, r5, r6, pc}

        // --- op == 3: 持久化写入到 Block_A102 +0x34 并调用原厂 Flash 保存 + 立即生效 ---
        label("op_persist_write");
        emit16(0x7963); // ldrb r3, [r4, #5] (data_size)
        emit16(0x2B02); // cmp r3, #2 (at least op + flags)
        br16("bcc", "op_bad");
        br16("ldr_r5_pool", "pool_persist_slot");
        emit16(0x7A63); // ldrb r3, [r4, #9] (flags)
        emit16(0x2BFF); // cmp r3, #0xFF (0xFF = 清除持久化恢复原厂)
        br16("bne", "pw_chk_len");
        emit16(0x2300); // movs r3, #0
        emit16(0x602B); // str  r3, [r5, #0] (清零 0x04008BE4..8BE7: magic/flags/deadzone/landA)
        emit16(0x606B); // str  r3, [r5, #4] (清零 0x04008BE8..8BEB: landB/fpsOverride/reserved)
        emit16(0x2002); // movs r0, #2 (Block_A102)
        emitBL(ADDR_FLASH_SAVE);
        emit16(0x23AA); // movs r3, #0xAA
        emit16(0x7223); // strb r3, [r4, #8]
        emit16(0xBD70); // pop {r4, r5, r6, pc}

        label("pw_chk_len");
        emit16(0x7962); // ldrb r2, [r4, #5] (data_size)
        emit16(0x2A06); // cmp r2, #6 (op + flags + dz + landA + landB + fpsOvr)
        br16("bcc", "op_bad");
        // v1.13.00: flags=0x18 (bit3 oc16k | bit4 frameSyncOff) 表示 16K 异步，放行；保留 fpsOverride <= 4 上界校验
        emit16(0x7B62); // ldrb r2, [r4, #13] (fpsOverride)
        emit16(0x2A04); // cmp r2, #4
        br16("bhi", "op_bad");
        label("pw_store");
        emit16(0x22A5); // movs r2, #0xA5 (magic)
        emit16(0x702A); // strb r2, [r5, #0]
        emit16(0x706B); // strb r3, [r5, #1] (flags)
        emit16(0x7AA3); // ldrb r3, [r4, #10] (deadzone)
        emit16(0x70AB); // strb r3, [r5, #2]
        emit16(0x7AE3); // ldrb r3, [r4, #11] (land_12_4d)
        emit16(0x70EB); // strb r3, [r5, #3]
        emit16(0x7B23); // ldrb r3, [r4, #12] (land_24_54)
        emit16(0x712B); // strb r3, [r5, #4]
        emit16(0x7B63); // ldrb r3, [r4, #13] (fpsOverride: 0=Auto,1=2K,2=4K,3=8K,4=16K)
        emit16(0x716B); // strb r3, [r5, #5]
        emit16(0x2002); // movs r0, #2 (Block_A102 -> 自动算 CRC16 并写板载 Flash!)
        emitBL(ADDR_FLASH_SAVE);
        br16("ldr_r3_pool", "pool_handle_ptr");
        emit16(0x681B); // ldr r3, [r3, #0]
        emit16(0x2B00); // cmp r3, #0
        br16("beq", "pw_skip_apply");
        emitBL(ADDR_SENSOR_WAKE);
        blLocal("apply_persistent_cfg");
        emitBL(ADDR_SENSOR_SLEEP);
        label("pw_skip_apply");
        emit16(0x23AA); // movs r3, #0xAA
        emit16(0x7223); // strb r3, [r4, #8]
        emit16(0xBD70); // pop {r4, r5, r6, pc}

        // --- op == 4: 读取当前持久化配置 ---
        label("op_persist_read");
        emit16(0x7963); // ldrb r3, [r4, #5] (data_size)
        emit16(0x2B07); // cmp r3, #7
        br16("bcc", "op_bad");
        br16("ldr_r5_pool", "pool_persist_slot");
        emit16(0x23AA); // movs r3, #0xAA
        emit16(0x7223); // strb r3, [r4, #8]
        emit16(0x782B); // ldrb r3, [r5, #0] (magic)
        emit16(0x7263); // strb r3, [r4, #9]
        emit16(0x786B); // ldrb r3, [r5, #1] (flags)
        emit16(0x72A3); // strb r3, [r4, #10]
        emit16(0x78AB); // ldrb r3, [r5, #2] (deadzone)
        emit16(0x72E3); // strb r3, [r4, #11]
        emit16(0x78EB); // ldrb r3, [r5, #3] (land_12_4d)
        emit16(0x7323); // strb r3, [r4, #12]
        emit16(0x792B); // ldrb r3, [r5, #4] (land_24_54)
        emit16(0x7363); // strb r3, [r4, #13]
        emit16(0x796B); // ldrb r3, [r5, #5] (fpsOverride)
        emit16(0x73A3); // strb r3, [r4, #14]
        emit16(0xBD70); // pop {r4, r5, r6, pc}

        // --- op == 0x1F: author fingerprint (XOR 0x5A obfuscated, zero plaintext) ---
        label("op_auth");
        emit16(0x7963); // ldrb r3, [r4, #5] (data_size)
        emit16(0x2B11); // cmp r3, #17
        br16("bcs", "op_auth_ok");
        br16("b", "op_bad");
        label("op_auth_ok");
        emit16(0x215A); // movs r1, #0x5A
        emit16(0x22AA); // movs r2, #0xAA
        emit16(0x7222); // strb r2, [r4, #8]
        byte[] authRaw = new byte[14];
        authRaw[0] = (byte)'S'; authRaw[1] = (byte)'Y'; authRaw[2] = 0x01; authRaw[3] = 0x34;
        byte[] authEncHandle = new byte[] { 0x2B, 0x33, 0x37, 0x35, 0x29, 0x3B, 0x31, 0x2F, 0x23, 0x2F };
        for (int ak = 0; ak < 10; ak++) authRaw[4 + ak] = (byte)(authEncHandle[ak] ^ 0x5A);
        byte authXor = 0xA5, authSum = 0;
        for (int ak = 0; ak < 14; ak++) { authXor ^= authRaw[ak]; authSum = (byte)(authSum + authRaw[ak]); }
        byte[] authFull = new byte[16];
        Array.Copy(authRaw, authFull, 14); authFull[14] = authXor; authFull[15] = authSum;
        for (int ak = 0; ak < 16; ak++)
        {
            byte eb = (byte)(authFull[ak] ^ 0x5A);
            emit16((ushort)(0x2200 | eb)); // movs r2, #eb
            emit16(0x404A);                // eors r2, r1
            emit16((ushort)(0x7022 | ((9 + ak) << 6))); // strb r2, [r4, #(9+ak)]
        }
        emit16(0xBD70); // pop {r4, r5, r6, pc}

        // ============================================================
        // 函数 2: mode_hook_and_sleep (5 个 Mode A..E 结尾调用)
        // ============================================================
        label("mode_hook_and_sleep");
        emit16(0xB508); // push {r3, lr} (8-byte stack align)
        blLocal("apply_persistent_cfg");
        emit16(0xE8BD); emit16(0x4008); // pop.w {r3, lr}
        emitBW(ADDR_SENSOR_SLEEP);

        // ============================================================
        // 函数 3: apply_persistent_cfg (传感器已唤醒时自动写入 5 项持久化配置)
        // ============================================================
        label("apc_early_ret");
        emit16(0xB001); // add sp, #4
        emit16(0xBDF0); // pop {r4, r5, r6, r7, pc}

        label("apply_persistent_cfg");
        emit16(0xB5F0); // push {r4, r5, r6, r7, lr}
        emit16(0xB081); // sub sp, #4 (temp byte @ [sp, #0], 栈 24 字节 8B 对齐!)
        emit16(0x2000); // movs r0, #0
        emit16(0x9000); // str r0, [sp, #0]
        br16("ldr_r5_pool", "pool_persist_slot");
        emit16(0x7828); // ldrb r0, [r5, #0] (magic)
        emit16(0x28A5); // cmp r0, #0xA5
        br16("bne", "apc_early_ret");
        br16("ldr_r3_pool", "pool_handle_ptr");
        emit16(0x681C); // ldr r4, [r3, #0] (sensor handle)
        emit16(0x2C00); // cmp r4, #0
        br16("beq", "apc_early_ret");
        emit16(0x786E); // ldrb r6, [r5, #1] (flags)

        // 1) bank 0 reg 0x40 bit7 = flags & 1
        emit16(0x4620); // mov r0, r4
        emit16(0x217F); // movs r1, #0x7F
        emit16(0x2200); // movs r2, #0
        emitBL(ADDR_SENSOR_WRITE);
        emit16(0x4620); // mov r0, r4
        emit16(0x2140); // movs r1, #0x40
        emit16(0x466A); // mov r2, sp
        emitBL(ADDR_SENSOR_READ);
        emit16(0x2800); // cmp r0, #0
        br16("bne", "apc_56");
        emit16(0x9800); // ldr r0, [sp, #0]
        emit16(0x227F); // movs r2, #0x7F
        emit16(0x4002); // ands r2, r0
        emit16(0x2301); // movs r3, #1
        emit16(0x4233); // tst r3, r6
        br16("beq", "apc_40_w");
        emit16(0x2380); // movs r3, #0x80
        emit16(0x431A); // orrs r2, r3
        label("apc_40_w");
        emit16(0x4620); // mov r0, r4
        emit16(0x2140); // movs r1, #0x40
        emitBL(ADDR_SENSOR_WRITE);

        label("apc_56");
        // 2) bank 0 reg 0x56 = (flags & 2) ? 0x0D : 0x00
        emit16(0x2200); // movs r2, #0
        emit16(0x2302); // movs r3, #2
        emit16(0x4233); // tst r3, r6
        br16("beq", "apc_56_w");
        emit16(0x220D); // movs r2, #0x0D
        label("apc_56_w");
        emit16(0x4620); // mov r0, r4
        emit16(0x2156); // movs r1, #0x56
        emitBL(ADDR_SENSOR_WRITE);

        // 3) bank 5 reg 0x44 bit6 = flags & 4
        emit16(0x4620); emit16(0x217F); emit16(0x2205); emitBL(ADDR_SENSOR_WRITE);
        emit16(0x4620); emit16(0x2144); emit16(0x466A); emitBL(ADDR_SENSOR_READ);
        emit16(0x2800); // cmp r0, #0
        br16("bne", "apc_66b");
        emit16(0x9800); // ldr r0, [sp, #0]
        emit16(0x22BF); // movs r2, #0xBF
        emit16(0x4002); // ands r2, r0
        emit16(0x2304); // movs r3, #4
        emit16(0x4233); // tst r3, r6
        br16("beq", "apc_544_w");
        emit16(0x2340); // movs r3, #0x40
        emit16(0x431A); // orrs r2, r3
        label("apc_544_w");
        emit16(0x4620); emit16(0x2144); emitBL(ADDR_SENSOR_WRITE);

        label("apc_66b");
        // 4) bank 6 reg 0x6B low6 = [r5, #2] & 0x3F
        emit16(0x4620); emit16(0x217F); emit16(0x2206); emitBL(ADDR_SENSOR_WRITE);
        emit16(0x4620); emit16(0x216B); emit16(0x466A); emitBL(ADDR_SENSOR_READ);
        emit16(0x2800); // cmp r0, #0
        br16("bne", "apc_c4d");
        emit16(0x9800); // ldr r0, [sp, #0]
        emit16(0x22C0); // movs r2, #0xC0
        emit16(0x4002); // ands r2, r0
        emit16(0x78AB); // ldrb r3, [r5, #2] (deadzone)
        emit16(0x203F); // movs r0, #0x3F
        emit16(0x4003); // ands r3, r0
        emit16(0x431A); // orrs r2, r3
        emit16(0x4620); emit16(0x216B); emitBL(ADDR_SENSOR_WRITE);

        label("apc_c4d");
        // 5) bank 12 reg 0x4D = [r5, #3]
        emit16(0x4620); emit16(0x217F); emit16(0x220C); emitBL(ADDR_SENSOR_WRITE);
        emit16(0x4620); emit16(0x214D); emit16(0x78EA); emitBL(ADDR_SENSOR_WRITE); // ldrb r2, [r5, #3]

        // 6) bank 24 reg 0x54 = [r5, #4]
        emit16(0x4620); emit16(0x217F); emit16(0x2218); emitBL(ADDR_SENSOR_WRITE);
        emit16(0x4620); emit16(0x2154); emit16(0x792A); emitBL(ADDR_SENSOR_WRITE); // ldrb r2, [r5, #4]

        // 6b) v1.13.00 融合: 全五档（1K/2K/4K/8K/16K）帧同步关闭 (flags bit4 = 0x10) 与 16K 高频 (flags bit3 = 0x08)
        // 当前已在 bank 24；先检查 frameSyncOff，再严格核验 (b24:40==0x41, b24:41, b6:57) 配对，并保留每步 SPI 读回 cmp r0,#0 护栏
        emit16(0x2310); // movs r3, #0x10 (frameSyncOff)
        emit16(0x4233); // tst r3, r6
        br16("beq", "apc_chk_16k");
        emit16(0x4620); emit16(0x2140); emit16(0x466A); emitBL(ADDR_SENSOR_READ); // read b24:0x40
        emit16(0x2800); // cmp r0, #0
        br16("bne", "apc_fsoff_bail");
        emit16(0x9800); // ldr r0, [sp, #0]
        emit16(0xB2C0); // uxtb r0, r0
        emit16(0x2841); // cmp r0, #0x41 (仅在活动锁相运行态下切换为异步)
        br16("bne", "apc_fsoff_bail");
        emit16(0x4620); emit16(0x2141); emit16(0x466A); emitBL(ADDR_SENSOR_READ); // read b24:0x41
        emit16(0x2800); // cmp r0, #0
        br16("bne", "apc_fsoff_bail");
        emit16(0x9800); // ldr r0, [sp, #0]
        emit16(0xB2C7); // uxtb r7, r0 (暂存原 b24:41 档位: 0x10=16K, 0x11=8K, 0x12=4K, 0x13=2K, 0x14=1K)
        // 切到 bank 6 读 b6:0x57 核验与 Mode A..D 的精确配对（天然排除 Mode E 低电 0x0D 与异常态）
        emit16(0x4620); emit16(0x217F); emit16(0x2206); emitBL(ADDR_SENSOR_WRITE); // bank 6
        emit16(0x4620); emit16(0x2157); emit16(0x466A); emitBL(ADDR_SENSOR_READ);  // read b6:0x57
        emit16(0x2800); // cmp r0, #0
        br16("bne", "apc_fsoff_bail");
        emit16(0x9800); // ldr r0, [sp, #0]
        emit16(0xB2C0); // uxtb r0, r0 (r0 = b6:0x57)

        // 核验 Mode A: (b24:41==0x11 || 0x10) && b6:57==0x64（若 flags & 0x08 则写入 0x10 16K 异步，否则 0x11 8K 异步）
        emit16(0x2F11); // cmp r7, #0x11
        br16("beq", "apc_fs_modea");
        emit16(0x2F10); // cmp r7, #0x10 (兼容从 16K 锁相直接切到 8K/16K 异步)
        br16("bne", "apc_fs_chk4k");
        label("apc_fs_modea");
        emit16(0x2864); // cmp r0, #0x64
        br16("bne", "apc_fsoff_bail");
        emit16(0x2711); // movs r7, #0x11 (默认 8K 异步)
        emit16(0x2308); // movs r3, #0x08 (oc16k bit3)
        emit16(0x4233); // tst r3, r6
        br16("beq", "apc_fs_apply");
        emit16(0x2710); // movs r7, #0x10 (16K 异步：仅在 Mode A 入口生效)
        br16("b", "apc_fs_apply");

        // 核验 Mode B: b24:41==0x12 && b6:57==0x32 (无线 4K)
        label("apc_fs_chk4k");
        emit16(0x2F12); // cmp r7, #0x12
        br16("bne", "apc_fs_chk2k");
        emit16(0x2832); // cmp r0, #0x32
        br16("bne", "apc_fsoff_bail");
        br16("b", "apc_fs_apply");

        // 核验 Mode C (0x13) / Mode D (0x14): 均要求 b6:57==0x19（严格区分 Mode E 的 0x0D）
        label("apc_fs_chk2k");
        emit16(0x2F13); // cmp r7, #0x13
        br16("beq", "apc_fs_chk19");
        emit16(0x2F14); // cmp r7, #0x14
        br16("bne", "apc_fsoff_bail");
        label("apc_fs_chk19");
        emit16(0x2819); // cmp r0, #0x19
        br16("bne", "apc_fsoff_bail");

        // 门禁通过：切回 bank 24，按标准异步序列写入本档位精确值（保留原 b6:57 不动）
        label("apc_fs_apply");
        emit16(0x4620); emit16(0x217F); emit16(0x2218); emitBL(ADDR_SENSOR_WRITE); // bank 24
        emit16(0x4620); emit16(0x2140); emit16(0x2200); emitBL(ADDR_SENSOR_WRITE); // b24:0x40 = 0x00
        emit16(0x4620); emit16(0x2141); emit16(0x463A); emitBL(ADDR_SENSOR_WRITE); // b24:0x41 = r7 (0x10/11/12/13/14)
        emit16(0x4620); emit16(0x2146); emit16(0x2200); emitBL(ADDR_SENSOR_WRITE); // b24:0x46 = 0x00
        emit16(0x4620); emit16(0x217F); emit16(0x2207); emitBL(ADDR_SENSOR_WRITE); // bank 7
        emit16(0x4620); emit16(0x2140); emit16(0x2241); emitBL(ADDR_SENSOR_WRITE); // b7:0x40 = 0x41
        emit16(0x4620); emit16(0x217F); emit16(0x2206); emitBL(ADDR_SENSOR_WRITE); // bank 6
        emit16(0x4620); emit16(0x2153); emit16(0x2201); emitBL(ADDR_SENSOR_WRITE); // b6:0x53 = 0x01
        emit16(0x4620); emit16(0x217F); emit16(0x2207); emitBL(ADDR_SENSOR_WRITE); // bank 7
        emit16(0x4620); emit16(0x2140); emit16(0x2240); emitBL(ADDR_SENSOR_WRITE); // b7:0x40 = 0x40
        label("apc_fsoff_bail");
        br16("b", "apc_b0_restore");

        label("apc_chk_16k");
        emit16(0x4620); emit16(0x2140); emit16(0x466A); emitBL(ADDR_SENSOR_READ); // read b24:0x40
        emit16(0x2800); // cmp r0, #0
        br16("bne", "apc_b0_restore");
        emit16(0x9800); // ldr r0, [sp, #0]
        emit16(0xB2C0); // uxtb r0, r0
        emit16(0x2841); // cmp r0, #0x41 (必须已处于锁相运行态)
        br16("bne", "apc_b0_restore");
        emit16(0x4620); emit16(0x2141); emit16(0x466A); emitBL(ADDR_SENSOR_READ); // read b24:0x41
        emit16(0x2800); // cmp r0, #0
        br16("bne", "apc_b0_restore");
        emit16(0x9800); // ldr r0, [sp, #0]
        emit16(0xB2C0); // uxtb r0, r0
        emit16(0x2308); // movs r3, #0x08 (oc16k)
        emit16(0x4233); // tst r3, r6
        br16("beq", "apc_restore_8k");
        emit16(0x2811); // cmp r0, #0x11 (仅在 8K 锁相下升级到 16K，绝不干扰 1K/2K/4K!)
        br16("bne", "apc_b0_restore");
        emit16(0x4620); emit16(0x2141); emit16(0x2210); emitBL(ADDR_SENSOR_WRITE); // b24:0x41 = 0x10 (16K 锁相)
        br16("b", "apc_b0_restore");
        label("apc_restore_8k");
        emit16(0x2810); // cmp r0, #0x10 (若此前处于 16K 锁相且现已清零 oc16k，则恢复为 8K 锁相 0x11!)
        br16("bne", "apc_b0_restore");
        emit16(0x4620); emit16(0x2141); emit16(0x2211); emitBL(ADDR_SENSOR_WRITE); // b24:0x41 = 0x11 (8K 锁相)

        label("apc_b0_restore");
        // 7) 恢复 bank 0
        emit16(0x4620); emit16(0x217F); emit16(0x2200); emitBL(ADDR_SENSOR_WRITE);

        label("apc_done");
        emit16(0xB001); // add sp, #4
        emit16(0xBDF0); // pop {r4, r5, r6, r7, pc}

        // ============================================================
        // 函数 4: 传感器内部 FPS 解耦分发（hook_mode_0..4，纯无参尾调用 + 硬件级防呆）
        // 规则：传感器内部 FPS 必须 >= 当前 USB 轮询率（只允许超频升档，绝不允许把 8K/4K 降频到 2K 导致乱跳！）
        // Block_A102 +0x39 ([r5, #5]): 0=自动, 1=2K(保留原 Mode 不降频), 2=4K(仅原 Mode!=8K 时升至 ModeB), 3=8K(ModeA), 4=16K(ModeA+bit3)
        // ============================================================
        for (int mi = 0; mi < 5; mi++)
        {
            label("hook_mode_" + mi);
            emit16((ushort)(0x2000 | mi)); // movs r0, #mi (原目标模式索引: 0=8K, 1=4K, 2=2K, 3=1K)
            br16("b", "dispatch_sensor_mode");
        }
        label("dispatch_sensor_mode");
        br16("ldr_r3_pool", "pool_persist_slot");
        emit16(0x781A); // ldrb r2, [r3, #0] (magic)
        emit16(0x2AA5); // cmp r2, #0xA5
        br16("bne", "dsp_go");
        emit16(0x795A); // ldrb r2, [r3, #5] (fpsOverride)
        // fpsOverride == 1 (2000 FPS): ModeD_1K uses b24:41=0x14 (1000 FPS), so upgrade r0==3 -> ModeC_2K (r0=2, 0x13); never downgrade 2K/4K/8K!
        emit16(0x2A01); // cmp r2, #1 -> 2K (ModeC = 2)
        br16("bne", "dsp_c2");
        emit16(0x2803); // cmp r0, #3 (only upgrade ModeD_1K)
        br16("bne", "dsp_go");
        emit16(0x2002); // movs r0, #2 (ModeC_2K)
        br16("b", "dsp_go");
        label("dsp_c2");
        emit16(0x2A02); // cmp r2, #2 -> 4K (ModeB = 1)
        br16("bne", "dsp_c3");
        emit16(0x2800); // cmp r0, #0 (如果当前 USB 是 8K ModeA，严禁降频到 4K FPS!)
        br16("beq", "dsp_go");
        emit16(0x2001); // movs r0, #1 (4K/2K/1K -> ModeB 4000 FPS)
        br16("b", "dsp_go");
        label("dsp_c3");
        emit16(0x2A03); // cmp r2, #3 -> 8K (ModeA = 0)
        br16("beq", "dsp_8k");
        emit16(0x2A04); // cmp r2, #4 -> 16K (ModeA = 0)
        br16("bne", "dsp_go");
        label("dsp_8k");
        emit16(0x2000); // movs r0, #0 (全轮询率均可安全超采至 8K/16K FPS)

        label("dsp_go");
        emit16(0x2800); br16("bne", "dsp_t1"); emitBW(ADDR_MODE_A_8K);
        label("dsp_t1");
        emit16(0x2801); br16("bne", "dsp_t2"); emitBW(ADDR_MODE_B_4K);
        label("dsp_t2");
        emit16(0x2802); br16("bne", "dsp_t3"); emitBW(ADDR_MODE_C_2K);
        label("dsp_t3");
        emit16(0x2803); br16("bne", "dsp_t4"); emitBW(ADDR_MODE_D_1K);
        label("dsp_t4");
        emitBW(ADDR_MODE_E_LP);

        // Literal pool (4-byte aligned)
        if ((code.Count & 3) != 0) emit16(0xBF00);
        label("pool_handle_ptr");   code.AddRange(BitConverter.GetBytes(ADDR_HANDLE_PTR));
        label("pool_persist_slot"); code.AddRange(BitConverter.GetBytes(ADDR_PERSIST_SLOT));

        // 回填所有标签
        foreach (var f in fixups)
        {
            int off = f.Item1;
            string kind = f.Item2;
            int target = labels[f.Item3];
            if (kind == "bl_local")
            {
                byte[] bl = EncodeBL(baseAddr + (uint)off, baseAddr + (uint)target);
                for (int k = 0; k < 4; k++) code[off + k] = bl[k];
                continue;
            }
            ushort hw;
            if (kind == "ldr_r3_pool" || kind == "ldr_r5_pool")
            {
                int pcAligned = (off + 4) & ~3;
                int diff = target - pcAligned;
                if (diff < 0 || (diff & 3) != 0 || diff > 1020) throw new Exception("pool out of range: " + diff);
                int rt = (kind == "ldr_r3_pool") ? 3 : 5;
                hw = (ushort)(0x4800 | (rt << 8) | (diff >> 2));
            }
            else if (kind == "b")
            {
                int diff = target - (off + 4);
                if ((diff & 1) != 0 || diff < -2048 || diff > 2046) throw new Exception("b out of range");
                hw = (ushort)(0xE000 | ((diff >> 1) & 0x7FF));
            }
            else
            {
                int diff = target - (off + 4);
                if ((diff & 1) != 0 || diff < -256 || diff > 254) throw new Exception("b.cond out of range: " + diff);
                int cond = kind == "beq" ? 0 : (kind == "bne" ? 1 : (kind == "bcs" ? 2 : (kind == "bcc" ? 3 : (kind == "bhi" ? 8 : -1))));
                if (cond < 0) throw new Exception("unknown b.cond: " + kind);
                hw = (ushort)(0xD000 | (cond << 8) | ((diff >> 1) & 0xFF));
            }
            code[off] = (byte)(hw & 0xFF);
            code[off + 1] = (byte)((hw >> 8) & 0xFF);
        }

        modeHookRtAddr = baseAddr + (uint)labels["mode_hook_and_sleep"];
        modeDispatchRts = new uint[5];
        for (int mi = 0; mi < 5; mi++) modeDispatchRts[mi] = baseAddr + (uint)labels["hook_mode_" + mi];
        return code.ToArray();
    }

    static byte[] EncodeBL(uint pc, uint target) { return EncodeBranch32(pc, target, true); }
    static byte[] EncodeBW(uint pc, uint target) { return EncodeBranch32(pc, target, false); }

    static byte[] EncodeBranch32(uint pc, uint target, bool isBl)
    {
        int offset = (int)(target - (pc + 4));
        if ((offset & 1) != 0 || offset < -16777216 || offset > 16777214)
            throw new Exception((isBl ? "BL" : "BW") + " out of range");
        int s = (offset >> 24) & 1, i1 = (offset >> 23) & 1, i2 = (offset >> 22) & 1;
        int j1 = (~(i1 ^ s)) & 1, j2 = (~(i2 ^ s)) & 1;
        ushort hw1 = (ushort)(0xF000 | (s << 10) | ((offset >> 12) & 0x3FF));
        ushort hw2 = (ushort)((isBl ? 0xD000 : 0x9000) | (j1 << 13) | (j2 << 11) | ((offset >> 1) & 0x7FF));
        return new byte[] { (byte)(hw1 & 0xFF), (byte)(hw1 >> 8), (byte)(hw2 & 0xFF), (byte)(hw2 >> 8) };
    }

    static uint DecodeBranch32(uint pc, ushort hw1, ushort hw2, out bool isBL)
    {
        isBL = (hw2 & 0x4000) != 0;
        int s = (hw1 >> 10) & 1, imm10 = hw1 & 0x3FF, j1 = (hw2 >> 13) & 1, j2 = (hw2 >> 11) & 1, imm11 = hw2 & 0x7FF;
        int i1 = (~(j1 ^ s)) & 1, i2 = (~(j2 ^ s)) & 1;
        int off = (s << 24) | (i1 << 23) | (i2 << 22) | (imm10 << 12) | (imm11 << 1);
        if (s != 0) off |= unchecked((int)0xFE000000);
        return (uint)((int)(pc + 4) + off);
    }

    static void VerifyPatchedSuit2(byte[] s2, int payloadLen, uint modeHookRt, uint[] modeDispatchRts)
    {
        Console.WriteLine("=== Static Verification of Suit2_v" + FW_VER_STR + "_persist.bin ===");
        foreach (uint callRt in MODE_SLEEP_CALLS)
        {
            int off = (int)(callRt - FLASH_BASE);
            bool isBl;
            uint tgt = DecodeBranch32(callRt, BitConverter.ToUInt16(s2, off), BitConverter.ToUInt16(s2, off + 2), out isBl);
            if (!isBl || tgt != modeHookRt) throw new Exception("Mode hook verify fail at 0x" + callRt.ToString("X8"));
        }
        Console.WriteLine("  All {0} Mode A..D exit hooks verified -> BL 0x{1:X8} (Mode E untouched)", MODE_SLEEP_CALLS.Length, modeHookRt);

        // 校验 payload 内的所有 32-bit BL/B.W 指向已知合法函数或内部标签
        int i = 0, codeEnd = payloadLen - 8;
        int extCalls = 0;
        while (i < codeEnd)
        {
            uint pc = PAYLOAD_RT_ADDR + (uint)i;
            ushort hw1 = BitConverter.ToUInt16(s2, PAYLOAD_FILE_OFF + i);
            if ((hw1 & 0xF800) == 0xF000)
            {
                ushort hw2 = BitConverter.ToUInt16(s2, PAYLOAD_FILE_OFF + i + 2);
                bool isBl;
                uint tgt = DecodeBranch32(pc, hw1, hw2, out isBl);
                bool known = tgt == ADDR_SENSOR_WAKE || tgt == ADDR_SENSOR_SLEEP ||
                             tgt == ADDR_SENSOR_WRITE || tgt == ADDR_SENSOR_READ ||
                             tgt == ADDR_FLASH_SAVE || tgt == ADDR_MODE_A_8K || tgt == ADDR_MODE_B_4K ||
                             tgt == ADDR_MODE_C_2K || tgt == ADDR_MODE_D_1K || tgt == ADDR_MODE_E_LP || tgt == 0x080555FEu ||
                             (tgt >= PAYLOAD_RT_ADDR && tgt < PAYLOAD_RT_ADDR + (uint)codeEnd);
                if (!known) throw new Exception(string.Format("Unknown branch target 0x{0:X8} at 0x{1:X8}", tgt, pc));
                extCalls++;
                i += 4;
            }
            else if (hw1 == 0xE8BD) { i += 4; } // pop.w
            else { i += 2; }
        }
        uint p1 = BitConverter.ToUInt32(s2, PAYLOAD_FILE_OFF + codeEnd);
        uint p2 = BitConverter.ToUInt32(s2, PAYLOAD_FILE_OFF + codeEnd + 4);
        if (p1 != ADDR_HANDLE_PTR || p2 != ADDR_PERSIST_SLOT) throw new Exception("Literal pool mismatch");

        uint imgSz = BitConverter.ToUInt32(s2, 12);
        int tlvOff = HDR_SIZE + (int)imgSz;
        byte[] sha256;
        using (var sha = SHA256.Create()) sha256 = sha.ComputeHash(s2, 0, tlvOff);
        for (int k = 0; k < 32; k++) if (s2[tlvOff + 8 + k] != sha256[k]) throw new Exception("TLV SHA mismatch");
        Console.WriteLine("  Payload verified: {0} bytes, {1} 32-bit branches, pool=[0x{2:X8}, 0x{3:X8}], MCUboot img_size=0x{4:X} TLV OK",
            payloadLen, extCalls, p1, p2, imgSz);
    }

    static void BuildResources(string srcResPath, string suit2Path, string dstResPath, string newVer2)
    {
        byte[] suit2 = File.ReadAllBytes(suit2Path);
        const int chunkSize = 1024;
        var entries = new List<DictionaryEntry>();
        using (var rr = new ResourceReader(srcResPath))
        {
            var en = rr.GetEnumerator();
            while (en.MoveNext()) entries.Add(new DictionaryEntry(en.Key, en.Value));
        }
        using (var rw = new ResourceWriter(dstResPath))
        {
            foreach (var e in entries)
            {
                string k = (string)e.Key;
                if (k == "DevFWVer2") rw.AddResource(k, newVer2);
                else if (k.StartsWith("Suit2FWData"))
                {
                    int idx = int.Parse(k.Substring(11));
                    byte[] c = new byte[chunkSize];
                    Array.Copy(suit2, idx * chunkSize, c, 0, chunkSize);
                    rw.AddResource(k, c);
                }
                else rw.AddResource(k, e.Value);
            }
            rw.Generate();
        }
    }

    static void RepackUpdater(string stockExePath, string newResPath, string outExePath)
    {
        byte[] stockBytes = File.ReadAllBytes(stockExePath);
        uint origZipSize = BitConverter.ToUInt32(stockBytes, SFX_ZIP_SIZE_OFF);
        byte[] newResBytes = File.ReadAllBytes(newResPath);
        byte[] newZipBytes;
        using (var origZipStream = new MemoryStream(stockBytes, SFX_ZIP_START, (int)origZipSize, false))
        using (var origZip = new ZipArchive(origZipStream, ZipArchiveMode.Read))
        using (var outZipStream = new MemoryStream())
        {
            using (var outZip = new ZipArchive(outZipStream, ZipArchiveMode.Create, true))
            {
                foreach (var entry in origZip.Entries)
                {
                    var dstEntry = outZip.CreateEntry(entry.FullName, CompressionLevel.Optimal);
                    dstEntry.LastWriteTime = entry.LastWriteTime;
                    using (var dstStream = dstEntry.Open())
                    {
                        if (entry.FullName.Equals("DeviceUpdater.resources", StringComparison.OrdinalIgnoreCase))
                            dstStream.Write(newResBytes, 0, newResBytes.Length);
                        else using (var srcStream = entry.Open()) srcStream.CopyTo(dstStream);
                    }
                }
            }
            newZipBytes = outZipStream.ToArray();
        }
        byte[] outBytes = new byte[SFX_ZIP_START + newZipBytes.Length];
        Array.Copy(stockBytes, 0, outBytes, 0, SFX_ZIP_START);
        Array.Copy(newZipBytes, 0, outBytes, SFX_ZIP_START, newZipBytes.Length);
        Array.Copy(BitConverter.GetBytes((uint)newZipBytes.Length), 0, outBytes, SFX_ZIP_SIZE_OFF, 4);
        for (int i = 0; i < 8; i++) outBytes[PE_SEC_DIR_OFF + i] = 0;
        uint newCk = CalcPeChecksum(outBytes, PE_CHECKSUM_OFF);
        Array.Copy(BitConverter.GetBytes(newCk), 0, outBytes, PE_CHECKSUM_OFF, 4);
        WriteNewFile(outExePath, outBytes);
        Console.WriteLine("Packed {0} ({1} bytes, ck=0x{2:X8}) SHA256={3}", Path.GetFileName(outExePath), outBytes.Length, newCk, Sha256Hex(outBytes));
    }

    static void VerifyUpdater(string stockExePath, string targetExePath, string expectedSuit2Path, string expectedVer2)
    {
        byte[] exeBytes = File.ReadAllBytes(targetExePath);
        byte[] expectedSuit2 = File.ReadAllBytes(expectedSuit2Path);
        if (BitConverter.ToUInt32(exeBytes, PE_CHECKSUM_OFF) != CalcPeChecksum(exeBytes, PE_CHECKSUM_OFF)) throw new Exception("PE checksum invalid");
        if (BitConverter.ToUInt64(exeBytes, PE_SEC_DIR_OFF) != 0) throw new Exception("SecDir not zeroed");
        uint zipSize = BitConverter.ToUInt32(exeBytes, SFX_ZIP_SIZE_OFF);
        if (SFX_ZIP_START + zipSize != exeBytes.Length) throw new Exception("ZIP EOF mismatch");
        byte[] embeddedRes = null;
        using (var ms = new MemoryStream(exeBytes, SFX_ZIP_START, (int)zipSize, false))
        using (var za = new ZipArchive(ms, ZipArchiveMode.Read))
        {
            if (za.Entries.Count != 17) throw new Exception("ZIP entry count != 17");
            foreach (var e in za.Entries)
                if (e.FullName.Equals("DeviceUpdater.resources", StringComparison.OrdinalIgnoreCase))
                    using (var s = e.Open()) using (var rms = new MemoryStream()) { s.CopyTo(rms); embeddedRes = rms.ToArray(); }
        }
        string tmp = Path.GetTempFileName();
        try {
            File.WriteAllBytes(tmp, embeddedRes);
            var chunks = new byte[920][]; string ver2 = null; int total = 0;
            using (var rr = new ResourceReader(tmp))
            {
                var en = rr.GetEnumerator();
                while (en.MoveNext())
                {
                    total++;
                    string k = (string)en.Key;
                    if (k == "DevFWVer2") ver2 = (string)en.Value;
                    else if (k.StartsWith("Suit2FWData")) chunks[int.Parse(k.Substring(11))] = (byte[])en.Value;
                }
            }
            if (total != 1913 || ver2 != expectedVer2) throw new Exception("Resource verify fail");
            using (var ms = new MemoryStream())
            {
                for (int i = 0; i < 920; i++) ms.Write(chunks[i], 0, chunks[i].Length);
                if (Sha256Hex(ms.ToArray()) != Sha256Hex(expectedSuit2)) throw new Exception("Embedded Suit2 mismatch");
            }
            Console.WriteLine("  VERIFIED {0} (DevFWVer2={1}, Suit2 byte-exact)", Path.GetFileName(targetExePath), ver2);
        } finally { File.Delete(tmp); }
    }

    static uint CalcPeChecksum(byte[] data, int checksumOff)
    {
        ulong sum = 0;
        for (int i = 0; i < data.Length; i += 2)
        {
            if (i == checksumOff || i == checksumOff + 2) continue;
            ushort w = (i + 1 < data.Length) ? (ushort)(data[i] | (data[i + 1] << 8)) : data[i];
            sum += w;
            sum = (sum & 0xFFFF) + (sum >> 16);
        }
        sum = (sum & 0xFFFF) + (sum >> 16);
        return (uint)((sum + (ulong)data.Length) & 0xFFFFFFFF);
    }

    static string Sha256Hex(byte[] data)
    {
        using (var sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(data)).Replace("-", "");
    }
}
