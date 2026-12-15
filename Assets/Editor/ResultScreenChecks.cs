// Developed with AI assistance (OpenAI Codex).
using System.Linq;
using System.Reflection;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;
public static class ResultScreenChecks
{
    [MenuItem("Tools/Stages/Preview Game Over Screen")]
    private static void PreviewOver()
    {
        if(EditorApplication.isPlaying){Object.FindAnyObjectByType<GameFlowManager>().GameOver();return;}
        EditorApplication.playModeStateChanged+=PreviewReady;EditorApplication.isPlaying=true;
    }
    private static void PreviewReady(PlayModeStateChange state)
    {
        if(state!=PlayModeStateChange.EnteredPlayMode)return;
        EditorApplication.playModeStateChanged-=PreviewReady;
        EditorApplication.delayCall+=()=>Object.FindAnyObjectByType<GameFlowManager>().GameOver();
    }
    [MenuItem("Tools/Stages/Test Rated Results And Retry")]
    private static void Begin()
    {
        if(EditorApplication.isPlaying)return;
        EditorSceneManager.SaveOpenScenes();EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        EditorApplication.playModeStateChanged+=Ready;EditorApplication.isPlaying=true;
    }
    private static void Ready(PlayModeStateChange state)
    {
        if(state!=PlayModeStateChange.EnteredPlayMode)return;
        EditorApplication.playModeStateChanged-=Ready;
        double due=EditorApplication.timeSinceStartup+.6;int step=0,savedScore=0,savedCoins=0,savedLives=0;
        var report=new StringBuilder();EditorApplication.CallbackFunction tick=null;
        void Check(string name,bool value){report.AppendLine(name+": "+value);System.IO.File.WriteAllText("Assets/ResultScreenCheckReport.txt",report.ToString());}
        tick=()=>{
            if(!EditorApplication.isPlaying){EditorApplication.update-=tick;return;}
            if(EditorApplication.timeSinceStartup<due)return;
            try
            {
                var flow=Object.FindAnyObjectByType<GameFlowManager>();
                if(step==0)
                {
                    FreezePlayer();var data=new SerializedObject(flow);
                    int one=data.FindProperty("oneStarScore").intValue,two=data.FindProperty("twoStarScore").intValue,three=data.FindProperty("threeStarScore").intValue;
                    Check("Star boundaries 0,1,2,3",flow.StarsForScore(one-1)==0&&flow.StarsForScore(one)==1&&flow.StarsForScore(two-1)==1&&flow.StarsForScore(two)==2&&flow.StarsForScore(three-1)==2&&flow.StarsForScore(three)==3);
                    flow.CollectCoin(100);flow.CollectCoin(100);flow.AddScore(two-flow.StageScore);flow.TryLoseLife();
                    savedScore=flow.Score;savedCoins=flow.Coins;savedLives=flow.Lives;
                    int sounds=GameAudio.PlayCount;flow.CompleteLevel();flow.CompleteLevel();
                    Check("One clear sound for duplicate goal contacts",GameAudio.PlayCount==sounds+1);
                    Check("Clear shows two stars and pauses",View(flow,true).DisplayedStars==2&&View(flow,true).gameObject.activeInHierarchy&&Time.timeScale==0);
                    step=1;due=EditorApplication.timeSinceStartup+9;
                }
                else if(step==1)
                {
                    Check("Clear waits for Next Stage",SceneManager.GetActiveScene().name=="SampleScene"&&flow.Score==savedScore&&Time.timeScale==0);
                    flow.AddScore(500);Check("Score freezes on results",flow.Score==savedScore);
                    View(flow,true).ActionButton.onClick.Invoke();step=2;due=EditorApplication.timeSinceStartup+.7;
                }
                else if(step==2)
                {
                    FreezePlayer();int startScore=(int)typeof(GameFlowManager).GetField("stageStartScore",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(flow);
                    Check("Next loads Stage2 and preserves progress",SceneManager.GetActiveScene().name=="Stage2"&&startScore==savedScore&&flow.Coins>=savedCoins&&flow.Score==savedScore+100*(flow.Coins-savedCoins)&&flow.Lives==savedLives&&Time.timeScale==1);
                    Check("New stage rating excludes carried score",flow.StageScore==100*(flow.Coins-savedCoins)&&flow.EarnedStars==0);
                    int three=new SerializedObject(flow).FindProperty("threeStarScore").intValue;flow.AddScore(three);flow.CompleteLevel();
                    Check("Stage2 awards three stars",View(flow,true).DisplayedStars==3);
                    step=3;due=EditorApplication.timeSinceStartup+2;
                }
                else if(step==3)
                {View(flow,true).ActionButton.onClick.Invoke();step=4;due=EditorApplication.timeSinceStartup+.7;}
                else if(step==4)
                {
                    FreezePlayer();Check("Next loads boss stage",SceneManager.GetActiveScene().name=="BossStage"&&Time.timeScale==1);
                    flow.AddScore(new SerializedObject(flow).FindProperty("threeStarScore").intValue);flow.CompleteLevel();
                    var view=View(flow,true);Check("Final clear uses Play Again",view.GetComponentsInChildren<TMP_Text>().Any(x=>x.text=="PLAY AGAIN")&&view.DisplayedStars==3);
                    step=5;due=EditorApplication.timeSinceStartup+3;
                }
                else if(step==5)
                {View(flow,true).ActionButton.onClick.Invoke();step=6;due=EditorApplication.timeSinceStartup+.7;}
                else if(step==6)
                {
                    FreezePlayer();Check("Play Again resets all progress",SceneManager.GetActiveScene().name=="SampleScene"&&flow.Score==0&&flow.Coins==0&&flow.Lives==3&&flow.StageScore==0);
                    flow.CollectCoin(100);flow.TryLoseLife();flow.TryLoseLife();flow.TryLoseLife();
                    Check("Final life shows Game Over",flow.Lives==0&&flow.IsGameEnded&&View(flow,false).gameObject.activeInHierarchy&&Time.timeScale==0);
                    step=7;due=EditorApplication.timeSinceStartup+18;
                }
                else if(step==7)
                {
                    Check("Game Over waits without automatic reset",flow.Lives==0&&flow.Score==100&&Time.timeScale==0);
                    View(flow,false).ActionButton.onClick.Invoke();step=8;due=EditorApplication.timeSinceStartup+.7;
                }
                else if(step==8)
                {
                    FreezePlayer();Check("Retry returns to initial state",SceneManager.GetActiveScene().name=="SampleScene"&&flow.Score==0&&flow.Coins==0&&flow.Lives==3&&Time.timeScale==1);
                    typeof(GameFlowManager).GetField("timeRemaining",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(flow,.001f);
                    step=9;due=EditorApplication.timeSinceStartup+.3;
                }
                else
                {
                    Check("Timer expiry also waits for Retry",flow.IsGameEnded&&View(flow,false).gameObject.activeInHierarchy&&Time.timeScale==0);
                    Debug.Log(report.ToString());EditorApplication.update-=tick;EditorApplication.isPlaying=false;
                }
            }
            catch(System.Exception e){Check("Exception",false);Debug.LogException(e);EditorApplication.update-=tick;EditorApplication.isPlaying=false;}
        };EditorApplication.update+=tick;
    }
    private static LevelResultView View(GameFlowManager flow,bool clear)=>(LevelResultView)new SerializedObject(flow).FindProperty(clear?"clearResultView":"gameOverResultView").objectReferenceValue;
    private static void FreezePlayer()
    {
        var player=Object.FindAnyObjectByType<PlayerMovement>();if(player==null)return;player.enabled=false;
        player.GetComponent<Rigidbody2D>().simulated=false;player.GetComponent<PlayerRespawn>().enabled=false;
    }
}
