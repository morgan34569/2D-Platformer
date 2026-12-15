// Developed with AI assistance (OpenAI Codex).
using UnityEngine;
public enum GameSound { Jump, Coin, Shot, GameOver, LevelClear }
public class GameAudioConfig : ScriptableObject
{
    public AudioClip jump, coin, shot, gameOver, levelClear;
    public AudioClip stageMusic;
    public AudioClip bossMusic;
    [Range(0f, 1f)] public float musicVolume = .22f;
    public AudioClip Clip(GameSound sound) => sound switch
    {
        GameSound.Jump => jump, GameSound.Coin => coin, GameSound.Shot => shot,
        GameSound.GameOver => gameOver, _ => levelClear
    };
}
