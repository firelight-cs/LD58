using UnityEngine;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance; // Singleton

    [System.Serializable]
    public class Sound
    {
        public string name;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 1f;
        [Range(0.1f, 3f)] public float pitch = 1f;
        public bool loop = false;
    }

    public List<Sound> sounds = new List<Sound>();
    private Dictionary<string, AudioSource> soundSources = new Dictionary<string, AudioSource>();

    void Awake()
    {
        // Make sure there's only one AudioManager in the scene
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Create an AudioSource for each sound
        foreach (var s in sounds)
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.clip = s.clip;
            source.volume = s.volume;
            source.pitch = s.pitch;
            source.loop = s.loop;
            soundSources[s.name] = source;
        }
    }

    public void Play(string name, float pitchVariation = 0f)
    {
        if (soundSources.TryGetValue(name, out AudioSource source))
        {
            source.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
            source.Play();
        }
        else
        {
            Debug.LogWarning("Sound not found: " + name);
        }
    }

    public void Stop(string name)
    {
        if (soundSources.TryGetValue(name, out AudioSource source))
        {
            source.Stop();
        }
    }
}
