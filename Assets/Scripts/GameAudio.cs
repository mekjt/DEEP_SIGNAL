using UnityEngine;

/// <summary>
/// Plays the procedural sound effects stored under Assets/Resources/Audio.
/// Created automatically before any scene loads so every gameplay script can call it.
/// </summary>
public class GameAudio : MonoBehaviour
{
    private const string VolumePrefKey = "deepsignal.volume";
    private const float DefaultVolume = 0.8f;
    private const string ClipFolder = "Audio/";

    private static GameAudio instance;
    private AudioSource source;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        if (instance != null) return;

        var go = new GameObject("DeepSignalAudio");
        instance = go.AddComponent<GameAudio>();
        DontDestroyOnLoad(go);
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 0f;
        ApplySavedVolume();
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    public static void ApplySavedVolume()
    {
        AudioListener.volume = Mathf.Clamp01(PlayerPrefs.GetFloat(VolumePrefKey, DefaultVolume));
    }

    public static void Play(string clipName, float volume = 1f, float pitch = 1f)
    {
        if (instance == null) Initialize();
        if (instance == null || instance.source == null || string.IsNullOrEmpty(clipName)) return;

        AudioClip clip = Resources.Load<AudioClip>(ClipFolder + clipName);
        if (!clip)
        {
            Debug.LogWarning("Audio clip not found: " + ClipFolder + clipName);
            return;
        }

        instance.source.pitch = Mathf.Clamp(pitch, 0.5f, 2f);
        instance.source.PlayOneShot(clip, Mathf.Clamp01(volume));
    }

    public static void PlayPortal() => Play("portal_teleport", 0.9f);
    public static void PlayLaserConnect() => Play("laser_connect", 0.95f);
    public static void PlayFailure() => Play("failure", 0.85f);
    public static void PlayDoorOpen() => Play("door_open", 0.9f);
    public static void PlayUiClick() => Play("ui_click", 0.7f);
    public static void PlayVictory() => Play("victory", 0.95f);
}
