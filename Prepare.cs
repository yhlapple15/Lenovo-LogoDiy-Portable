using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Security.Cryptography;

class Prepare {
    const string Url = "https://ldc-fast.lenovo.com.cn/tools_upgrade/3rd/20250626/20250626_160693_yoga_20241018.zip";
    const string Digest = "BACEFC07E903A5797455C0E9E5D20DD273C9C102C132A7C0FD02222C82596291";
    static int Main(string[] args) {
        try {
            byte[] data;
            if (args.Length == 1) data = File.ReadAllBytes(args[0]);
            else {
                Console.WriteLine("Downloading Lenovo plugin 5.1.90.10181 ...");
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                using (var client = new WebClient()) data = client.DownloadData(Url);
            }
            using (var sha = SHA256.Create())
                if (BitConverter.ToString(sha.ComputeHash(data)).Replace("-", "") != Digest)
                    throw new InvalidDataException("Archive SHA-256 mismatch. Stop and check the source.");
            string[] files = { "AICommon.dll", "AIToolAPI.dll", "LogEncryption.dll",
                               "Newtonsoft.Json.dll", "plugins/LogoDiy.dll", "Images/pc.png" };
            if (Directory.Exists("Portable")) throw new IOException("Use a fresh folder or run Portable\\OpenLogo.exe.");
            string stage = "build-" + Guid.NewGuid().ToString("N");
            Directory.CreateDirectory(Path.Combine(stage,"Images"));
            using (var zip = new ZipArchive(new MemoryStream(data), ZipArchiveMode.Read)) {
                foreach (var name in files) {
                    var entry = zip.GetEntry("Modules/Setings/yoga/" + name);
                    if (entry == null) throw new InvalidDataException("Missing " + name);
                    string dest = name.StartsWith("plugins/") ? Path.GetFileName(name) : name;
                    using (var src = entry.Open())
                    using (var dst = File.Open(Path.Combine(stage,dest), FileMode.CreateNew))
                        src.CopyTo(dst);
                }
            }
            File.Copy("LauncherBuild.exe", Path.Combine(stage,"OpenLogo.exe"));
            Directory.Move(stage, "Portable");
            Console.WriteLine("Ready. Open Portable\\OpenLogo.exe manually.");
            return 0;
        } catch (Exception ex) { Console.Error.WriteLine(ex.Message); return 1; }
    }
}
