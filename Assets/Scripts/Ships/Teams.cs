namespace Slip
{
    public static class Teams
    {
        public static ShipStats[] Create()
        {
            string[] names = { "Aster", "Kiteworks", "Helio Nine", "Oriel", "Kestrel", "Vanta", "Mako", "Flint" };
            string[] bios = { "Balanced survey wing", "Short wheelbase drift specialist", "Sunfoil sprint contender", "High stability courier", "Agile alpine interceptor", "Heavy endurance chassis", "Rapid launch catamaran", "Armoured arc runner" };
            int[] cols = { 0x42ffd3, 0xff7c30, 0xffdc41, 0xa575ff, 0x76ceff, 0xf74371, 0xd1ff54, 0xcacfe8 };
            var list = new ShipStats[8];
            for (int i = 0; i < 8; i++)
            {
                float a = new float[] { 0, -1, 1, .4f, -.8f, .65f, -.45f, .2f }[i];
                list[i] = new ShipStats
                {
                    team = names[i],
                    paint = cols[i],
                    bio = bios[i],
                    top = 109 + 13 * a,
                    turn = 1.58f - .28f * a,
                    mass = 850 + 85 * a,
                    thrust = 47 - 4 * a + (i == 6 ? 6 : 0),
                    brakes = 1 + .09f * (i % 3),
                    stability = .96f + .04f * (i % 4),
                    power = .92f + i * .03f,
                    shield = 100 + (i % 2 == 0 ? -7 : 14) + a * 10
                };
            }
            return list;
        }
        public static readonly string[] Places = { "Silt Harbor", "Blue Divide", "Orchid Vault", "Sunwash", "Caldera Six", "Isobar", "Night Exchange" };
        public static readonly int[] Skies = { 0xf4b282, 0x9bc6ed, 0x88d9c2, 0x73c8f6, 0xd05c45, 0xd7eef5, 0x493374 };
    }
}
