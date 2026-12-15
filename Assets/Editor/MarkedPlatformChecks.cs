using System.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;
public static class MarkedPlatformChecks
{
 [MenuItem("Tools/Stages/Test Marked Platforms #F9")]
 static void Start(){if(EditorApplication.isPlaying)return;EditorApplication.playModeStateChanged+=Ready;EditorApplication.isPlaying=true;}
 static void Ready(PlayModeStateChange state){if(state!=PlayModeStateChange.EnteredPlayMode)return;EditorApplication.playModeStateChanged-=Ready;EditorApplication.delayCall+=Run;}
 static void Run()
 {
  var seesaws=Object.FindObjectsByType<SeesawPlatform>(FindObjectsSortMode.None);
  var disappearing=Object.FindObjectsByType<DisappearingPlatform>(FindObjectsSortMode.None);
  if(seesaws.Length!=14||disappearing.Length!=5){Debug.LogError("Unexpected marked platform counts");return;}
  var player=Object.FindAnyObjectByType<PlayerMovement>();player.enabled=false;
  var body=player.GetComponent<Rigidbody2D>();var playerCollider=player.GetComponent<Collider2D>();
  var beam=Object.Instantiate(seesaws.First(s=>s.name.Contains("Upper climb")),new Vector3(250,30,0),Quaternion.identity);
  var vanish=Object.Instantiate(disappearing.First(),new Vector3(260,30,0),Quaternion.identity);
  var beamCollider=beam.GetComponent<BoxCollider2D>();var vanishCollider=vanish.GetComponent<BoxCollider2D>();
  System.Action<float,float> land=(x,top)=>{body.linearVelocity=Vector2.zero;body.gravityScale=1;Physics2D.SyncTransforms();float foot=playerCollider.bounds.min.y-body.position.y;body.position=new Vector2(x,top-foot+0.04f);Physics2D.SyncTransforms();};
  land(250.8f,beamCollider.bounds.max.y);
  var elevator=Object.FindObjectsByType<MovingPlatform>(FindObjectsSortMode.None).First(m=>m.name=="Vertical elevator - final tower");Vector2 elevatorStart=elevator.transform.position;
  int step=0;double start=EditorApplication.timeSinceStartup;bool right=false,left=false,side=false,gone=false;
  EditorApplication.CallbackFunction tick=null;tick=()=>{
   if(!EditorApplication.isPlaying){EditorApplication.update-=tick;return;}
   double t=EditorApplication.timeSinceStartup-start;
   if(step==0&&t>1.1){right=Mathf.DeltaAngle(0,beam.GetComponent<Rigidbody2D>().rotation)<-2;beam.ResetPlatform();land(249.2f,beamCollider.bounds.max.y);step++;}
   if(step==1&&t>2.3){left=Mathf.DeltaAngle(0,beam.GetComponent<Rigidbody2D>().rotation)>2;body.gravityScale=0;body.position=new Vector2(vanishCollider.bounds.min.x-playerCollider.bounds.extents.x+0.02f,30);body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();step++;}
   if(step==2&&t>3.3){side=vanishCollider.enabled;land(260,vanishCollider.bounds.max.y);step++;}
   if(step==3&&t>4.5){gone=!vanishCollider.enabled&&!vanish.GetComponent<SpriteRenderer>().enabled;player.GetComponent<PlayerRespawn>().Respawn();step++;}
   if(step==4&&t>4.8){bool reset=vanishCollider.enabled&&vanish.GetComponent<SpriteRenderer>().enabled&&Mathf.Abs(Mathf.DeltaAngle(0,beam.GetComponent<Rigidbody2D>().rotation))<0.1f;
    bool vertical=Mathf.Abs(elevator.transform.position.x-elevatorStart.x)<0.01f&&Mathf.Abs(elevator.transform.position.y-elevatorStart.y)>0.1f;
    string report=$"Vertical movement: {vertical}\nSeesaws: {seesaws.Length}\nDisappearing: {disappearing.Length}\nRight tilt: {right}\nLeft tilt: {left}\nSide contact does not disappear: {side}\nTop landing disappears: {gone}\nDeath restores platforms: {reset}\n";
    System.IO.File.WriteAllText("Assets/MarkedPlatformCheckReport.txt",report);Debug.Log(report);EditorApplication.update-=tick;EditorApplication.isPlaying=false;
   }
  };EditorApplication.update+=tick;
 }
}

