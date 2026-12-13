namespace Slip
{
    public static class ShipAirbrakes
    {
        public static float Yaw(Drive d, ShipStats s) => (d.right - d.left) * .97f * s.brakes;
        public static float Drag(Drive d, ShipStats s) => s.brakes * (.19f * (d.left + d.right) + .9f * d.left * d.right) + d.brake * 1.35f;
    }
}
