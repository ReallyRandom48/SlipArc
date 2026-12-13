using System;
namespace Slip
{
    [Serializable]
    public class ShipStats
    {
        public string team = "Aster", bio = "Precision survey craft";
        public int paint = 0x31ebcc;
        public float top = 92, thrust = 38, turn = 1.35f, shield = 100, mass = 850, brakes = 1, stability = 1, power = 1;
        public float height = 1.45f, spring = 145, damping = 21, gravity = 24, grip = 5.8f;
        public ShipStats Copy() => (ShipStats)MemberwiseClone();
    }
}
