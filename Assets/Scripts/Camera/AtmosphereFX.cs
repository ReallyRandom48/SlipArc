#if UNITY_6000_0_OR_NEWER && ENABLE_INPUT_SYSTEM
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
namespace Slip
{
    public sealed class AtmosphereFX : MonoBehaviour
    {
        Volume volume;
        Bloom bloom;
        ColorAdjustments color;
        UniversalAdditionalCameraData lens;
        public void Prepare(Camera eye)
        {
            lens = eye.GetUniversalAdditionalCameraData();
            eye.allowHDR = true;
            volume = gameObject.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 4;
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            volume.sharedProfile = profile;
            bloom = profile.Add<Bloom>(true);
            bloom.threshold.Override(1.05f);
            color = profile.Add<ColorAdjustments>(true);
        }
        public void Apply(Game g)
        {
            lens.renderPostProcessing = g.high;
            volume.enabled = g.high;
            if (!g.high)
                return;
            float level = g.survival && g.page == Page.Race ? Mathf.Clamp01(g.zone * .06f) : 0;
            bloom.intensity.Override(.16f + level * .25f + (g.ship.boost > 0 ? .25f : 0));
            color.saturation.Override(6 + level * 24);
            color.hueShift.Override(level * Mathf.Sin(g.clock * .27f) * 45);
        }
        void OnDestroy()
        {
            if (volume && volume.sharedProfile)
                Destroy(volume.sharedProfile);
        }
    }
}
#endif
