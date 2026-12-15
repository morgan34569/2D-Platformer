// Developed with AI assistance (OpenAI Codex).
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;
public static class StageMusicChecks
{
    [MenuItem("Tools/Stages/Check Stage Background Music %#F1")]
    private static void Begin()
    {
        if(EditorApplication.isPlaying)return;
        EditorSceneManager.SaveOpenScenes();EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        EditorApplication.playModeStateChanged+=Ready;EditorApplication.isPlaying=true;
    }
    private static void Ready(PlayModeStateChange state)
    {
        if(state!=PlayModeStateChange.EnteredPlayMode)return;EditorApplication.playModeStateChanged-=Ready;
        int step=0;double due=EditorApplication.timeSinceStartup+1;var report=new StringBuilder();
        EditorApplication.CallbackFunction tick=null;tick=()=>{
            if(!EditorApplication.isPlaying){EditorApplication.update-=tick;return;}
            if(EditorApplication.timeSinceStartup<due)return;
            var config=Resources.Load<GameAudioConfig>("GameAudioConfig");
            var sources=Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
            var music=sources.FirstOrDefault(x=>x.loop);
            var player=Object.FindAnyObjectByType<PlayerMovement>();if(player!=null){player.enabled=false;player.GetComponent<Rigidbody2D>().simulated=false;player.GetComponent<PlayerRespawn>().enabled=false;}
            var flow=Object.FindAnyObjectByType<GameFlowManager>();
            if(step==0)
            {
                report.AppendLine("Stage1 music loops at reduced 2D volume: "+(music!=null&&music.isPlaying&&music.clip==config.stageMusic&&music.loop&&music.spatialBlend==0&&Mathf.Approximately(music.volume,.22f)));
                flow.CompleteLevel();report.AppendLine("Clear stops music and preserves effect cue: "+(!music.isPlaying&&sources.Any(x=>x.isPlaying&&x.clip==config.levelClear)));
                flow.NextStage();step++;due=EditorApplication.timeSinceStartup+1;
            }
            else if(step==1)
            {
                report.AppendLine("Stage2 music plays with one persistent music source: "+(SceneManager.GetActiveScene().name=="Stage2"&&music.isPlaying&&music.clip==config.stageMusic&&sources.Count(x=>x.loop)==1));
                flow.GameOver();report.AppendLine("Game Over stops music: "+(!music.isPlaying));
                flow.RestartLevel();step++;due=EditorApplication.timeSinceStartup+1;
            }
            else if(step==2)
            {
                report.AppendLine("Retry restarts Stage1 music: "+(SceneManager.GetActiveScene().name=="SampleScene"&&music.isPlaying));
                SceneManager.LoadScene("BossStage");step++;due=EditorApplication.timeSinceStartup+1;
            }
            else
            {
                report.AppendLine("Boss stage switches to its own looping track: "+(SceneManager.GetActiveScene().name=="BossStage"&&music.isPlaying&&music.loop&&music.clip==config.bossMusic&&music.clip!=config.stageMusic));
                flow.CompleteLevel();report.AppendLine("Boss clear stops music and plays victory cue: "+(!music.isPlaying&&sources.Any(x=>x.isPlaying&&x.clip==config.levelClear)));
                System.IO.File.WriteAllText("Assets/StageMusicCheckReport.txt",report.ToString());Debug.Log(report.ToString());
                EditorApplication.update-=tick;EditorApplication.isPlaying=false;
            }
        };EditorApplication.update+=tick;
    }
}
