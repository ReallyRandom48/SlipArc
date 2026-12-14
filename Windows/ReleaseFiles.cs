#if SHIPPING
using System.IO;
using System.Reflection;
using Slip;

[assembly: AssemblyTitle("Slip Arc")]
[assembly: AssemblyProduct("Slip Arc")]
[assembly: AssemblyDescription("Single-player anti-gravity racing")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]
[assembly: AssemblyInformationalVersion("1.0.0-rc.1")]

internal static class ReleaseFiles
{
    // Keep player edits outside the installation, including after an update.
    public static void Install(string root)
    {
        var music = Path.Combine(root, "StreamingAssets", "Music");
        Directory.CreateDirectory(Path.Combine(music, "Custom"));
        Directory.CreateDirectory(Path.Combine(music, "Original"));
        Directory.CreateDirectory(Path.Combine(root, "Weapons"));
        Seed(music, "soundtrack.json");
        for (int i = 1; i <= 10; i++)
            Seed(Path.Combine(root, "Weapons"), ItemNames.FileName((Item)i));
    }

    static void Seed(string directory, string name)
    {
        string path = Path.Combine(directory, name);
        if (File.Exists(path)) return;
        using (var source = typeof(ReleaseFiles).Assembly.GetManifestResourceStream(name))
        {
            if (source == null) throw new InvalidDataException("Missing game resource " + name);
            string temp = Path.Combine(directory, Path.GetRandomFileName());
            try
            {
                using (var output = new FileStream(temp, FileMode.CreateNew, FileAccess.Write))
                    source.CopyTo(output);
                File.Move(temp, path);
            }
            catch (IOException) when (File.Exists(path)) { }
            finally { if (File.Exists(temp)) File.Delete(temp); }
        }
    }
}
#endif
