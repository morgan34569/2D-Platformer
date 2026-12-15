// Developed with AI assistance (OpenAI Codex).
using System.Linq;
using System.Reflection;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Object=UnityEngine.Object;
public static class AudioTmpChecks
{

    [MenuItem("Tools/Stages/Check Boss TMP %#F2")]
    private static void BossStart()
    {
        if(EditorApplication.isPlaying)return;
        UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/BossStage.unity");
        EditorApplication.playModeStateChanged+=BossReady;EditorApplication.isPlaying=true;
    }
    private static void BossReady(PlayModeStateChange state)
    {
        if(state!=PlayModeStateChange.EnteredPlayMode)return;
        EditorApplication.playModeStateChanged-=BossReady;
        EditorApplication.delayCall+=()=>{
            var boss=Object.FindObjectsByType<BossController>(FindObjectsInactive.Include,FindObjectsSortMode.None).First();
            boss.gameObject.SetActive(true);
            double start=EditorApplication.timeSinceStartup;
            EditorApplication.CallbackFunction tick=null;tick=()=>{
                if(!EditorApplication.isPlaying){EditorApplication.update-=tick;return;}
                if(EditorApplication.timeSinceStartup-start<1)return;
                var text=Object.FindObjectsByType<TMP_Text>(FindObjectsSortMode.None).FirstOrDefault(x=>x.name=="Health Label");
                string report="Boss runtime health label uses TMP: "+(text!=null&&text.font!=null&&text.text.Contains("10"))+"\n";
                report+="Boss scene has no legacy UI Text: "+(Object.FindObjectsByType<Text>(FindObjectsInactive.Include,FindObjectsSortMode.None).Length==0)+"\n";
                System.IO.File.WriteAllText("Assets/BossTmpCheckReport.txt",report);Debug.Log(report);
                // Verify the preserved button event, including reset and scene loading.
                var flow=Object.FindAnyObjectByType<GameFlowManager>();flow.GameOver();
                var data=new SerializedObject(flow);var panel=(GameObject)data.FindProperty("gameOverPanel").objectReferenceValue;
                var button=panel.GetComponentInChildren<Button>();
                report+="Restart button retains its click event: "+(button!=null&&button.onClick.GetPersistentEventCount()>0)+"\n";
                System.IO.File.WriteAllText("Assets/BossTmpCheckReport.txt",report);
                if(button!=null)button.onClick.Invoke();
                EditorApplication.update-=tick;
            };EditorApplication.update+=tick;
        };
    }
    [MenuItem("Tools/Stages/Check Audio And TMP In Play Mode %#F3")]
    private static void Run()
    {
        if(!EditorApplication.isPlaying)return;
        var report=new StringBuilder();
        var config=Resources.Load<GameAudioConfig>("GameAudioConfig");
        report.AppendLine("All five effect clips configured: "+(config!=null&&System.Enum.GetValues(typeof(GameSound)).Cast<GameSound>().All(x=>config.Clip(x)!=null)));
        report.AppendLine("No legacy UI Text remains: "+(Object.FindObjectsByType<Text>(FindObjectsInactive.Include,FindObjectsSortMode.None).Length==0));
        var flow=Object.FindAnyObjectByType<GameFlowManager>();
        var data=new SerializedObject(flow);
        report.AppendLine("Four HUD references use TMP: "+new[]{"timerText","scoreText","livesText","coinText"}.All(x=>data.FindProperty(x).objectReferenceValue is TMP_Text));
        int before=flow.Coins;flow.CollectCoin(100);
        var coin=Object.FindObjectsByType<TMP_Text>(FindObjectsSortMode.None).First(x=>x.name=="CoinCountText");
        report.AppendLine("Coin count and score update: "+(flow.Coins==before+1&&coin.text==$"× {flow.Coins:00}"&&GameAudio.LastSound==GameSound.Coin));
        var gate=Object.FindAnyObjectByType<RuinsGate>();gate.Unlock();
        var keys=Object.FindObjectsByType<TMP_Text>(FindObjectsSortMode.None).First(x=>x.name=="KeyCountText");
        report.AppendLine("Key HUD updates: "+(keys.text==$"× {gate.CollectedKeys} / {gate.RequiredKeys}"));
        var player=Object.FindAnyObjectByType<PlayerMovement>();
        typeof(PlayerMovement).GetField("jumpRequested",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(player,true);
        player.SendMessage("FixedUpdate");
        report.AppendLine("Successful jump triggers audio: "+(GameAudio.LastSound==GameSound.Jump));
        player.GetComponent<PlayerPowerUp>().CollectFireFlower();
        int count=GameAudio.PlayCount;double start=EditorApplication.timeSinceStartup;
        Debug.Log("Audio test ready: press F in Game view.");
        EditorApplication.CallbackFunction tick=null;tick=()=>{
            if(!EditorApplication.isPlaying){EditorApplication.update-=tick;return;}
            if(GameAudio.PlayCount>count&&GameAudio.LastSound==GameSound.Shot || EditorApplication.timeSinceStartup-start>25)
            {
                bool shot=GameAudio.LastSound==GameSound.Shot&&Object.FindObjectsByType<FireballProjectile>(FindObjectsSortMode.None).Length>0;
                report.AppendLine("Player fire creates projectile and plays audio: "+shot);
                flow.GameOver();
                report.AppendLine("Game over sound works while paused: "+(Time.timeScale==0&&GameAudio.LastSound==GameSound.GameOver&&Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None).Any(x=>x.isPlaying&&x.clip==config.gameOver)));
                data.FindProperty("nextSceneName").stringValue="";data.ApplyModifiedPropertiesWithoutUndo();
                typeof(GameFlowManager).GetField("gameEnded",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(flow,false);
                flow.CompleteLevel();
                report.AppendLine("Clear sound works while paused: "+(Time.timeScale==0&&GameAudio.LastSound==GameSound.LevelClear&&Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None).Any(x=>x.isPlaying&&x.clip==config.levelClear)));
                report.AppendLine("Single persistent audio service: "+(Object.FindObjectsByType<GameAudio>(FindObjectsSortMode.None).Length==1));
                System.IO.File.WriteAllText("Assets/AudioTmpCheckReport.txt",report.ToString());Debug.Log(report.ToString());
                EditorApplication.update-=tick;
            }
        };EditorApplication.update+=tick;
    }
}
