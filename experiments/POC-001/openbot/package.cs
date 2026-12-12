#:property PublishAot=false
using System.Diagnostics;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

// Read a committed allowlist only: never recurse through the operator's workspace.
var root = Encoding.UTF8.GetString(Git("rev-parse", "--show-toplevel")).Trim();
Directory.SetCurrentDirectory(root);
var revision = Encoding.UTF8.GetString(Git("rev-parse", "--verify", (args.FirstOrDefault() ?? "HEAD") + "^{commit}")).Trim();
const string prefix = "experiments/POC-001/";
byte[] Read(string path) => Git("show", $"{revision}:{path}");
var agent = JsonNode.Parse(Read(prefix + "openbot/agent.json"))!.AsObject();
if (agent["key"]!.GetValue<string>() != "receipt-poc001" || agent["description"]!.GetValue<string>().Length > 2000)
    throw new Exception("Unexpected agent definition");
var manifest = new JsonObject { ["format"] = "openbot-agent-import", ["version"] = 1,
    ["source"] = new JsonObject { ["app"] = "receipt-agent-lab", ["exportedAt"] = "2026-12-12T00:00:00Z" },
    ["agents"] = new JsonArray(agent) };
var entries = new SortedDictionary<string, byte[]>(StringComparer.Ordinal)
{
    ["openbot-import.json"] = Encoding.UTF8.GetBytes(manifest.ToJsonString(new JsonSerializerOptions { WriteIndented = true })),
    ["agents/receipt-poc001/skills/receipt-poc001/SKILL.md"] = Read(prefix + "openbot/receipt-poc001/SKILL.md")
};
const string files = "agents/receipt-poc001/files/poc001/";
foreach (var name in new[] { "probe.cs", "probe.lock.json", "fixtures/receipt.png", "fixtures/text.pdf", "fixtures/scanned.pdf" })
    entries[files + name] = Read(prefix + name);
entries[files + "global.json"] = Read("global.json");
entries[files + "LICENSE"] = Read("LICENSE");
entries[files + "run-case.sh"] = Read(prefix + "openbot/run-case.sh");
var output = Path.Combine(root, prefix, "output/openbot"); Directory.CreateDirectory(output);
var destination = Path.Combine(output, "receipt-poc001-openbot-0.86.0.zip");
File.Delete(destination + ".part");
using (var zip = ZipFile.Open(destination + ".part", ZipArchiveMode.Create))
foreach (var (path, data) in entries)
{
    var entry = zip.CreateEntry(path, CompressionLevel.Optimal);
    entry.LastWriteTime = new DateTimeOffset(2026, 12, 12, 0, 0, 0, TimeSpan.Zero);
    using var stream = entry.Open(); stream.Write(data);
}
File.Move(destination + ".part", destination, true);
using (var archive = ZipFile.OpenRead(destination))
{
    if (archive.Entries.Count != entries.Count) throw new Exception("ZIP inventory mismatch");
    foreach (var entry in archive.Entries)
    {
        using var buffer = new MemoryStream(); using var input = entry.Open(); input.CopyTo(buffer);
        if (!buffer.ToArray().SequenceEqual(entries[entry.FullName])) throw new Exception("ZIP read-back mismatch");
    }
}
File.WriteAllText(Path.Combine(output, "package-evidence.json"), JsonSerializer.Serialize(new {
    sourceCommit = revision, baselineCommit = "5cc681a", targetOpenBot = "0.86.0", nativeImport = "NOT TESTED",
    archiveSha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(destination))).ToLowerInvariant(),
    entries = entries.Select(x => new { path = x.Key, bytes = x.Value.Length,
        sha256 = Convert.ToHexString(SHA256.HashData(x.Value)).ToLowerInvariant() })
}, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"PASS: {entries.Count} allowlisted Git-backed entries; ZIP read-back verified. Native import NOT TESTED.");
Console.WriteLine(Path.GetRelativePath(root, destination));

static byte[] Git(params string[] arguments)
{
    var start = new ProcessStartInfo("git") { RedirectStandardOutput = true, RedirectStandardError = true };
    foreach (var argument in arguments) start.ArgumentList.Add(argument);
    using var process = Process.Start(start)!;
    var error = process.StandardError.ReadToEndAsync();
    using var output = new MemoryStream(); process.StandardOutput.BaseStream.CopyTo(output); process.WaitForExit();
    if (process.ExitCode != 0) throw new Exception(error.GetAwaiter().GetResult());
    return output.ToArray();
}
