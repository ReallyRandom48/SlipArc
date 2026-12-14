using System;
using V = System.Numerics.Vector3;

namespace Slip
{
    public sealed partial class Game
    {
        const int Rim = 0x39536b, Carbon = 0x101d2d;

        void Cockpit(ICanvas h)
        {
            if (!drive.rear) PadMarkers(h);
            for (int side = -1; side <= 1; side += 2)
            {
                int X(int inset) => 480 + side * (480 - inset);
                // Canopy rails and the two angled instrument housings.
                h.Line(X(-20), 218, X(85), 432, 24, Ink);
                h.Line(X(-10), 216, X(95), 430, 3, Rim);
                h.Line(X(23), 286, X(39), 319, 3, Mint);
                h.Line(X(-30), 468, X(170), 468, 150, Ink);
                h.Line(X(142), 436, X(302), 552, 104, Ink);
                h.Line(X(0), 394, X(173), 394, 5, Rim);
                h.Line(X(171), 394, X(295), 482, 5, Rim);
                h.Line(X(183), 409, X(240), 450, 3, Mint);
                for (int i = 0; i < 5; i++)
                    h.Line(X(12), 446 + i * 9, X(34), 446 + i * 9, 4, Rim);
            }
            h.Rect(0, 482, 960, 58, Ink);
            h.Rect(293, 480, 374, 3, Rim);
            h.Rect(395, 445, 170, 38, Ink);
            h.Rect(395, 445, 170, 2, Rim);
            h.Text(449, 447, 11, Dim, drive.rear ? "REAR VIEW" : "THROTTLE");
            for (int i = 0; i < 16; i++)
                h.Rect(409 + i * 9, 466, 7, 8, i < ship.throttle * 16 ? Mint : Rim);

            float shield = M.Clamp(ship.energy / ship.stats.shield, 0, 1);
            int speed = (int)(ship.speed * 3.6f);
            Dial(h, 116, shield, (int)Math.Round(shield * 100) + "%", "SHIELD", shield < .25f ? Orange : Mint);
            Dial(h, 844, ship.speed / (ship.limit * 1.28f), speed.ToString("000"), "KM/H", ship.boost > 0 ? Orange : 0x63cbff);
        }

        static void Dial(ICanvas h, int x, float fraction, string value, string unit, int tint)
        {
            const int y = 469;
            fraction = M.Clamp(fraction, 0, 1);
            void Stroke(float t, int start, int end, int width, int color)
            {
                float a = (145 + t * 250) * M.Rad;
                float dx = M.Cos(a), dy = M.Sin(a);
                h.Line(x + (int)(dx * start), y + (int)(dy * start),
                       x + (int)(dx * end), y + (int)(dy * end), width, color);
            }
            for (int i = 0; i <= 40; i++)
            {
                float t = i / 40f;
                Stroke(t, 54, 63, 5, t <= fraction ? tint : Rim);
                if (i % 5 == 0) Stroke(t, 45, 51, 2, White);
            }
            Stroke(fraction, 25, 60, 4, White);
            h.Text(x - value.Length * 8, y - 16, 26, White, value);
            h.Text(x - unit.Length * 4, y + 16, 12, tint, unit);
        }

        void PadMarkers(ICanvas h)
        {
            int previousX = -1000, previousY = -1000;
            foreach (var pad in race.pads)
            {
                bool item = pad.type == PadType.Item;
                if (pad.cool > 0 || (item ? !race.combat : pad.type != PadType.Surge)) continue;
                float ahead = M.Wrap(pad.at - ship.distance, track.length);
                if (ahead < 5 || ahead > 180) continue;
                V delta = pad.pose.p - cam.view.p;
                float depth = V.Dot(delta, cam.view.f);
                if (depth < 4) continue;
                float scale = 1 / (depth * (float)Math.Tan(cam.fov * M.Rad * .5f));
                int x = 480 + (int)(projectionX * scale * V.Dot(delta, cam.view.r));
                int y = 270 - (int)(projectionY * scale * V.Dot(delta, cam.view.u));
                if (x < 58 || x > 902 || y < 155 || y > 438) continue;
                int anchor = x;
                int top = y - 49;
                if (Math.Abs(x - previousX) < 114 && Math.Abs(top - previousY) < 32)
                    x = previousX + (previousX > 480 ? -118 : 118);
                previousX = x;
                previousY = top;
                int color = pad.Color;
                h.Line(x, top + 20, anchor, y - 9, 2, color);
                h.Line(anchor - 6, y - 14, anchor, y - 8, 3, color);
                h.Line(anchor + 6, y - 14, anchor, y - 8, 3, color);
                h.Rect(x - 55, top, 110, 21, Ink);
                h.Rect(x - 55, top, 3, 21, color);
                h.Text(x - 49, top + 2, 12, color, item ? "PICKUP" : "BOOST");
                h.Text(x + 4, top + 2, 12, White, (int)ahead + " M");
            }
        }
    }
}
