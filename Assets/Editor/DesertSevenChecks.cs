using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
public static class DesertSevenChecks
{
 [MenuItem("Tools/Stages/Test Desert Seven _F12")]
 static void Start(){if(EditorApplication.isPlaying)return;EditorApplication.playModeStateChanged+=Ready;EditorApplication.isPlaying=true;}
 static void Ready(PlayModeStateChange s){if(s!=PlayModeStateChange.EnteredPlayMode)return;EditorApplication.playModeStateChanged-=Ready;EditorApplication.delayCall+=Run;}
 static void Run(){if(SceneManager.GetActiveScene().name!="Stage2")return;
 var player=Object.FindAnyObjectByType<PlayerMovement>();var body=player.GetComponent<Rigidbody2D>();var gate=Object.FindAnyObjectByType<RuinsGate>();var keys=Object.FindObjectsByType<RuinsKey>(FindObjectsSortMode.None);
 bool layout=keys.Length==3&&Object.FindObjectsByType<MovingPlatform>(FindObjectsSortMode.None).Length>=10&&Object.FindObjectsByType<Checkpoint>(FindObjectsSortMode.None).Length==5;
 foreach(var e in Object.FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None)){foreach(var c in e.GetComponents<Collider2D>())c.enabled=false;var g=e.GetComponent<GhostAI>();if(g!=null)g.enabled=false;var b=e.GetComponent<Rigidbody2D>();if(b!=null)b.simulated=false;}
 foreach(var t in Object.FindObjectsByType<RuinsFallingTrap>(FindObjectsSortMode.None))t.enabled=false;
 double start=EditorApplication.timeSinceStartup;int step=0;bool locked=false,partial=false,checkpoint=false;
 var points=System.Array.ConvertAll(keys,k=>(Vector2)k.transform.position);Vector2 exit=gate.transform.position;body.position=exit;body.linearVelocity=Vector2.zero;
 EditorApplication.CallbackFunction tick=null;tick=()=>{
 if(!EditorApplication.isPlaying){EditorApplication.update-=tick;return;}double t=EditorApplication.timeSinceStartup-start;
 if(step==0&&t>0.4){locked=SceneManager.GetActiveScene().name=="Stage2";body.position=new Vector2(150,5.5f);body.linearVelocity=Vector2.zero;step++;}
 if(step==1&&t>0.9){body.position=new Vector2(152,5.5f);player.GetComponent<PlayerRespawn>().Respawn();checkpoint=Mathf.Abs(body.position.x-150)<0.1f;step++;}
 if(step==2&&t>1.4){body.position=points[0];body.linearVelocity=Vector2.zero;step++;}
 if(step==3&&t>1.9){body.position=exit;body.linearVelocity=Vector2.zero;step++;}
 if(step==4&&t>2.4){partial=SceneManager.GetActiveScene().name=="Stage2";body.position=points[1];body.linearVelocity=Vector2.zero;step++;}
 if(step==5&&t>2.9){body.position=points[2];body.linearVelocity=Vector2.zero;step++;}
 if(step==6&&t>3.4){body.position=exit;body.linearVelocity=Vector2.zero;step++;}
 if(step==7&&t>4.2){string report=$"Complex layout: {layout}\nGate locked without keys: {locked}\nOne key insufficient: {partial}\nFinal checkpoint respawn: {checkpoint}\nThree keys unlock BossStage: {SceneManager.GetActiveScene().name=="BossStage"}\n";System.IO.File.WriteAllText(System.IO.Path.Combine(Application.dataPath,"DesertSevenCheckReport.txt"),report);Debug.Log(report);EditorApplication.update-=tick;}
 };EditorApplication.update+=tick;}
}
