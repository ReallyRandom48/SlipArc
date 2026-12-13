using System;
using V = System.Numerics.Vector3;
namespace Slip
{
    public sealed partial class Game
    {
        public float projectionX = 270f * 9 / 16, projectionY = 270;
        void MissileDisplay(ICanvas h)
        {
            var s = ship;
            if (s.item != Item.Missile) return;
            var rival = s.marked;
            int color = s.locked ? Mint : Orange;
            h.Rect(413, 89, 134, 25, Ink);
            string label = rival == null ? "SEARCHING" : s.locked ? "LOCKED" : "ACQUIRING";
            h.Text(478 - label.Length * 4, 91, 14, color, label);
            if (rival == null) return;
            h.Rect(418, 109, (int)(124 * s.acquisition), 3, color);
            V delta = rival.pose.p - cam.view.p;
            float z = V.Dot(delta, cam.view.f);
            if (z < .5f || drive.rear) return;
            float scale = 1 / (z * (float)Math.Tan(cam.fov * M.Rad * .5f));
            int x = 480 + (int)(projectionX * scale * V.Dot(delta, cam.view.r));
            int y = 270 - (int)(projectionY * scale * V.Dot(delta, cam.view.u));
            int r = (int)(M.Clamp(2.6f * projectionY * scale, 15, 68) + 15 * (1 - s.acquisition));
            if (x < r || x > 960-r || y < r || y > 540-r) return;
            for (int i=-1;i<=1;i+=2)
                for (int j=-1;j<=1;j+=2)
                {
                    int a=x+i*r,b=y+j*r;
                    h.Rect(a-(i>0?10:0),b,12,2,color);
                    h.Rect(a,b-(j>0?10:0),2,12,color);
                }
            int meters = (int)M.Wrap(rival.distance - s.distance, track.length);
            string tag = rival.stats.team.ToUpperInvariant()+"  "+meters+" M";
            int w = tag.Length * 8 + 12;
            h.Rect(x-w/2,y-r-23,w,19,Ink);
            h.Text(x-w/2+5,y-r-22,12,color,tag);
        }
    }
}
