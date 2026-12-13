using Slip;
public static partial class Checks
{
    static void MissileTests()
    {
        var r = new RaceManager(new TrackSpline(),3){time=0};
        var a = r.pilot;var b = r.field[1];var c = r.field[2];
        a.Reset(r.road,-8);b.Reset(r.road,-14);c.Reset(r.road,150);
        a.item=Item.Missile;
        r.Acquire(a,1);r.Fire(a);
        Assert(a.marked==null && a.item==Item.Missile,"no lock preserves pickup");
        b.Reset(r.road,22,5);c.Reset(r.road,52);
        r.Acquire(a,.1f);r.Fire(a);
        Assert(a.marked==b && !a.locked && a.item==Item.Missile,"nearest rival across lap boundary, early fire blocked");
        r.Acquire(a,.3f);c.Reset(r.road,10);
        r.Acquire(a,.01f);
        Assert(a.locked && a.marked==b,"retained lock");
        b.outOfRace=true;r.Acquire(a,.01f);
        Assert(!a.locked && a.marked==c,"reacquire on elimination");
        a.jam=1;r.Acquire(a,.5f);
        Assert(a.marked==null,"disruption clears missile lock");
        a.jam=0;r.Acquire(a,.4f);r.Fire(a);
        Assert(a.item==Item.Empty && r.pool[0].target==c,"missile assigned to highlighted rival");
    }
}
