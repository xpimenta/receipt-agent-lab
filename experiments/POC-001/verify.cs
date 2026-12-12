#:property PublishAot=false
using System.Text.Json;
using System.Xml.Linq;
using System.Runtime.InteropServices;
static JsonElement Read(string name) => JsonDocument.Parse(File.ReadAllText(name)).RootElement.Clone();
static void Check(bool value, string message) { if (!value) throw new Exception(message); }
var expected = Read("fixtures/expected.json");
Check(expected.GetProperty("items").EnumerateArray().Sum(x => x.GetProperty("quantity").GetInt32() * x.GetProperty("unitPrice").GetDecimal()) == expected.GetProperty("total").GetDecimal(), "Expected totals mismatch");
var text = Read("evidence/text.json").GetProperty("result").GetProperty("text").GetString()!;
foreach (var line in File.ReadAllLines("fixtures/receipt.txt")) Check(text.Contains(line), "Missing PDF line: " + line);
Check(Read("evidence/scan.json").GetProperty("result").GetProperty("text").GetString() == "", "Scan has a text layer");
foreach (var name in new[] {"render-text", "render-scan"}) Check(Read($"evidence/{name}.json").GetProperty("result").GetProperty("width").GetInt32() > 0, "Empty render");
foreach (var file in Directory.GetFiles("evidence", "*.json")) Read(file);
var graph = Read("probe.lock.json").GetProperty("dependencies");
var rows = new List<string> { "# Resolved package license metadata", "", "Generated from installed NuGet nuspec metadata; not a redistribution audit.", "", "| Package | Version | License metadata |", "| --- | --- | --- |" };
foreach (var framework in graph.EnumerateObject()) foreach (var package in framework.Value.EnumerateObject())
{
    var version = package.Value.GetProperty("resolved").GetString()!;
    var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".nuget/packages", package.Name.ToLowerInvariant(), version.ToLowerInvariant());
    var xml = XDocument.Load(Directory.GetFiles(path, "*.nuspec").Single());
    var license = xml.Descendants().FirstOrDefault(x => x.Name.LocalName == "license")?.Value ?? "UNSPECIFIED";
    rows.Add($"| {package.Name} | {version} | {license} |");
}
File.WriteAllLines("evidence/licenses.md", rows);
Console.WriteLine($"PASS: expected arithmetic, all PDF lines, image-only scan, render dimensions and JSON outputs. OS={RuntimeInformation.OSDescription}; architecture={RuntimeInformation.ProcessArchitecture}");
