using System;
using System.IO;
using System.Runtime.InteropServices;

internal static class PatchBuilderV7TransactionTests
{
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    static extern bool CreateHardLink(string fileName, string existingFileName, IntPtr securityAttributes);
    static void Require(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }

    static int Main()
    {
        string root = Path.Combine(Path.GetTempPath(), "v4pro-output-transaction-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            string stageA = Path.Combine(root, "stage-a.bin");
            string stageB = Path.Combine(root, "stage-b.bin");
            string finalA = Path.Combine(root, "final-a.bin");
            string finalB = Path.Combine(root, "final-b.bin");
            File.WriteAllText(stageA, "alpha");
            File.WriteAllText(stageB, "beta");
            PatchBuilderV7.PublishOutputSetForTest(new[] { stageA, stageB }, new[] { finalA, finalB }, null);
            Require(File.ReadAllText(finalA) == "alpha" && File.ReadAllText(finalB) == "beta",
                "successful output set did not publish both files");

            stageA = Path.Combine(root, "stage-fail-a.bin");
            stageB = Path.Combine(root, "stage-fail-b.bin");
            finalA = Path.Combine(root, "final-fail-a.bin");
            finalB = Path.Combine(root, "final-fail-b.bin");
            File.WriteAllText(stageA, "first");
            File.WriteAllText(stageB, "second");
            bool failed = false;
            try
            {
                PatchBuilderV7.PublishOutputSetForTest(new[] { stageA, stageB }, new[] { finalA, finalB },
                    (index, path) => { if (index == 0) throw new IOException("injected post-move failure"); });
            }
            catch (IOException) { failed = true; }
            Require(failed, "post-move failure was not propagated");
            Require(!File.Exists(finalA) && !File.Exists(finalB),
                "owned output remained after post-move failure");

            stageA = Path.Combine(root, "stage-race-a.bin");
            stageB = Path.Combine(root, "stage-race-b.bin");
            finalA = Path.Combine(root, "final-race-a.bin");
            finalB = Path.Combine(root, "final-race-b.bin");
            File.WriteAllText(stageA, "owned");
            File.WriteAllText(stageB, "later");
            failed = false;
            try
            {
                PatchBuilderV7.PublishOutputSetForTest(new[] { stageA, stageB }, new[] { finalA, finalB },
                    (index, path) =>
                    {
                        if (index == 0)
                        {
                            File.Delete(path);
                            File.WriteAllText(path, "external-sentinel");
                            throw new IOException("injected path replacement");
                        }
                    });
            }
            catch (AggregateException) { failed = true; }
            Require(failed, "ownership replacement must be reported as incomplete rollback");
            Require(File.ReadAllText(finalA) == "external-sentinel",
                "external replacement was deleted during rollback");
            // R4 P0-02: a racing destination can be a hard link to the staged inode.
            // The no-overwrite preflight must reject it, and rollback must not delete a path this transaction never created.
            stageA = Path.Combine(root, "stage-same-inode.bin");
            finalA = Path.Combine(root, "final-same-inode.bin");
            File.WriteAllText(stageA, "shared-inode");
            failed = false;
            try
            {
                PatchBuilderV7.PublishOutputSetForTest(new[] { stageA }, new[] { finalA },
                    (index, path) =>
                    {
                        if (index == 0 && !CreateHardLink(path, stageA, IntPtr.Zero))
                            throw new IOException("CreateHardLink failed: " + Marshal.GetLastWin32Error());
                    }, null);
            }
            catch (IOException) { failed = true; }
            Require(failed, "publication preflight must reject a destination created by a competing hard-link operation");
            Require(File.Exists(stageA) && File.Exists(finalA) &&
                File.ReadAllText(stageA) == "shared-inode" && File.ReadAllText(finalA) == "shared-inode",
                "rollback deleted a same-inode destination that this transaction did not create");

            Console.WriteLine("PASS C# output transaction: success, post-move rollback, and external replacement preservation");
            return 0;
        }
        finally
        {
            try { Directory.Delete(root, true); } catch { }
        }
    }
}
