using System;
using System.Threading;
using static Slip.M;
namespace Slip
{
    // Sample-rate independent sequencer. One writer on the game thread and one mixer.
    public sealed class Synth
    {
        static readonly float[] notes = { 55, 55, 82.407f, 55, 65.406f, 55, 98, 82.407f, 49, 49, 73.416f, 49, 65.406f, 73.416f, 82.407f, 98 };
        static readonly float[] tones = { 700, 380, 920, 152, 110, 58, 1020, 590, 1180, 1450 };
        double beat, rotor, bass, lead;
        float filtered, age = 10;
        uint random = 4107;
        int pending = -1, eventId;
        public volatile float intensity, whistle;
        public volatile float speed, gas, brake, impact, wind, push, opponent, pan;
        public volatile float master, music, sfx, voice, ambient;
        public MusicManager musicPlayer;
        public readonly WeaponSounds bank = new WeaponSounds();
        public void Cue(int i)
        {
            if (i >= ItemNames.FirstCue && i < ItemNames.FirstCue + 10)
                bank.Play((Item)(i - ItemNames.FirstCue + 1));
            else if (i >= 0 && i < tones.Length)
                Interlocked.Exchange(ref pending, i);
        }
        public void Sync(Game g)
        {
            var s = g.ship;
            bool play = g.page == Page.Race;
            speed = play ? s.speed * .01f : 0;
            gas = play ? s.throttle : 0;
            brake = play ? Math.Max(g.drive.left, g.drive.right) : 0;
            push = play && s.boost > 0 ? 1 : 0;
            impact = play ? s.shock : 0;
            wind = play ? .6f : .15f;
            float proximity = 0, side = 0;
            if (play)
                foreach (var b in g.race.field)
                {
                    if (b == s || b.outOfRace)
                        continue;
                    var d = b.pose.p - s.pose.p;
                    float n = 1 / (1 + d.LengthSquared() * .018f);
                    if (n > proximity)
                    {
                        proximity = n;
                        side = Clamp(System.Numerics.Vector3.Dot(d, s.pose.r) * .18f);
                    }
                }
            intensity = g.survival && play ? Clamp(g.zone * .03f, 0, .65f) : 0;
            whistle = 0;
            if (play)
                foreach (var b in g.race.pool)
                    if (b.live)
                    {
                        var d = b.pose.p - s.pose.p;
                        float n = 1 / (1 + d.LengthSquared() * .03f);
                        if (n > whistle)
                        {
                            whistle = n;
                            if (n > proximity)
                                side = Clamp(System.Numerics.Vector3.Dot(d, s.pose.r) * .18f);
                        }
                    }
            opponent = proximity;
            pan = side;
            master = g.volume[0];
            music = g.volume[1];
            sfx = g.volume[2];
            voice = g.volume[3];
            ambient = g.volume[4];
        }
        public void Mix(float[] data, int channels, int rate)
        {
            bank.BeginBlock();
            int next = Interlocked.Exchange(ref pending, -1);
            if (next >= 0)
            {
                age = 0;
                eventId = next;
            }
            float dt = 1f / rate;
            for (int i = 0; i < data.Length; i += channels)
            {
                random = unchecked(1664525u * random + 1013904223u);
                float noise = ((random >> 16) / 32768f - 1);
                filtered += .08f * (noise - filtered);
                beat += dt * (4.22 + intensity);
                int step = (int)beat;
                float t = (float)(beat - step);
                float hz = notes[step & 15];
                bass += dt * hz;
                lead += dt * notes[(step + 3) & 15] * 6;
                bass -= Math.Floor(bass);
                lead -= Math.Floor(lead);
                float groove = (float)(bass - .5) * .21f + .054f * Sin((float)lead * 6.283f) * (1 - t);
                if ((step & 1) == 0)
                    groove += Sin(64 * t + 8 * Sin(2 * t)) * .24f * (1 - t) * (1 - t);
                else
                    groove += noise * .08f * Math.Max(0, 1 - 9 * t);
                if ((step & 3) == 2)
                    groove += noise * .09f * (1 - t) * (1 - t);
                rotor += dt * (48 + speed * 96 + gas * 20 + push * 30);
                rotor -= Math.Floor(rotor);
                float a = (float)rotor * 6.283f;
                float engine = (Sin(a) + .31f * Sin(3 * a)) * (.018f + .05f * gas + .048f * speed) + filtered * (.14f * brake + impact * .55f + .07f * push);
                float fx = 0;
                age += dt;
                if (age < .45f)
                {
                    float env = Math.Max(0, 1 - age * (eventId == 0 ? 10 : 2.6f));
                    float wave = Sin(6.283f * tones[eventId] * age * (1 + age * (eventId == 1 ? 2 : -.47f)));
                    fx = .15f * env * ((eventId == 4 || eventId == 5) ? noise + wave : wave);
                }
                float v = master * ((musicPlayer == null ? groove * music : 0) + (engine + bank.Mix(rate)) * sfx + fx * (eventId >= 6 ? voice : sfx) + ambient * filtered * (wind + .56f * speed * speed));
                float near = (Sin(a * 2) * opponent * .075f + Sin(a * 6) * whistle * .13f) * master * sfx;
                for (int j = 0; j < channels; j++)
                    data[i + j] = Clamp(v + near * (1 + (j == 0 ? -pan : pan)));
            }
            musicPlayer?.Mix(data, channels, rate, master * music);
        }
    }
}
