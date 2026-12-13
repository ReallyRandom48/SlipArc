using Slip;
using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
public static class ExportSounds
{
    internal static void Wave(string path, float[] data)
    {
        using (var w = new BinaryWriter(File.Create(path)))
        {
            w.Write(Encoding.ASCII.GetBytes("RIFF"));
            w.Write(36 + data.Length * 2);
            w.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
            w.Write(16);
            w.Write((short)1);
            w.Write((short)1);
            w.Write(WeaponSounds.Rate);
            w.Write(WeaponSounds.Rate * 2);
            w.Write((short)2);
            w.Write((short)16);
            w.Write(Encoding.ASCII.GetBytes("data"));
            w.Write(data.Length * 2);
            foreach (float sample in data)
                w.Write((short)(sample * 32767));
        }
    }
    public static void Generate(string dir)
    {
        Directory.CreateDirectory(dir);
        var demo = new List<float>();
        for (int i = 1; i <= 10; i++)
        {
            var item = (Item)i;
            string file = Path.Combine(dir, ItemNames.FileName(item));
            if (!File.Exists(file))
                Wave(file, SoundDesign.Render(item));
            var data = WeaponSounds.ReadPcm(file);
            for (int j = 0; j < (item == Item.Cannon ? 4 : 1); j++)
                demo.AddRange(data);
            demo.AddRange(new float[WeaponSounds.Rate / 3]);
        }
        Wave(Path.Combine(Player.folder, "Weapon-Preview.wav"), demo.ToArray());
    }
}
