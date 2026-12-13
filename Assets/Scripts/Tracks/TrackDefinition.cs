#if UNITY_6000_0_OR_NEWER
using UnityEngine;
namespace Slip
{
    [CreateAssetMenu(menuName = "Slip Arc/Circuit")]
    public sealed class TrackDefinition : ScriptableObject
    {
        public int environment, layout;
        public Node[] points;
        public TrackSpline Build(bool reverse)
        {
            Node[] loop = (Node[])points.Clone();
            if (reverse)
            {
                System.Array.Reverse(loop, 1, loop.Length - 1);
                for (int i = 0; i < loop.Length; i++)
                    loop[i].bank *= -1;
            }
            return new TrackSpline(environment, layout, reverse, loop);
        }
    }
}
#endif
