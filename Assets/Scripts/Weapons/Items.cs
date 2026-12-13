using System;
using V = System.Numerics.Vector3;
using static Slip.M;
namespace Slip
{
    public enum Item
    {
        Empty, Dart, Missile, Anchor, Cannon, Nova, Ripple, Static, Aegis, Rush, Signature
    }
    [Serializable]
    public class ItemSpec
    {
        public Item kind;
        public int weight;
        public float damage, range, duration;
        public ItemSpec(Item k, int w, float power, float meters, float seconds)
        {
            kind = k;
            weight = w;
            damage = power;
            range = meters;
            duration = seconds;
        }
        public static ItemSpec[] Defaults() => new[]{
  new ItemSpec(Item.Empty,0,0,0,0),new ItemSpec(Item.Dart,18,16,240,2),
  new ItemSpec(Item.Missile,11,19,275,3),new ItemSpec(Item.Anchor,12,18,0,22),
  new ItemSpec(Item.Cannon,9,6,160,1),new ItemSpec(Item.Nova,6,30,300,2),
  new ItemSpec(Item.Ripple,6,15,430,4),new ItemSpec(Item.Static,9,7,200,2),
  new ItemSpec(Item.Aegis,12,0,0,4),new ItemSpec(Item.Rush,12,0,0,2.5f),
  new ItemSpec(Item.Signature,5,22,260,3)};
    }
    public sealed partial class ShipController
    {
        public const int MagazineSize = 30;
        public int rounds
        {
            get; private set;
        }
        Item held;
        public Item item
        {
            get => held;
            set
            {
                held = value;
                marked = null;
                acquisition = 0;
                rounds = value == Item.Cannon ? MagazineSize : 0;
            }
        }
        public void ConsumeShot()
        {
            if (item == Item.Cannon && --rounds > 0)
            {
                fireWait = .1f;
                return;
            }
            item = Item.Empty;
            fireWait = 1.7f;
        }
        public float barrier, jam, fireWait, death;
        public void Damage(float amount)
        {
            if (barrier > 0 || outOfRace)
                return;
            Impact(amount);
            velocity *= .88f;
        }
    }
    public sealed class Bolt
    {
        public bool live;
        public ShipController owner, target;
        public Item kind;
        public float time, start, at, lane, rate, damage, range;
        public Pose pose;
        public int color;
    }
    public sealed partial class RaceManager
    {
        public ItemSpec[] items = ItemSpec.Defaults();
        public Bolt[] pool = Array.ConvertAll(new int[96], x => new Bolt());
        readonly Random rng = new Random(845);
        public Action<int> sound;
        public Action<Item, float> rivalSound;
        public bool combat = true, immortal;
        public ShipController Lock(ShipController c, float range = 220)
        {
            ShipController result = null;
            foreach (var b in field)
            {
                if (b == c || b.outOfRace || b.finish > 0)
                    continue;
                float d = Wrap(b.distance - c.distance, road.length);
                if (d > .5f && d < range)
                {
                    range = d;
                    result = b;
                }
            }
            return result;
        }
        public void Pickup(ShipController c, Pad p, float dt)
        {
            if (p.type == PadType.Service)
            {
                c.energy = Math.Min(c.stats.shield, c.energy + dt * 58);
                c.velocity *= 1 - dt * .65f;
                return;
            }
            if (p.type == PadType.Heat)
            {
                c.Impact(dt * 24);
                return;
            }
            if (p.type == PadType.Ramp)
            {
                c.velocity += c.pose.u * 9;
                p.cool = .95f;
                return;
            }
            if (p.type == PadType.Surge)
            {
                c.boost = 1.1f;
                p.cool = 1.8f;
                if (c.id == 0)
                    sound?.Invoke(1);
                return;
            }
            if (!combat || c.item != Item.Empty)
                return;
            int sum = 0;
            foreach (var spec in items)
                sum += spec.weight;
            if (sum <= 0)
                return;
            int choice = rng.Next(sum);
            foreach (var spec in items)
                if ((choice -= spec.weight) < 0)
                {
                    c.item = spec.kind;
                    break;
                }
            p.cool = 1.5f;
            if (c.id == 0)
                sound?.Invoke(2);
        }
        public void Fire(ShipController c)
        {
            if (!combat || c.item == Item.Empty || c.fireWait > 0 || c.jam > 0)
                return;
            Item k = c.item;
            var spec = items[(int)k];
            var target = k == Item.Missile ? c.marked : Lock(c, spec.range);
            if (k == Item.Missile && (!c.locked || !Eligible(c, target)))
                return;
            if (k == Item.Aegis)
                c.barrier = spec.duration;
            else if (k == Item.Rush)
                c.boost = spec.duration;
            else
            {
                int shots = k == Item.Signature ? 1 + c.team % 3 : 1;
                for (int j = 0; j < shots; j++)
                {
                    int idx = 0;
                    while (idx < pool.Length && pool[idx].live)
                        idx++;
                    if (idx == pool.Length)
                        return;
                    Bolt b = pool[idx];
                    b.live = true;
                    b.owner = c;
                    b.target = target;
                    b.kind = k;
                    b.time = spec.duration;
                    b.start = c.distance;
                    b.at = b.start + (k == Item.Anchor ? -4 : 3);
                    b.lane = c.side + (j - (shots - 1) * .5f) * 1.6f;
                    b.rate = k == Item.Anchor ? 0 : k == Item.Ripple ? 145 : 185 + j * 5;
                    b.damage = spec.damage * c.stats.power / (k == Item.Signature ? shots : 1);
                    b.range = spec.range;
                    b.color = k == Item.Signature ? c.stats.paint : k == Item.Ripple ? 0x3cffff : k == Item.Anchor ? 0xff4521 : 0xffde5c;
                    b.pose = c.pose;
                }
            }
            if (c.id == 0)
                sound?.Invoke(ItemNames.Cue(k));
            else
            {
                float distance = V.Distance(c.pose.p, pilot.pose.p);
                if (distance < 65)
                    rivalSound?.Invoke(k, .34f * (1 - distance / 65));
                if (k == Item.Missile && target == pilot)
                    sound?.Invoke(6);
            }
            c.ConsumeShot();
        }
        void CombatStep(ShipController c, float dt)
        {
            c.fireWait -= dt;
            c.jam -= dt;
            c.barrier -= dt;
            Acquire(c, dt);
            if (c.command.fire)
                Fire(c);
            if (c.id != 0 || auto)
            {
                if (c.item == Item.Anchor || c.item == Item.Aegis || c.item == Item.Rush || Lock(c, 70 + skill * 35) != null)
                    Fire(c);
            }
            if (c.jam > 0)
            {
                c.command.steer *= .38f;
                c.command.gas *= .6f;
            }
            if (immortal)
                c.energy = c.stats.shield;
            if (c.energy <= 0 && !c.outOfRace)
            {
                c.outOfRace = true;
                c.death = 1.3f;
                c.velocity = V.Zero;
                if (c.id == 0)
                    sound?.Invoke(5);
            }
        }
        void Projectiles(float dt)
        {
            foreach (var b in pool)
            {
                if (!b.live)
                    continue;
                b.time -= dt;
                b.at += dt * b.rate;
                if (b.time <= 0 || b.range > 0 && b.at - b.start > b.range)
                {
                    b.live = false;
                    continue;
                }
                if (b.kind == Item.Missile)
                {
                    if (b.target.outOfRace || b.target.finish > 0)
                    {
                        b.live = false;
                        continue;
                    }
                    b.lane = Mix(b.lane, b.target.side, Clamp(dt * 18, 0, 1));
                }
                else if (b.target != null && b.kind == Item.Signature)
                    b.lane = Mix(b.lane, b.target.side, dt * (3 + b.owner.team));
                b.pose = road.At(b.at).frame;
                b.pose.p = b.pose.At(b.lane, 1.38f, 0);
                foreach (var c in field)
                {
                    if (c == b.owner || c.outOfRace || c.finish > 0 || (b.kind == Item.Missile && c != b.target))
                        continue;
                    float delta = Wrap(c.distance - b.at + road.length * .5f, road.length) - road.length * .5f;
                    if (Math.Abs(delta) > 2.8f || b.kind != Item.Ripple && Math.Abs(c.side - b.lane) > 2.35f)
                        continue;
                    if (b.kind == Item.Static && c.barrier <= 0)
                        c.jam = 1.85f;
                    c.Damage(b.damage);
                    if (c.id == 0)
                        sound?.Invoke(4);
                    b.live = false;
                    break;
                }
            }
        }
    }
}




