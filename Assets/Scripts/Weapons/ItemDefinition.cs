#if UNITY_6000_0_OR_NEWER
using UnityEngine;
namespace Slip
{
    [CreateAssetMenu(menuName = "Slip Arc/Pickups")]
    public sealed class ItemDefinition : ScriptableObject
    {
        public ItemSpec[] entries = ItemSpec.Defaults();
    }
}
#endif
