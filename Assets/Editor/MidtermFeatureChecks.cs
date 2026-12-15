using TMPro;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object=UnityEngine.Object;
// AI-assisted integration checks against actual prefabs and Unity physics.
public static class MidtermFeatureChecks
{
 [MenuItem("Tools/Stages/Test Midterm Stage2 Features %#F6")]
 static void Start(){if(EditorApplication.isPlaying)return;EditorSceneManager.SaveOpenScenes();EditorSceneManager.OpenScene("Assets/Scenes/Stage2.unity");EditorApplication.playModeStateChanged+=Ready;EditorApplication.isPlaying=true;}
 static void Ready(PlayModeStateChange s){if(s!=PlayModeStateChange.EnteredPlayMode)return;EditorApplication.playModeStateChanged-=Ready;EditorApplication.delayCall+=Run;}
 static void Run()
 {
  var player=Object.FindAnyObjectByType<PlayerMovement>();player.enabled=false;var rb=player.GetComponent<Rigidbody2D>();rb.gravityScale=0;var collider=player.GetComponent<Collider2D>();collider.enabled=false;
  var flow=Object.FindAnyObjectByType<GameFlowManager>();var bee=Object.FindObjectsByType<BeeDiveAI>(FindObjectsSortMode.None).First();Vector2 home=bee.HomePosition;rb.position=home+Vector2.down*3;rb.linearVelocity=Vector2.zero;
  bool noGhost=Object.FindObjectsByType<GhostAI>(FindObjectsSortMode.None).Length==0;bool timer=new SerializedObject(flow).FindProperty("timeLimit").floatValue==180;
  bool dive=false,returns=false,back=false,coins=false,scoreOnly=false,animation=false,checkpoint=false;float minY=home.y;
  int step=0;double start=EditorApplication.timeSinceStartup;Checkpoint flag=null;SpriteRenderer visual=null;Vector3 flagStart=Vector3.zero;
  EditorApplication.CallbackFunction tick=null;tick=()=>{
   if(!EditorApplication.isPlaying){EditorApplication.update-=tick;return;}double t=EditorApplication.timeSinceStartup-start;
   if(step==0){dive|=bee.State==BeeDiveAI.FlightState.Dive;returns|=bee.State==BeeDiveAI.FlightState.Return;minY=Mathf.Min(minY,bee.transform.position.y);if(returns){rb.position=home+Vector2.left*20;back|=bee.State==BeeDiveAI.FlightState.Patrol&&Vector2.Distance(bee.transform.position,home)<.4f;}}
   if(step==0&&t>6){collider.enabled=true;rb.position=new Vector2(300,30);rb.linearVelocity=Vector2.zero;var coin=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin.prefab"),new Vector3(300,30,0),Quaternion.identity);step++;}
   if(step==1&&t>6.5){var text=Object.FindObjectsByType<TMP_Text>(FindObjectsSortMode.None).First(x=>x.name=="CoinCountText");coins=flow.Coins==1&&text.text=="× 01";flow.AddScore(200);scoreOnly=flow.Coins==1;
    var o=new GameObject("Check activation flag");o.transform.position=new Vector3(305,30,0);visual=o.AddComponent<SpriteRenderer>();visual.sprite=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/RuinsKeyIcon.asset");o.AddComponent<BoxCollider2D>().isTrigger=true;flag=o.AddComponent<Checkpoint>();flagStart=o.transform.localPosition;rb.position=new Vector2(305,30);rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();step++;}
   if(step==2&&t>6.8){checkpoint=flag.IsActivated;animation=Vector3.Distance(visual.transform.localPosition,flagStart)>.01f;rb.position=new Vector2(307,30);player.GetComponent<PlayerRespawn>().Respawn();checkpoint&=Vector2.Distance(rb.position,new Vector2(305,30))<.1f;step++;}
   if(step==3&&t>7.5){string report=$"Stage2 ghosts replaced: {noGhost}\nBee dives from X-range: {dive&&minY<home.y-1}\nBee returns to patrol home: {returns&&back}\n180-second timer: {timer}\nCoin pickup updates count HUD: {coins}\nBonus score does not add coins: {scoreOnly}\nCheckpoint animation visible: {animation}\nCheckpoint stores respawn position: {checkpoint}\n";System.IO.File.WriteAllText("Assets/MidtermFeatureCheckReport.txt",report);Debug.Log(report);EditorApplication.update-=tick;EditorApplication.isPlaying=false;}
  };EditorApplication.update+=tick;
 }
 [MenuItem("Tools/Stages/Test Boss Ten Hits %#F5")]
 static void BossStart(){if(EditorApplication.isPlaying)return;EditorSceneManager.SaveOpenScenes();EditorSceneManager.OpenScene("Assets/Scenes/BossStage.unity");EditorApplication.playModeStateChanged+=BossReady;EditorApplication.isPlaying=true;}
 static void BossReady(PlayModeStateChange s){if(s!=PlayModeStateChange.EnteredPlayMode)return;EditorApplication.playModeStateChanged-=BossReady;EditorApplication.delayCall+=BossRun;}
 static void BossRun()
 {
  var boss=Object.FindObjectsByType<BossController>(FindObjectsInactive.Include,FindObjectsSortMode.None).First();boss.gameObject.SetActive(true);boss.StopAllCoroutines();boss.enabled=false;var rb=boss.GetComponent<Rigidbody2D>();rb.simulated=false;
  var phase=typeof(BossController).GetField("phase",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);phase.SetValue(boss,System.Enum.Parse(phase.FieldType,"Recovery"));
  var health=typeof(BossController).GetField("health",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);health.SetValue(boss,10f);
  var player=Object.FindAnyObjectByType<PlayerMovement>();player.GetComponent<Collider2D>().enabled=false;player.GetComponent<Rigidbody2D>().simulated=false;
  int hits=0;bool before10=true,mixed=true;double next=EditorApplication.timeSinceStartup+.2;
  EditorApplication.CallbackFunction tick=null;tick=()=>{if(!EditorApplication.isPlaying){EditorApplication.update-=tick;return;}if(EditorApplication.timeSinceStartup<next)return;
   if(hits<10){float before=boss.CurrentHealth;if(hits%2==0){var fire=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Fireball.prefab"),boss.transform.position,Quaternion.identity);fire.SendMessage("OnTriggerEnter2D",boss.GetComponent<Collider2D>());}else mixed&=boss.TryStomp();hits++;mixed&=Mathf.Abs(boss.CurrentHealth-(before-1))<.01f;if(hits<10)before10&=!boss.IsDefeated;next=EditorApplication.timeSinceStartup+.65;return;}
   string report=$"First nine mixed attacks survive: {before10}\nFireball and stomp each remove one hit: {mixed}\nTenth attack defeats boss: {boss.IsDefeated&&boss.CurrentHealth==0}\n";System.IO.File.WriteAllText("Assets/BossTenHitsCheckReport.txt",report);Debug.Log(report);EditorApplication.update-=tick;EditorApplication.isPlaying=false;
  };EditorApplication.update+=tick;
 }
}
