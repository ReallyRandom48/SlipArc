using System;
using System.Collections.Generic;
using static Slip.M;
namespace Slip
{
    public sealed partial class RaceManager
    {
        public TrackSpline road;
        public ShipController[] field;
        public List<Pad> pads = new List<Pad>();
        public float time = -3;
        public int total = 3;
        public bool ended, auto; public int skill = 1;
        public ShipController pilot => field[0];
        public RaceManager(TrackSpline t, int count = 1)
        {
            road = t;
            field = new ShipController[count];
            for (int i = 0; i < count; i++)
            {
                float at = -4 - 8 * (i / 3);
                field[i] = new ShipController(new ShipStats(), t, at, count == 1 ? 0 : (i % 3 - 1) * 5)
                {
                    id = i,
                    laps = new LapTracker(at),
                    rank = i + 1
                };
            }
            for (int j = 0; j < 10; j++)
                pads.Add(new Pad(t, t.length * (j + .72f) / 10, (j % 2 == 0 ? 5 : -5), PadType.Item, w: 5.5f, len: 12));
            for (int j = 0; j < 10; j++)
                pads.Add(new Pad(t, t.length - 53 + j * 9, PitLane.Center(t.At(-53 + j * 9)), PadType.Service, 5.8f, 9));
            pads.Add(new Pad(t, t.length * .44f, 0, PadType.Ramp));
            pads.Add(new Pad(t, t.length * .68f, -8, PadType.Heat));
            for (int j = 0; j < 12; j++)
                pads.Add(new Pad(t, t.length * (j + .4f) / 12, j == 3 ? -8 : (j % 3 - 1) * 4, PadType.Surge));
            foreach (var pad in pads)
                if (t.At(pad.at).divider > 0 && pad.type == PadType.Item)
                {
                    pad.lane = 8;
                    pad.pose = t.At(pad.at).frame;
                    pad.pose.p = pad.pose.At(8, .105f, 0);
                }
        }
        public Action<ShipController, Drive, float> physics;
        public void Tick(Drive d, float dt)
        {
            if (ended)
                return;
            time += dt;
            if (time < 0)
                return;
            foreach (var p in pads)
                p.cool = Math.Max(0, p.cool - dt);
            foreach (var c in field)
            {
                if (c.finish > 0 || c.outOfRace)
                {
                    c.death -= dt;
                    continue;
                }
                c.damagePulse = Math.Max(0, c.damagePulse - dt * 2.1f);
                c.command = c.id == 0 && !auto ? d : c.ai.Think(this, c, dt);
                CombatStep(c, dt);
                if (c.outOfRace)
                    continue;
                if (physics == null)
                    c.Step(road, c.command, dt);
                else
                    physics(c, c.command, dt);
                foreach (var p in pads)
                    if (p.cool <= 0 && p.Contains(c, road.length))
                    {
                        Pickup(c, p, dt);
                    }
                if (c.laps.Advance(c.distance, road.length, time, c.forward) && c.laps.laps == total)
                    c.finish = time;
            }
            Projectiles(dt);
            if (physics == null)
                for (int i = 0; i < field.Length; i++)
                    for (int j = i + 1; j < field.Length; j++)
                    {
                        var a = field[i];
                        var b = field[j];
                        if (a.outOfRace || b.outOfRace || a.finish > 0 || b.finish > 0)
                            continue;
                        var delta = a.pose.p - b.pose.p;
                        float sq = delta.LengthSquared();
                        if (sq > 10 || sq < .001f)
                            continue;
                        var n = Unit(delta);
                        float impulse = Math.Max(0, -System.Numerics.Vector3.Dot(a.velocity - b.velocity, n)) * .6f;
                        a.velocity += n * impulse;
                        b.velocity -= n * impulse;
                        a.pose.p += n * .08f;
                        b.pose.p -= n * .08f;
                        if (impulse > 3)
                        {
                            a.Impact(impulse * .26f);
                            b.Impact(impulse * .26f);
                        }
                    }
            Rank();
            ended = pilot.finish > 0 || pilot.outOfRace && pilot.death <= 0;
        }
        public void Rank()
        {
            foreach (var c in field)
            {
                c.rank = 1;
                foreach (var b in field)
                {
                    if (c == b)
                        continue;
                    if (c.outOfRace != b.outOfRace)
                    {
                        if (c.outOfRace)
                            c.rank++;
                        continue;
                    }
                    if (c.finish > 0 || b.finish > 0)
                    {
                        if (b.finish > 0 && (c.finish == 0 || b.finish < c.finish || (b.finish == c.finish && b.id < c.id)))
                            c.rank++;
                        continue;
                    }
                    if (b.laps.laps > c.laps.laps || (b.laps.laps == c.laps.laps && (b.distance > c.distance || b.distance == c.distance && b.id < c.id)))
                        c.rank++;
                }
            }
        }
    }
}
