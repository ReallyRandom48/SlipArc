using System;
using System.IO;
using System.Collections.Generic;
using Slip;
public static partial class Checks
{
    static void WeaponAudio()
    {
        string dir = Path.Combine(Player.folder, "Weapons");
        var sounds = new Synth { master = 1, sfx = 1 };
        sounds.bank.Load(dir);
        var signatures = new HashSet<string>();
        for (int i = 1; i <= 10; i++)
        {
            Item item = (Item)i;
            var r = new RaceManager(new TrackSpline(), 2) { time = 0 };
            r.pilot.Reset(r.road, 0);
            r.field[1].Reset(r.road, 25);
            r.pilot.item = item;
            if (item == Item.Missile)
                r.Acquire(r.pilot, .4f);
            int id = -1;
            r.sound = n => { id = n; sounds.Cue(n); };
            r.Fire(r.pilot);
            if (id != ItemNames.Cue(item))
                throw new Exception("Wrong sound " + item);
            var block = new float[48000 * 2];
            sounds.Mix(block, 2, 48000);
            float peak = 0;
            foreach (float v in block)
                peak = Math.Max(peak, Math.Abs(v));
            if (!(peak > .12f && peak < 1))
                throw new Exception("Level failed " + item);
            byte[] raw = new byte[block.Length * 4];
            Buffer.BlockCopy(block, 0, raw, 0, raw.Length);
            using (var hash = System.Security.Cryptography.SHA256.Create())
                signatures.Add(Convert.ToBase64String(hash.ComputeHash(raw)));
        }
        Assert(signatures.Count == 10, "ten distinct activation sounds at 48 kHz");
        var rivals = new RaceManager(new TrackSpline(), 2);
        float gain = 0;
        rivals.rivalSound = (kind, level) => { if (kind == Item.Rush) gain = level; };
        rivals.field[1].item = Item.Rush;
        rivals.Fire(rivals.field[1]);
        Assert(gain > 0 && gain < .35f, "nearby opponents use quieter activation sounds");
        var g = new Game { bank = sounds.bank };
        g.Go(Page.Options);
        g.cursor = 10;
        bool[] k = new bool[512], press = new bool[512];
        void Hit(int n)
        {
            press[n] = true;
            g.Input(k, press);
            press[n] = false;
        }
        Hit(13);
        Hit(39);
        Hit(40);
        Hit(13);
        Assert(g.page == Page.Sounds && g.selectedSound == Item.Missile && g.status.StartsWith("Playing"), "weapon preview menu");
        var info = sounds.bank.Editor(Item.Missile);
        if (info != null)
            Assert(File.Exists(info.FileName) && info.Arguments.Contains("Homing-Missile.wav"), "Audacity executable and WAV argument");
        string tmp = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(tmp);
        string path = Path.Combine(tmp, "Cannon.wav");
        try
        {
            var test = new WeaponSounds { directory = tmp };
            File.Copy(sounds.bank.PathFor(Item.Cannon), path);
            Assert(test.Reload(Item.Cannon), "read exported PCM");
            File.WriteAllText(path, "bad file");
            Assert(!test.Reload(Item.Cannon), "invalid reload rejected");
            test.Play(Item.Cannon);
            test.BeginBlock();
            float peak = 0;
            for (int n = 0; n < 4000; n++)
                peak = Math.Max(peak, Math.Abs(test.Mix(44100)));
            Assert(peak > .3f, "last working clip retained");
            File.Copy(sounds.bank.PathFor(Item.Aegis), path, true);
            Assert(test.Reload(Item.Cannon), "edited WAV reloaded");
            test.Play(Item.Cannon);
            test.BeginBlock();
            for (int n = 0; n < 14000; n++)
                test.Mix(44100);
            peak = 0;
            for (int n = 0; n < 3800; n++)
                peak = Math.Max(peak, Math.Abs(test.Mix(44100)));
            Assert(peak > .01f, "replacement clip plays past previous clip duration");
        }
        finally { File.Delete(path); Directory.Delete(tmp); }
    }
}

