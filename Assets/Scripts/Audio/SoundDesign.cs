using System;
namespace Slip
{
    // Original arcade timbres with a short attack, pitch envelopes and layered tails.
    public static class SoundDesign
    {
        static readonly double[] lengths = { 0, .52, .83, .54, .145, .68, 1.14, .76, 1.12, .96, .87 };
        const double Tau = 2 * Math.PI;
        static double Chirp(double t, double hz, double sweep = 0) => Math.Sin(Tau * t * (hz + sweep * t * .5));
        static double Pulse(double t, double start, double hz, double decay)
        {
            double x = t - start;
            return x < 0 ? 0 : Chirp(x, hz) * Math.Exp(-decay * x) * Math.Min(1, x * 800);
        }
        public static float[] Render(Item item)
        {
            int k = (int)item;
            var clip = new float[(int)(WeaponSounds.Rate * lengths[k])];
            var rng = new Random(1200 + k);
            double low = 0, mid = 0, peak = .01;
            for (int i = 0; i < clip.Length; i++)
            {
                double t = i / (double)WeaponSounds.Rate, u = i / (double)clip.Length;
                double n = rng.NextDouble() * 2 - 1;
                low += .022 * (n - low);
                mid += .23 * (n - mid);
                double hiss = mid - low, boom = Chirp(t, 145, -150) * Math.Exp(-6 * t), v;
                switch (item)
                {
                    case Item.Dart:
                        v = boom + .55 * Chirp(t, 840, -1500) * Math.Exp(-10 * t) + 2.3 * hiss * (1 - u);
                        break;
                    case Item.Missile:
                        v = .8 * Pulse(t, 0, 1200, 45) + .8 * Pulse(t, .058, 1500, 42) +
                          Math.Min(1, t * 11) * (1.9 * hiss + .5 * Chirp(t, 310, 960) + .53 * Chirp(t, 151, 480)) * (1 - u);
                        break;
                    case Item.Anchor:
                        v = 1.2 * Pulse(t, 0, 110, 24) + .72 * Pulse(t, .057, 180, 29) + hiss * Math.Exp(-21 * t) +
                          .6 * Pulse(t, .19, 775, 15) + .48 * Pulse(t, .32, 775, 18);
                        break;
                    case Item.Cannon:
                        v = (1.25 * Chirp(t, 310, -2750) + 1.9 * hiss) * Math.Exp(-36 * t) + .4 * Pulse(t, .022, 1560, 72);
                        break;
                    case Item.Nova:
                        v = (Math.Sin(6 * Chirp(t, 42, -29) + Tau * (805 * t - 535 * t * t)) + .62 * Chirp(t, 409, -510)) *
                          Math.Exp(-4 * t) + .75 * boom;
                        break;
                    case Item.Ripple:
                        v = (Chirp(t, 113, -62) + .43 * Chirp(t, 226, -124) + 2.4 * low) * (1 - u) * (.64 + .36 * Chirp(t, 10, -7));
                        break;
                    case Item.Static:
                        v = (1.5 * hiss + Math.Sin(Tau * 615 * t + 6 * Chirp(t, 97)) + .33 * Chirp(t, 1340, -850)) *
                          Math.Exp(-3.9 * t) * (.5 + .5 * Chirp(t, 25, 28));
                        break;
                    case Item.Aegis:
                        v = Pulse(t, 0, 392, 3) + .84 * Pulse(t, .075, 493.88, 3.8) + .76 * Pulse(t, .15, 587.33, 4) +
                          .52 * Pulse(t, .22, 784, 4.6) + .2 * Pulse(t, .245, 1568, 6);
                        break;
                    case Item.Rush:
                        v = (Chirp(t, 82, 520) + .48 * Chirp(t, 164, 1040) + 2 * hiss) * Math.Sin(Math.PI * Math.Sqrt(u));
                        break;
                    default:
                        v = Pulse(t, 0, 220, 6) + Pulse(t, .08, 330, 6) + Pulse(t, .16, 440, 6) + Pulse(t, .24, 660, 6) +
                          .77 * Pulse(t, .24, 110, 6) + hiss * Math.Exp(-4 * t);
                        break;
                }
                v *= Math.Min(1, t * 660) * Math.Min(1, (1 - u) * 6);
                clip[i] = (float)v;
                peak = Math.Max(peak, Math.Abs(v));
            }
            for (int i = 0; i < clip.Length; i++)
                clip[i] *= (float)(.88 / peak);
            return clip;
        }
    }
}

