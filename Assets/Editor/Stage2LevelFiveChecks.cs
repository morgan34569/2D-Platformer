using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
public static class Stage2LevelFiveChecks
{
 [MenuItem("Tools/Stages/Check Level Five Route _F1")]
 [MenuItem("Tools/Stages/Start Level Five Checks _F10")]
 static void StartChecks()
 {
  if(EditorApplication.isPlaying)return;
  EditorApplication.playModeStateChanged += OnPlay;
  EditorApplication.isPlaying=true;
 }
 static void OnPlay(PlayModeStateChange state)
 {
  if(state!=PlayModeStateChange.EnteredPlayMode)return;
  EditorApplication.playModeStateChanged-=OnPlay;
  EditorApplication.delayCall+=Run;
 }
 static void Run()
 {
  if(!EditorApplication.isPlaying||SceneManager.GetActiveScene().name!="Stage2")return;
  var player=Object.FindAnyObjectByType<PlayerMovement>();var rb=player.GetComponent<Rigidbody2D>();
  var gate=Object.FindAnyObjectByType<RuinsGate>();var key=Object.FindAnyObjectByType<RuinsKey>();
  bool layout=Object.FindObjectsByType<MovingPlatform>(FindObjectsSortMode.None).Length==4&&Object.FindObjectsByType<FallingPlatform>(FindObjectsSortMode.None).Length==5&&Object.FindObjectsByType<RuinsFallingTrap>(FindObjectsSortMode.None).Length==2;
  foreach(var enemy in Object.FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None)){foreach(var c in enemy.GetComponents<Collider2D>())c.enabled=false;var b=enemy.GetComponent<Rigidbody2D>();if(b!=null)b.simulated=false;}
  var keyPos=(Vector2)key.transform.position;var gatePos=(Vector2)gate.transform.position;
  double start=EditorApplication.timeSinceStartup;int step=0;bool locked=false,checkpoint=false;
  rb.position=gatePos;rb.linearVelocity=Vector2.zero;
  EditorApplication.CallbackFunction tick=null;
  tick=()=>{
   if(!EditorApplication.isPlaying){EditorApplication.update-=tick;return;}
   double elapsed=EditorApplication.timeSinceStartup-start;
   if(step==0&&elapsed>0.5){locked=SceneManager.GetActiveScene().name=="Stage2";rb.position=new Vector2(46,1);rb.linearVelocity=Vector2.zero;step++;}
   if(step==1&&elapsed>1.2){rb.position=new Vector2(48,1);player.GetComponent<PlayerRespawn>().Respawn();checkpoint=Mathf.Abs(rb.position.x-46)<0.1f;step++;}
   if(step==2&&elapsed>1.8){rb.position=keyPos;rb.linearVelocity=Vector2.zero;step++;}
   if(step==3&&elapsed>2.5){rb.position=gatePos;rb.linearVelocity=Vector2.zero;step++;}
   if(step==4&&elapsed>3.3){bool advanced=SceneManager.GetActiveScene().name=="BossStage";string report=$"Layout: {layout}\nGate locked without key: {locked}\nCheckpoint respawn: {checkpoint}\nKey unlock and BossStage transition: {advanced}\n";System.IO.File.WriteAllText(System.IO.Path.Combine(Application.dataPath,"Stage2LevelFiveCheckReport.txt"),report);Debug.Log(report);EditorApplication.update-=tick;}
  };EditorApplication.update+=tick;
 }
}

