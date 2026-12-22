using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Pemutar BGM global (bootstrap otomatis, DontDestroyOnLoad) dengan crossfade antar track.
/// Track diambil dari Resources/Music. Main menu -> Main_Menu, scene gameplay -> Prologue
/// selama sesi prolog atau Blooming selain itu; GameManager mengganti ke Blooming saat prolog selesai.
/// Volume mengikuti PlayerPrefs "Config_BGM" (slider BGM di Config).
///
/// Intro opsional: jika ada clip "Resources/Music/&lt;track&gt;_Intro", clip itu diputar sekali,
/// lalu clip "&lt;track&gt;" (loop) dijadwalkan tepat setelahnya dengan PlayScheduled (presisi sampel).
/// Konvensi: clip _Intro berisi intro + ekor reverb sepanjang INTRO_TAIL_SECONDS; loop mulai
/// di (panjang clip - ekor), sehingga ekor intro tetap berbunyi di bawah awal loop.
/// Tanpa clip _Intro, perilaku sama seperti sebelumnya (seluruh clip di-loop).
/// </summary>
public class MusicPlayer : MonoBehaviour
{
    public const string TRACK_MAIN_MENU = "Main_Menu";
    public const string TRACK_PROLOGUE = "Prologue";
    public const string TRACK_GAMEPLAY = "Blooming";

    private const string MAIN_MENU_SCENE = "MainMenuScene";
    private const string INTRO_SUFFIX = "_Intro";
    private const float CROSSFADE_DURATION = 1.5f;
    private const double INTRO_TAIL_SECONDS = 3.0;
    private const double SCHEDULE_LEAD_SECONDS = 0.1;

    private static MusicPlayer _instance;

    /// <summary>Satu "jalur" musik: sumber intro (sekali) dan sumber loop.</summary>
    private class Slot
    {
        public AudioSource intro, body;
        public float Volume => body.volume;
        public void SetVolume(float v) { intro.volume = v; body.volume = v; }
        public void Stop()
        {
            intro.Stop(); body.Stop();
            intro.clip = null; body.clip = null;
        }
    }

    private Slot _active, _idle;
    private string _currentTrack;
    private float _volume;
    private Coroutine _fade;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        GameObject go = new GameObject("MusicPlayer");
        DontDestroyOnLoad(go);
        _instance = go.AddComponent<MusicPlayer>();
    }

    void Awake()
    {
        _volume = PlayerPrefs.GetFloat("Config_BGM", 0.8f);
        _active = CreateSlot();
        _idle = CreateSlot();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private Slot CreateSlot()
    {
        return new Slot { intro = CreateSource(false), body = CreateSource(true) };
    }

    private AudioSource CreateSource(bool loop)
    {
        AudioSource src = gameObject.AddComponent<AudioSource>();
        src.loop = loop;
        src.playOnAwake = false;
        src.volume = 0f;
        return src;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == MAIN_MENU_SCENE) Play(TRACK_MAIN_MENU);
        else Play(PlayerPrefs.GetInt("IsNewGamePrologue", 0) == 1 ? TRACK_PROLOGUE : TRACK_GAMEPLAY);
    }

    /// <summary>Crossfade ke track baru; tidak melakukan apa-apa jika track tersebut sudah diputar.</summary>
    public static void Play(string trackName)
    {
        if (_instance == null || _instance._currentTrack == trackName) return;

        AudioClip clip = Resources.Load<AudioClip>("Music/" + trackName);
        if (clip == null)
        {
            Debug.LogWarning($"<color=yellow>[MusicPlayer]</color> Track 'Resources/Music/{trackName}' tidak ditemukan.");
            return;
        }
        AudioClip intro = Resources.Load<AudioClip>("Music/" + trackName + INTRO_SUFFIX); // opsional

        _instance._currentTrack = trackName;
        _instance.CrossfadeTo(clip, intro);
    }

    public static void SetVolume(float volume)
    {
        if (_instance == null) return;
        _instance._volume = volume;
        if (_instance._fade == null) _instance._active.SetVolume(volume);
    }

    private void CrossfadeTo(AudioClip body, AudioClip intro)
    {
        // Tukar jalur: track lama memudar di _idle, track baru naik di _active
        (_active, _idle) = (_idle, _active);
        _active.Stop();
        _active.SetVolume(0f);
        _active.body.clip = body;

        double introLength = intro != null
            ? (double)intro.samples / intro.frequency - INTRO_TAIL_SECONDS
            : 0.0;

        if (intro != null && introLength > 0.0)
        {
            intro.LoadAudioData();
            body.LoadAudioData();
            _active.intro.clip = intro;
            double start = AudioSettings.dspTime + SCHEDULE_LEAD_SECONDS;
            _active.intro.PlayScheduled(start);
            _active.body.PlayScheduled(start + introLength);
        }
        else
        {
            if (intro != null)
                Debug.LogWarning($"<color=yellow>[MusicPlayer]</color> Clip intro '{intro.name}' lebih pendek dari ekor {INTRO_TAIL_SECONDS} dtk; intro dilewati.");
            _active.body.Play();
        }

        if (_fade != null) StopCoroutine(_fade);
        _fade = StartCoroutine(CrossfadeRoutine());
    }

    private IEnumerator CrossfadeRoutine()
    {
        float startIdle = _idle.Volume;
        for (float t = 0f; t < CROSSFADE_DURATION; t += Time.unscaledDeltaTime)
        {
            float k = t / CROSSFADE_DURATION;
            _active.SetVolume(Mathf.Lerp(0f, _volume, k));
            _idle.SetVolume(Mathf.Lerp(startIdle, 0f, k));
            yield return null;
        }
        _active.SetVolume(_volume);
        _idle.SetVolume(0f);
        _idle.Stop();
        _fade = null;
    }
}
