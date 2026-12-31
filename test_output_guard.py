"""Static regression for Viper V4 Pro PatchBuilder output preservation."""
from pathlib import Path


def main() -> None:
    source = Path(__file__).with_name("PatchBuilderV7.cs").read_text(encoding="utf-8")
    assert "FileMode.CreateNew" in source
    assert "PublishOutputSet(" in source
    assert "new string[] { livehookExe, rollbackExe, stagedManifestPath }" in source
    assert "new string[] { finalLivehookExe, finalRollbackExe, finalManifestPath }" in source
    assert "File.Move(stagedPaths[i], finalPaths[i])" in source
    assert "WriteManifest(tmpDir, livehookExe, rollbackExe)" in source
    assert "WriteManifest(outDir, livehookExe, rollbackExe)" not in source
    assert "无损回滚至原厂固件" not in source
    assert "本候选不提供已验证的刷写步骤" in source
    assert "EnsureNewOutput(livehookExe);" in source
    assert "EnsureNewOutput(rollbackExe);" in source
    assert "EnsureNewOutput(manifestPath);" in source
    assert "WriteNewFile(outExePath, outBytes);" in source
    assert 'WriteNewFile(Path.Combine(outDir, "firmware_manifest.json")' in source
    assert "File.WriteAllBytes(outExePath, outBytes)" not in source
    assert 'File.WriteAllText(Path.Combine(outDir, "firmware_manifest.json")' not in source
    print("PASS Viper V4 Pro output preflight and FileMode.CreateNew regression")


if __name__ == "__main__":
    main()
