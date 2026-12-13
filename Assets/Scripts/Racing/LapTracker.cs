using System;
namespace Slip
{
    public sealed class LapTracker
    {
        public const int Gates = 12;
        public int passed, laps;
        public float previous, start, best, last;
        public bool invalid, wrong;
        public LapTracker(float distance)
        {
            previous = distance;
        }
        public float Next(float length) => length * (laps + (passed + 1f) / Gates);
        public bool Advance(float distance, float length, float time, float velocity)
        {
            wrong = velocity < -4;
            float delta = distance - previous, gate = Next(length);
            bool cross = previous < gate && distance >= gate;
            previous = distance;
            if (Math.Abs(delta) > 12)
            {
                invalid = true;
                return false;
            }
            if (!cross || velocity < 0)
                return false;
            passed++;
            if (passed < Gates)
                return false;
            last = time - start;
            start = time;
            passed = 0;
            laps++;
            if (!invalid && (best == 0 || last < best))
                best = last;
            invalid = false;
            return true;
        }
    }
}
