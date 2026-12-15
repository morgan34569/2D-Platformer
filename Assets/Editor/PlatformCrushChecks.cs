using UnityEngine;
using UnityEditor;
using Object = UnityEngine.Object;
public static class PlatformCrushChecks
{
 [MenuItem("Tools/Stages/Test Vertical Platform Crushing #F6")]
 static void Start(){if(EditorApplication.isPlaying)return;EditorApplication.playModeStateChanged+=Ready;EditorApplication.isPlaying=true;}
 static void Ready(PlayModeStateChange s){if(s!=PlayModeStateChange.EnteredPlayMode)return;EditorApplication.playModeStateChanged-=Ready;EditorApplication.delayCall+=Run;}
 static void Run()
 {
  var movement=Object.FindAnyObjectByType<PlayerMovement>();movement.enabled=false;
  var player=movement.GetComponent<PlayerRespawn>();var body=movement.GetComponent<Rigidbody2D>();var capsule=movement.GetComponent<Collider2D>();
  var flow=Object.FindAnyObjectByType<GameFlowManager>();flow.AddLife(10);
  int deaths=0;player.Respawned+=()=>deaths++;
  int livesBefore=(int)typeof(GameFlowManager).GetField("lives",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(flow);
  GameObject beam=null,obstacle=null;
  System.Action<int> setup=mode=>{
   if(beam!=null)Object.DestroyImmediate(beam);if(obstacle!=null)Object.DestroyImmediate(obstacle);
   beam=new GameObject("Crush check beam");beam.layer=LayerMask.NameToLayer("Ground");beam.transform.position=new Vector3(300,30,0);
   var box=beam.AddComponent<BoxCollider2D>();box.size=new Vector2(4,.3f);beam.AddComponent<Rigidbody2D>();var m=beam.AddComponent<MovingPlatform>();
   var data=new SerializedObject(m);data.FindProperty("verticalMotion").boolValue=true;data.FindProperty("horizontalRange").floatValue=3;data.FindProperty("moveSpeed").floatValue=1.5f;data.ApplyModifiedPropertiesWithoutUndo();
   if(mode==2)typeof(MovingPlatform).GetField("distanceTravelled",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(m,6f);
   Physics2D.SyncTransforms();float foot=capsule.bounds.min.y-body.position.y;float head=capsule.bounds.max.y-body.position.y;
   body.gravityScale=mode==2?0:1;body.linearVelocity=Vector2.zero;
   body.position=new Vector2(300,mode==2?29.85f-head-.04f:30.15f-foot+.04f);Physics2D.SyncTransforms();
   if(mode!=0){obstacle=new GameObject("Crush check terrain");obstacle.layer=beam.layer;
    float y=mode==1?capsule.bounds.max.y+.25f+.15f:capsule.bounds.min.y-.25f-.15f;
    obstacle.transform.position=new Vector3(300,y,0);obstacle.AddComponent<BoxCollider2D>().size=new Vector2(5,.3f);Physics2D.SyncTransforms();}
  };
  setup(0);double start=EditorApplication.timeSinceStartup;int step=0;bool ride=false,up=false,down=false;int afterUp=0;
  EditorApplication.CallbackFunction tick=null;tick=()=>{
   if(!EditorApplication.isPlaying){EditorApplication.update-=tick;return;}double t=EditorApplication.timeSinceStartup-start;
   if(step==0&&t>1.2){ride=deaths==0;setup(1);step++;}
   if(step==1&&t>2.6){up=deaths==1;afterUp=deaths;setup(2);step++;}
   if(step==2&&t>4){down=deaths==afterUp+1;int livesAfter=(int)typeof(GameFlowManager).GetField("lives",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(flow);
    string report=$"Normal riding survives: {ride}\nUpwards ceiling crush: {up}\nDownwards floor crush: {down}\nExactly two lives deducted: {livesBefore-livesAfter==2}\nCheckpoint return: {body.position.x<200}\n";
    System.IO.File.WriteAllText("Assets/PlatformCrushCheckReport.txt",report);Debug.Log(report);EditorApplication.update-=tick;EditorApplication.isPlaying=false;
   }
  };EditorApplication.update+=tick;
 }
}
