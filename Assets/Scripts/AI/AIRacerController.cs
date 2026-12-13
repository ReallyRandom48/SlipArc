using System;
using V = System.Numerics.Vector3;
using static Slip.M;
namespace Slip
{
    public sealed class AIRacerController
    {
        float delay;
        Drive last;
        public Drive Think(RaceManager race, ShipController c, float dt)
        {
            var road = race.road;
            float x = c.side, v = c.speed;
            int skill = race.skill;
            if (c.distance - c.progressMark > 4)
            {
                c.progressMark = c.distance;
                c.stuck = 0;
            }
            else
                c.stuck += dt;
            if (c.stuck > 3.5f)
            {
                c.Reset(road, c.distance);
                c.stuck = 0;
                c.progressMark = c.distance;
                delay = 0;
            }
            delay -= dt;
            if (delay > 0)
                return last;
            delay = .102f - skill * .031f;
            float lead = PitLane.Inside(c.section, c.side) ? 21 : c.section.divider > 0 ? 14 + v * .31f : 13 + v * .49f;
            Pose aim = road.At(c.distance + lead).frame;
            float bend = V.Dot(road.At(c.distance + lead * 1.6f).frame.f, c.section.frame.r);
            float lane = Sin(c.id * 2.6f) * 3 + Sin(c.distance * .023f + c.id) * (.95f - .28f * skill);
            float closest = 92;
            foreach (var pad in race.pads)
            {
                float ahead = Wrap(pad.at - c.distance, road.length);
                if (ahead < closest && pad.cool <= 0 && (pad.type == PadType.Surge || pad.type == PadType.Item ||
                 pad.type == PadType.Service && c.energy < c.stats.shield * .56f))
                {
                    closest = ahead;
                    lane = pad.lane;
                }
            }
            foreach (var b in race.field)
            {
                if (b == c || b.outOfRace || b.finish > 0)
                    continue;
                float gap = b.distance - c.distance;
                if (gap > 0 && gap < 27 && Math.Abs(x - b.side) < 3.7f && b.speed <= v + 3)
                    lane = b.side + (x > b.side ? 4.6f : -4.6f);
            }
            lane = TrackBoundary.Guide(road, c, lane);
            lane = Clamp(lane, -aimWidth(road, c.distance + lead), aimWidth(road, c.distance + lead));
            lane = PitLane.Steer(road, c, lead, lane);
            V goal = Unit(aim.At(lane, 0, 0) - c.pose.p);
            float angle = (float)Math.Atan2(V.Dot(goal, c.pose.r), V.Dot(goal, c.pose.f));
            float turn = angle * 3.35f + bend * .26f - c.yaw * .19f;
            float safe = c.limit * (.76f + .081f * skill + .033f * Sin(c.id * 8)) /
             (1 + Math.Abs(bend) * .53f + Math.Abs(angle) * .4f);
            last = new Drive
            {
                steer = Clamp(turn),
                gas = v < safe ? 1 : 0,
                brake = Clamp((v - safe - 3) * .048f, 0, .74f),
                left = Clamp(-turn - 1, 0, 1),
                right = Clamp(turn - 1, 0, 1)
            };
            return last;
        }
        static float aimWidth(TrackSpline t, float at) => t.At(at).width - 3;
    }
}
