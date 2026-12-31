using System;
using System.IO;

internal static class PatchBuilderV7TransactionTests
{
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
            Console.WriteLine("PASS C# output transaction: success, post-move rollback, and external replacement preservation");
            return 0;
        }
        finally
        {
            try { Directory.Delete(root, true); } catch { }
        }
    }
}
