using UnityEngine;
using UnityEditor;
using Object=UnityEngine.Object;
public static class PortalFeedbackChecks
{
 [MenuItem("Tools/Stages/Test Locked Portal Feedback %#F9")]
 static void Start(){if(EditorApplication.isPlaying)return;EditorApplication.playModeStateChanged+=Ready;EditorApplication.isPlaying=true;}
 static void Ready(PlayModeStateChange s){if(s!=PlayModeStateChange.EnteredPlayMode)return;EditorApplication.playModeStateChanged-=Ready;EditorApplication.delayCall+=Run;}
 static void Run(){var gate=Object.FindAnyObjectByType<RuinsGate>();if(gate==null||gate.gameObject.scene.name!="Stage2"){Debug.LogError("Open Stage2 before checking portal feedback");EditorApplication.isPlaying=false;return;}
 var sr=gate.GetComponent<SpriteRenderer>();Color original=sr.color;var player=Object.FindAnyObjectByType<PlayerMovement>();player.enabled=false;var body=player.GetComponent<Rigidbody2D>();body.gravityScale=0;body.linearVelocity=Vector2.zero;
 var background=GameObject.Find("Backgrounds_0").GetComponent<SpriteRenderer>();Color bgColor=background.color;
 body.position=gate.transform.position;Physics2D.SyncTransforms();double start=EditorApplication.timeSinceStartup;int step=0;bool red=false,blocked=false,partial=false;
 EditorApplication.CallbackFunction tick=null;tick=()=>{if(!EditorApplication.isPlaying){EditorApplication.update-=tick;return;}double t=EditorApplication.timeSinceStartup-start;
 if(step==0&&t>.4){red=sr.sharedMaterial.GetFloat("_Locked")>.9f;blocked=UnityEngine.SceneManagement.SceneManager.GetActiveScene().name=="Stage2";body.position=new Vector2(-20,20);gate.Unlock();partial=sr.sharedMaterial.GetFloat("_Locked")>.9f;step++;}
 if(step==1&&t>.8){gate.Unlock();gate.Unlock();bool restored=sr.sharedMaterial.GetFloat("_Locked")<.1f&&sr.color==original;bool other=background.color==bgColor;
 string report=$"Insufficient keys portal red: {red}\nLocked entry blocked: {blocked}\nPartial collection still red: {partial}\nAll keys restore normal: {restored}\nBackground unchanged: {other}\n";System.IO.File.WriteAllText("Assets/PortalFeedbackCheckReport.txt",report);Debug.Log(report);EditorApplication.update-=tick;EditorApplication.isPlaying=false;}
 };EditorApplication.update+=tick;}
}
