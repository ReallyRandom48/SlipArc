#if UNITY_6000_0_OR_NEWER
using UnityEngine;
namespace Slip
{
    [CreateAssetMenu(menuName = "Slip Arc/Rules")]
    public sealed class RaceRules : ScriptableObject
    {
        [Range(1, Game.MaxLaps)] public int laps = 3;
        [Range(2, 16)] public int grid = 8;
        [Range(0, 2)] public int difficulty = 1;
        public ShipDefinition[] teams;
        public TrackDefinition[] circuits;
        public ItemDefinition items;
        public GameObject[] prefabs;
        public Material paint;
        public UnityEngine.Audio.AudioMixerGroup output;
    }
}
#endif
