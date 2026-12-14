using System;
using V = System.Numerics.Vector3;
namespace Slip
{
    public sealed partial class Game
    {
        void RouteChart(ICanvas h)
        {
            int x = 660, y = 24, width = 270, height = 158;
            h.Rect(x, y, width, height, Ink);
            h.Rect(x, y, 4, height, Mint);
            h.Text(x + 18, y + 12, 13, White, Teams.Places[theme].ToUpperInvariant() + "    /    " + (layout + 1) + (reverse ? "R" : "F"));
            float minX = float.MaxValue, maxX = -minX, minZ = minX, maxZ = -minX;
            foreach (var section in track.samples)
            {
                var p = section.frame.p;
                minX = Math.Min(minX, p.X);
                maxX = Math.Max(maxX, p.X);
                minZ = Math.Min(minZ, p.Z);
                maxZ = Math.Max(maxZ, p.Z);
            }
            float scale = Math.Min(137 / Math.Max(1, maxZ - minZ), 100 / Math.Max(1, maxX - minX));
            for (int i = 0; i < 145; i++)
            {
                int j = 144 - i;
                var p = track.At(track.length * j / 144f).frame.p;
                h.Rect(x + 17 + (int)((p.Z - minZ) * scale), y + 39 + (int)((p.X - minX) * scale), j == 0 ? 6 : 3, j == 0 ? 6 : 3, j == 0 ? Orange : Mint);
            }
            h.Text(x + 165, y + 49, 20, White, (track.length / 1000).ToString("0.00"));
            h.Text(x + 165, y + 75, 13, Dim, "KILOMETRES");
            h.Text(x + 165, y + 104, 13, Orange, reverse ? "REVERSE" : "FORWARD");
            h.Text(x + 165, y + 126, 13, Dim, "12 GATES");
        }
        void FlightData(ICanvas h)
        {
            var s = ship;
            if (s.boost > 0)
            {
                for (int i = 0; i < 6; i++)
                {
                    int y = 168 + i * 34, j = (int)(clock * 840 + i * 43) % 82;
                    h.Rect(j, y, 20 + i * 5, 2, i % 2 == 0 ? Mint : White);
                    h.Rect(960 - j - 20 - i * 5, y, 20 + i * 5, 2, i % 2 == 0 ? Mint : White);
                }
            }
            if (race.time < 0)
            {
                h.Rect(258, 365, 444, 43, Ink);
                h.Text(275, 376, 16, Mint, "W  Thrust      A/D  Steer      Q/E  Airbrakes      Space  Item");
            }
            else if (mode == Mode.Practice)
            {
                h.Rect(22, 105, 190, 69, Ink);
                h.Text(34, 116, 15, Mint, s.grounded ? "SURFACE LOCK" : "AIRBORNE");
                h.Text(34, 142, 14, White, "Lift  " + V.Dot(s.pose.p - s.section.frame.p, s.section.frame.u).ToString("0.00") + " m   /   " + (int)(s.yaw / M.Rad) + " deg/s");
            }
            if (s.jam > 0 || s.barrier > 0 || s.boost > 0)
                h.Text(751, cam.cockpit ? 350 : 408, 17, Mint, s.jam > 0 ? "DISRUPTED" : s.barrier > 0 ? "AEGIS" : "SURGE");
            if (mode == Mode.Challenge)
                h.Text(350, 136, 16, White, goals[challenge]);
            if (!cam.cockpit && s.energy < 24 && M.Sin(clock * 9) > 0)
                h.Rect(22, 435, 260, 5, Orange);
        }
    }
}
