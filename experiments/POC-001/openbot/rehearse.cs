#:property PublishAot=false
using System.Diagnostics;
using System.IO.Compression;
using System.Text.Json;

// A local package rehearsal, never an OpenBot/provider compatibility test.
var root = Directory.GetCurrentDirectory();
const string experiment = "experiments/POC-001/";
var zip = Path.Combine(root, experiment, "output/openbot/receipt-poc001-openbot-0.86.0.zip");
var target = Path.Combine(root, experiment, "output/local-rehearsal");
Directory.CreateDirectory(target);
ZipFile.ExtractToDirectory(zip, target, overwriteFiles: true);
var workspace = Path.Combine(target, "agents/receipt-poc001/files/poc001");
var sdk = await Run("dotnet", "--version");
Check(sdk.Code == 0 && sdk.Out.Trim() == "11.0.101", "Unexpected SDK");
var build = await Run("dotnet", "build", "probe.cs", "-p:RestoreLockedMode=true");
Check(build.Code == 0, "Locked build failed: " + build.Err + build.Out);
var results = new List<object>();
foreach (var (name, expected) in new[] { ("text", 0), ("scan", 0), ("sqlite", 0), ("invalid-json", 2), ("missing", 3), ("text-repeat", 0) })
{
    var result = await Run("bash", "run-case.sh", name);
    Check(result.Code == expected, $"{name}: expected exit {expected}, got {result.Code}");
    var folder = Path.Combine(workspace, "output/integration");
    Check(int.Parse(File.ReadAllText(Path.Combine(folder, name + ".exit"))) == result.Code, "Lost exit status");
    using var json = JsonDocument.Parse(result.Out);
    Check(json.RootElement.GetProperty("status").GetString() == (expected == 0 ? "PASS" : "FAIL"), "Unexpected status");
    if (name is "text" or "text-repeat")
    {
        var fields = json.RootElement.GetProperty("result");
        Check(fields.GetProperty("pages").GetInt32() == 1, "Wrong page count");
        var text = fields.GetProperty("text").GetString()!;
        Check(text.Contains("SYNTHETIC MARKET") && text.Contains("TOTAL 5.00"), "Missing receipt text");
    }
    if (name == "scan") Check(json.RootElement.GetProperty("result").GetProperty("text").GetString() == "", "Unexpected scan text layer");
    if (name == "sqlite") Check(json.RootElement.GetProperty("result").GetProperty("value").GetString() == "synthetic", "SQLite mismatch");
    if (name == "invalid-json") Check(json.RootElement.GetProperty("error").GetString() == "Invalid JSON", "Wrong error");
    if (name == "missing") Check(json.RootElement.GetProperty("detail").GetString()!.Contains("No file exists"), "Wrong missing-input error");
    results.Add(new { name, actualExit = result.Code, expectedExit = expected, localResult = "PASS", processMs = result.Ms });
}
var report = new { scope = "local shell only", sdk = sdk.Out.Trim(), buildExit = build.Code, buildMs = build.Ms, cases = results, nativeOpenBotImport = "NOT TESTED", providerInvocation = "NOT TESTED", multimodalExtraction = "NOT TESTED" };
File.WriteAllText(Path.Combine(root, experiment, "output/openbot/local-rehearsal.json"), JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine("PASS: locked build, six real invocations, JSON fields and preserved exits checked locally. OpenBot NOT TESTED.");

static void Check(bool success, string message) { if (!success) throw new Exception(message); }
async Task<(int Code, string Out, string Err, double Ms)> Run(string program, params string[] arguments)
{
    var start = new ProcessStartInfo(program) { WorkingDirectory = workspace, RedirectStandardOutput = true, RedirectStandardError = true };
    foreach (var argument in arguments) start.ArgumentList.Add(argument);
    var timer = Stopwatch.StartNew(); using var process = Process.Start(start)!;
    var stdout = process.StandardOutput.ReadToEndAsync(); var stderr = process.StandardError.ReadToEndAsync();
    await process.WaitForExitAsync();
    return (process.ExitCode, await stdout, await stderr, timer.Elapsed.TotalMilliseconds);
}
