using System;
namespace Slip
{
    public sealed partial class Game
    {
        // Nine rows per symbol, indexed by inventory type.
        static readonly int[][] icons ={
   new[]{0,0,0,0,0,0,0,0,0},
   new[]{16,56,56,124,124,254,511,68,130},
   new[]{16,124,146,257,341,257,146,124,16},
   new[]{16,56,84,238,511,238,84,56,16},
   new[]{16,56,16,146,471,146,146,130,130},
   new[]{16,146,84,56,511,56,84,146,16},
   new[]{16,56,108,198,403,56,108,198,387},
   new[]{12,24,48,96,254,12,24,48,96},
   new[]{16,124,511,387,387,198,108,56,16},
   new[]{16,56,108,198,16,56,108,198,387},
   new[]{273,341,511,254,124,56,84,146,273}
  };
        void ItemHud(ICanvas h)
        {
            var held = ship.item;
            if (!race.combat)
                return;
            bool empty = held == Item.Empty;
            int color = empty ? Dim : held == Item.Signature ? ship.stats.paint : held == Item.Rush || held == Item.Aegis ? Mint : 0xd194ff;
            h.Rect(396, 14, 168, 75, Ink);
            h.Rect(389, 20, 182, 61, Ink);
            h.Rect(396, 14, 168, 3, color);
            h.Rect(389, 22, 3, 15, color);
            h.Rect(568, 22, 3, 15, color);
            if (empty)
            {
                h.Rect(461, 30, 38, 25, 0x21354b);
                h.Rect(463, 32, 34, 21, Ink);
                h.Rect(471, 41, 18, 3, Dim);
                h.Text(457, 61, 12, Dim, "EMPTY");
                return;
            }
            var rows = icons[(int)held];
            for (int y = 0; y < 9; y++)
            {
                int x = 0;
                while (x < 9)
                {
                    if ((rows[y] & (256 >> x)) == 0)
                    {
                        x++;
                        continue;
                    }
                    int start = x++;
                    while (x < 9 && (rows[y] & (256 >> x)) != 0)
                        x++;
                    h.Rect(462 + 4 * start, 23 + y * 4, 4 * (x - start), 4, color);
                }
            }
            string name = ItemNames.Labels[(int)held].ToUpperInvariant();
            h.Text(478 - (int)(name.Length * 4.8f), 62, 16, White, name);
            if (held == Item.Cannon)
            {
                h.Rect(425, 86, 110, 26, Ink);
                h.Text(450, 86, 15, ship.rounds <= 5 ? Orange : Mint, ship.rounds.ToString("00") + " / " + ShipController.MagazineSize);
                h.Rect(431, 107, 98 * ship.rounds / ShipController.MagazineSize, 3, color);
            }
        }
        void Feedback(ICanvas h)
        {
            var s = ship;
            float hit = s.damagePulse;
            if (hit > 0)
            {
                int w = (int)(hit * 5) + 1;
                for (int j = 0; j < 3; j++)
                {
                    int inset = j * (w + 1), length = (int)((.12f + hit * .26f) * 540) / (j + 1);
                    int color = j == 0 ? 0xff4329 : j == 1 ? 0xef4934 : 0xff9d38;
                    for (int k = 0; k < 2; k++)
                    {
                        h.Rect(inset, k == 0 ? inset : 540 - inset - w, length, w, color);
                        h.Rect(960 - inset - length, k == 0 ? inset : 540 - inset - w, length, w, color);
                        h.Rect(k == 0 ? inset : 960 - inset - w, inset, w, length, color);
                        h.Rect(k == 0 ? inset : 960 - inset - w, 540 - inset - length, w, length, color);
                    }
                }
                if (!cam.cockpit) h.Rect(36, 490, (int)(228 * Math.Min(1, s.energyBeforeHit / s.stats.shield)), 9, 0xff613e);
            }
            float d = PitLane.Signed(s.distance, track.length);
            if (d > -300 && d < -102 && !PitLane.Inside(s.section, s.side))
            {
                h.Rect(758, 141, 178, 33, Ink);
                h.Text(772, 148, 15, 0xffbc38, "PIT ENTRY     >>>");
            }
            if (PitLane.Inside(s.section, s.side))
            {
                h.Rect(385, 391, 190, 31, Ink);
                h.Text(396, 397, 15, Mint, d > -58 && d < 33 ? "+   SHIELD REPAIR" : d < 0 ? "PIT LANE" : "MERGE LEFT   <<<");
            }
        }
    }
}



