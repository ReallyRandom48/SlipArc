using Slip;
public static partial class Checks
{
    static void Audio()
    {
        var g = new Game();
        var syn = new Synth();
        syn.Sync(g);
        syn.Cue(1);
        var buf = new float[8192];
        syn.Mix(buf, 2, 44100);
        Assert(System.Array.Exists(buf, x => x > .03f) && System.Array.TrueForAll(buf, x => x >= -1 && x <= 1), "stereo synthesis");
        g.volume[0] = 0;
        syn.Sync(g);
        syn.Mix(buf, 2, 44100);
        Assert(System.Array.TrueForAll(buf, x => x == 0), "master mute");
    }
}
