#:property NuGetLockFilePath=probe.lock.json
#:property PublishAot=false
#:property RestorePackagesWithLockFile=true
#:package PdfPig@0.1.16
#:package PDFtoImage@6.0.0
#:package SkiaSharp@4.159.0
#:package SkiaSharp.NativeAssets.macOS@4.159.0
#:package TesseractOCR@5.5.8
#:package Microsoft.Data.Sqlite@11.0.1
using System.Diagnostics;
using System.Text.Json;
using SkiaSharp;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Writer;
using UglyToad.PdfPig.Content;
using Microsoft.Data.Sqlite;

try
{
    using var input = JsonDocument.Parse(Console.In.ReadToEnd());
    var operation = input.RootElement.GetProperty("operation").GetString();
    Directory.CreateDirectory("output");
    var watch = Stopwatch.StartNew();
    object result = operation switch
    {
        "generate" => Generate(),
        "pdf" => ReadPdf(input.RootElement.GetProperty("path").GetString()!),
        "render" => Render(input.RootElement.GetProperty("path").GetString()!),
        "sqlite" => Sqlite(),
        "ocr" => Ocr(input.RootElement.GetProperty("path").GetString()!),
        _ => throw new ArgumentException("Unknown operation")
    };
    Console.WriteLine(JsonSerializer.Serialize(new { status = "PASS", operation, elapsedMs = watch.Elapsed.TotalMilliseconds, result }));
    return 0;
}
catch (JsonException) { Console.WriteLine("{\"status\":\"FAIL\",\"error\":\"Invalid JSON\"}"); return 2; }
catch (Exception ex) { Console.WriteLine(JsonSerializer.Serialize(new { status = "FAIL", error = ex.GetType().Name, detail = ex.ToString() })); return 3; }

static object Generate()
{
    string[] lines = ["SYNTHETIC MARKET", "2026-12-12 EUR", "MILK 2 x 1.50 = 3.00", "BREAD 1 x 2.00 = 2.00", "TOTAL 5.00"];
    File.WriteAllText("fixtures/receipt.txt", string.Join('\n', lines) + "\n");
    File.WriteAllText("fixtures/expected.json", JsonSerializer.Serialize(new { synthetic = true, merchant = lines[0], date = "2026-12-12", currency = "EUR", items = new[] { new { description = "MILK", quantity = 2, unitPrice = 1.50m, lineTotal = 3.00m }, new { description = "BREAD", quantity = 1, unitPrice = 2.00m, lineTotal = 2.00m } }, total = 5.00m }, new JsonSerializerOptions { WriteIndented = true }));
    using var bitmap = new SKBitmap(1000, 650);
    using var canvas = new SKCanvas(bitmap);
    canvas.Clear(SKColors.White);
    using var font = new SKFont(SKTypeface.FromFamilyName("Courier"), 36);
    using var paint = new SKPaint { Color = SKColors.Black, IsAntialias = true };
    for (var i = 0; i < lines.Length; i++) canvas.DrawText(lines[i], 50, 90 + i * 95, font, paint);
    using var image = SKImage.FromBitmap(bitmap);
    using var png = image.Encode(SKEncodedImageFormat.Png, 100);
    File.WriteAllBytes("fixtures/receipt.png", png.ToArray());
    var builder = new PdfDocumentBuilder();
    var page = builder.AddPage(1000, 650);
    var pdfFont = builder.AddStandard14Font(UglyToad.PdfPig.Fonts.Standard14Fonts.Standard14Font.Helvetica);
    for (var i = 0; i < lines.Length; i++) page.AddText(lines[i], 36, new UglyToad.PdfPig.Core.PdfPoint(50, 560 - i * 95), pdfFont);
    File.WriteAllBytes("fixtures/text.pdf", builder.Build());
    using var stream = File.Create("fixtures/scanned.pdf");
    using var document = SKDocument.CreatePdf(stream);
    using (var pdfCanvas = document.BeginPage(1000, 650)) pdfCanvas.DrawBitmap(bitmap, 0, 0);
    document.EndPage(); document.Close();
    return new { width = bitmap.Width, height = bitmap.Height, lines };
}
static object ReadPdf(string path)
{
    using var document = PdfDocument.Open(path);
    return new { pages = document.NumberOfPages, text = string.Join("\n", document.GetPages().Select(p => p.Text)) };
}
static object Render(string path)
{
    using var stream = File.OpenRead(path);
    using var bitmap = PDFtoImage.Conversion.ToImage(stream);
    using var image = SKImage.FromBitmap(bitmap);
    using var png = image.Encode(SKEncodedImageFormat.Png, 100);
    File.WriteAllBytes("output/render.png", png.ToArray());
    return new { width = bitmap.Width, height = bitmap.Height };
}
static object Sqlite()
{
    using var connection = new SqliteConnection("Data Source=:memory:"); connection.Open();
    using var command = connection.CreateCommand();
    command.CommandText = "CREATE TABLE probe(value TEXT NOT NULL);"; command.ExecuteNonQuery();
    using (var transaction = connection.BeginTransaction())
    { command.Transaction = transaction; command.CommandText = "INSERT INTO probe VALUES ($value)"; command.Parameters.AddWithValue("$value", "synthetic"); command.ExecuteNonQuery(); transaction.Commit(); }
    command.Transaction = null; command.CommandText = "SELECT value FROM probe";
    var value = (string)command.ExecuteScalar()!;
    if (value != "synthetic") throw new Exception("SQLite read-back mismatch");
    return new { value, version = connection.ServerVersion };
}
static object Ocr(string path)
{
    using var engine = new TesseractOCR.Engine("output/tessdata", TesseractOCR.Enums.Language.English, TesseractOCR.Enums.EngineMode.Default);
    using var image = TesseractOCR.Pix.Image.LoadFromFile(path);
    using var page = engine.Process(image);
    return new { text = page.Text, confidence = page.MeanConfidence };
}
