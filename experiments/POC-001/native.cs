using System.Runtime.InteropServices;
var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".nuget/packages/tesseractocr/5.5.8/runtimes/osx-arm64/native/libleptonica.6.dylib");
try { NativeLibrary.Free(NativeLibrary.Load(path)); Console.WriteLine("PASS: native load"); }
catch (Exception ex) { Console.WriteLine(ex.Message.Trim().Replace(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "~")); }
