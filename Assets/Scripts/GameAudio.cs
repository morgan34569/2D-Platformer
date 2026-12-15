// Developed with AI assistance (OpenAI Codex).
using UnityEngine;
using UnityEngine.SceneManagement;
// A persistent 2D effects pool keeps result sounds audible through scene changes and timeScale=0.
public class GameAudio : MonoBehaviour
{
    private static GameAudio instance;
    private GameAudioConfig config;
    private AudioSource[] voices;
    private int nextVoice;
    private AudioSource music;
    public static GameSound LastSound { get; private set; }
    public static int PlayCount { get; private set; }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() { instance = null; PlayCount = 0; }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Boot()
    {
        if (instance != null) return;
        var obj = new GameObject("Game Audio");
        instance = obj.AddComponent<GameAudio>();
        DontDestroyOnLoad(obj);
        instance.config = Resources.Load<GameAudioConfig>("GameAudioConfig");
        instance.music = obj.AddComponent<AudioSource>();
        instance.music.playOnAwake = false;
        instance.music.loop = true;
        instance.music.spatialBlend = 0f;
        instance.music.priority = 128;
        SceneManager.sceneLoaded += instance.OnSceneLoaded;
        instance.voices = new AudioSource[8];
        for (int i = 0; i < instance.voices.Length; i++)
        {
            var voice = obj.AddComponent<AudioSource>();
            voice.playOnAwake = false; voice.loop = false; voice.spatialBlend = 0;
            voice.ignoreListenerPause = true; instance.voices[i] = voice;
        }
    }
    // Exploration and boss stages select separate looping tracks; result cues stop either track.
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (music == null || config == null) return;
        bool exploration = scene.name == "SampleScene" || scene.name == "Stage2";
        AudioClip track = scene.name == "BossStage" ? config.bossMusic : exploration ? config.stageMusic : null;
        if (track == null)
        {
            music.Stop();
            return;
        }
        music.volume = config.musicVolume;
        if (music.clip != track) { music.Stop(); music.clip = track; }
        if (!music.isPlaying) music.Play();
    }
    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (instance == this) instance = null;
    }
    public static void Play(GameSound sound)
    {
        if (instance == null) Boot();
        if (instance.config == null) return;
        if (sound == GameSound.GameOver || sound == GameSound.LevelClear) instance.music.Stop();
        var clip = instance.config.Clip(sound);
        if (clip == null) return;
        var source = instance.voices[instance.nextVoice++ % instance.voices.Length];
        source.Stop(); source.clip = clip;
        source.volume = sound == GameSound.Coin ? .45f : sound == GameSound.Shot ? .3f : .55f;
        source.Play(); LastSound = sound; PlayCount++;
    }
}
