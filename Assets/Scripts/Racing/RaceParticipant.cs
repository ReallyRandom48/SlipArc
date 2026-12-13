using System;
using V = System.Numerics.Vector3;
namespace Slip
{
    public sealed partial class ShipController
    {
        public AIRacerController ai = new AIRacerController(); public LapTracker laps;
        public int id, team, rank, branch;
        public float finish, stuck, progressMark, braking;
        public bool outOfRace;
        public Drive command;
        public float side => V.Dot(pose.p - section.frame.p, section.frame.r);
        public float forward => V.Dot(velocity, section.frame.f);
    }
}
