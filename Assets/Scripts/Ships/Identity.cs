using V = System.Numerics.Vector3;
namespace Slip
{
    public static partial class TrackMeshGenerator
    {
        static void Wing(Geo g, V root, V tip, V trailing, int k)
        {
            V rib = (root + tip + trailing) / 3 + V.UnitY * .19f;
            g.Tri(root, tip, rib, k);
            g.Tri(rib, tip, trailing, Geo.Shade(k, .67f));
            g.Tri(root, rib, trailing, 0xe8f5ff);
            g.Tri(root, trailing, tip, 0x263345);
        }
        static void Trim(Geo g, Pose p, int id, int k)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                float w = s * (1.05f + .1f * (id % 3));
                V nose = new V(0, .12f, 1), tail = new V(w, .24f, -1.8f);
                switch (id)
                {
                    case 0:
                        Wing(g, nose, new V(s * 1.88f, .12f, -.44f), tail, k);
                        break;
                    case 1:
                        Wing(g, new V(w, 0, 0), new V(s * 2.08f, .53f, 1.4f), tail, k);
                        break;
                    case 2:
                        Wing(g, nose, new V(s * 2.18f, -.18f, -1.7f), new V(0, 0, -1.6f), k);
                        g.Box(p, s * .34f, .2f, 1.45f, .13f, .2f, 1.8f, 0x354456);
                        break;
                    case 3:
                        Wing(g, nose, new V(w, .22f, 2.34f), new V(s * 1.55f, -.1f, -1.22f), k);
                        Wing(g, tail, new V(w * 1.7f, 1.1f, -.7f), new V(w, .39f, .8f), 0xfcf5fb);
                        break;
                    case 4:
                        Wing(g, new V(w * .51f, .28f, -1), new V(s * 2.25f, .61f, -2.32f), nose, k);
                        g.Box(p, s * .23f, .18f, 1.52f, .16f, .12f, 2.52f, k);
                        break;
                    case 5:
                        g.Box(p, w * .76f, .04f, -.55f, 1.3f, .52f, 2.8f, k);
                        for (int a = 0; a < 4; a++)
                            g.Box(p, w, .32f, -1.54f + a * .28f, .66f, .12f, .14f, 0x364456);
                        break;
                    case 6:
                        Wing(g, new V(w, .26f, 1.3f), new V(s * 1.72f, .12f, 2.87f), tail, k);
                        g.Box(p, s * .71f, .28f, -.66f, .14f, .22f, 1.65f, 0x344354);
                        break;
                    case 7:
                        Wing(g, nose, new V(0, 1.54f, -1.83f), tail, k);
                        g.Box(p, w, .07f, -.73f, 1, .38f, 2.04f, 0x485561);
                        break;
                }
            }
        }
    }
    public sealed partial class Game
    {
        static readonly string[][] logos ={
  new[]{"00100","01110","11011","11111","10001"},
  new[]{"10011","10110","11100","11010","10011"},
  new[]{"01110","11011","10101","11011","01110"},
  new[]{"01111","11001","10001","10011","11110"},
  new[]{"10001","01010","11111","01010","10001"},
  new[]{"10001","11011","01010","01110","00100"},
  new[]{"10001","11011","10101","10101","10001"},
  new[]{"11111","11000","11110","11000","10000"}};
        void Logo(ICanvas h, int x, int y, int k)
        {
            for (int j = 0; j < 5; j++)
                for (int i = 0; i < 5; i++)
                    if (logos[team][j][i] == '1')
                        h.Rect(x + i * 7, y + j * 7, 7, 7, k);
        }
    }
}
