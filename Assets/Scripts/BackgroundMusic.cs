using UnityEngine;

public static class BackgroundMusic
{
    private const string ObjectName = "Background Music";
    // "Calm Loop" by wipics, released as CC0:
    // https://opengameart.org/content/calm-loop

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void StartMusic()
    {
        if (GameObject.Find(ObjectName) != null)
        {
            return;
        }

        AudioClip music = Resources.Load<AudioClip>("Audio/CalmLoop");
        if (music == null)
        {
            Debug.LogWarning("Background music could not be loaded.");
            return;
        }

        GameObject musicObject = new GameObject(ObjectName);
        Object.DontDestroyOnLoad(musicObject);

        AudioSource source = musicObject.AddComponent<AudioSource>();
        source.clip = music;
        source.loop = true;
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.volume = 0.18f;
        source.Play();
    }
}
