#if UNITY_6000_0_OR_NEWER
using UnityEngine;
namespace Slip
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class SoundBus : MonoBehaviour
    {
        public Synth synth = new Synth();
        int sampleRate;
        void Awake()
        {
            sampleRate = AudioSettings.outputSampleRate;
        }
        public void StartBus(Game game, RaceRules rules)
        {
            game.soundtrack = synth.musicPlayer = new MusicManager(System.IO.Path.Combine(Application.streamingAssetsPath, "Music"));
            game.bank = synth.bank;
            game.bank.Load(System.IO.Path.Combine(Application.streamingAssetsPath,"Weapons"));
            game.audio = synth.Cue;
            var audio = GetComponent<AudioSource>();
            audio.outputAudioMixerGroup = rules.output;
            audio.loop = true;
            audio.spatialBlend = 0;
            audio.clip = AudioClip.Create("Slip Arc synth", sampleRate, 1, sampleRate, false);
            audio.Play();
        }
        void OnDestroy() => synth.musicPlayer?.Dispose();
        void OnAudioFilterRead(float[] data, int channels)
        {
            if (sampleRate > 0)
                synth.Mix(data, channels, sampleRate);
        }
    }
}
#endif
