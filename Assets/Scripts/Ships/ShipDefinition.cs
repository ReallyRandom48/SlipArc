#if UNITY_6000_0_OR_NEWER
using UnityEngine;
namespace Slip
{
    [CreateAssetMenu(menuName = "Slip Arc/Team")]
    public sealed class ShipDefinition : ScriptableObject
    {
        public ShipStats stats = new ShipStats();
    }
}
#endif
