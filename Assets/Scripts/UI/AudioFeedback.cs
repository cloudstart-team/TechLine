using UnityEngine;

namespace TechLine.UI
{
    public sealed class AudioFeedback : MonoBehaviour
    {
        public static AudioFeedback Instance { get; private set; }

        private AudioSource _source;
        private AudioClip _placeClip;
        private AudioClip _removeClip;
        private AudioClip _researchClip;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (FindAnyObjectByType<AudioFeedback>() != null)
                return;

            GameObject host = new GameObject("TechLine Audio Feedback");
            DontDestroyOnLoad(host);
            host.AddComponent<AudioFeedback>();
        }

        private void Awake()
        {
            Instance = this;
            _source = gameObject.AddComponent<AudioSource>();
            _source.playOnAwake = false;
            _placeClip = CreateTone("place", 520f, 0.08f);
            _removeClip = CreateTone("remove", 220f, 0.10f);
            _researchClip = CreateTone("research", 780f, 0.18f);
        }

        public void PlayPlace()
        {
            Play(_placeClip);
        }

        public void PlayRemove()
        {
            Play(_removeClip);
        }

        public void PlayResearch()
        {
            Play(_researchClip);
        }

        private void Play(AudioClip clip)
        {
            if (_source != null && clip != null)
                _source.PlayOneShot(clip);
        }

        private static AudioClip CreateTone(string name, float frequency, float duration)
        {
            const int sampleRate = 44100;
            int sampleCount = Mathf.Max(1, (int)(sampleRate * duration));
            float[] samples = new float[sampleCount];
            for (int i = 0; i < sampleCount; i++)
            {
                float envelope = 1f - i / (float)sampleCount;
                samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * i / sampleRate) * envelope * 0.15f;
            }

            AudioClip clip = AudioClip.Create(name, sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }
    }
}
