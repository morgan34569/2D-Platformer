using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;
public static class EnemyAIStabilityChecks
{
 [MenuItem("Tools/Stages/Test Enemy AI Stability #F5")]
 static void Start(){if(EditorApplication.isPlaying)return;EditorApplication.playModeStateChanged+=Ready;EditorApplication.isPlaying=true;}
 static void Ready(PlayModeStateChange s){if(s!=PlayModeStateChange.EnteredPlayMode)return;EditorApplication.playModeStateChanged-=Ready;EditorApplication.delayCall+=Run;}
 static GameObject Floor(float x,float width){var o=new GameObject("AI check terrain");o.layer=LayerMask.NameToLayer("Ground");o.transform.position=new Vector3(x,29.5f,0);o.AddComponent<BoxCollider2D>().size=new Vector2(width,1);return o;}
 static EnemyPatrol Mushroom(float x,float y,bool gravity=true){var o=new GameObject("AI check mushroom");o.transform.position=new Vector3(x,y,0);o.layer=LayerMask.NameToLayer("Enemy");o.AddComponent<SpriteRenderer>();o.AddComponent<BoxCollider2D>().size=new Vector2(.8f,.92f);var b=o.AddComponent<Rigidbody2D>();b.freezeRotation=true;b.gravityScale=gravity?1:0;var m=o.AddComponent<EnemyPatrol>();var d=new SerializedObject(m);d.FindProperty("groundLayer").intValue=1<<LayerMask.NameToLayer("Ground");d.ApplyModifiedPropertiesWithoutUndo();return m;}
 static void Run()
 {
  var air=Mushroom(300,40,false);Floor(320,4);var normal=Mushroom(320,30.5f);Floor(340,.4f);var narrow=Mushroom(340,30.5f);Floor(360,8);Floor(361.5f,.3f).transform.position=new Vector3(361.5f,30.5f,0);var wall=Mushroom(360,30.5f);
  var ghostObject=(GameObject)Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Ghost.prefab"),new Vector3(400,40,0),Quaternion.identity);
  var ghost=ghostObject.GetComponent<GhostAI>();var target=new GameObject("AI check target");target.transform.position=new Vector3(408,40,0);var gd=new SerializedObject(ghost);gd.FindProperty("target").objectReferenceValue=target.transform;gd.FindProperty("leashRadius").floatValue=2;gd.FindProperty("stopDistance").floatValue=.5f;gd.FindProperty("detectionRange").floatValue=10;gd.FindProperty("attackRange").floatValue=10;gd.FindProperty("attackCooldown").floatValue=.5f;gd.ApplyModifiedPropertiesWithoutUndo();
  int flips=0,narrowFlips=0,ghostReversals=0;bool oldFlip=false,oldNarrow=false,leash=true,walked=false,wallTurn=false;float oldV=0;
  double start=EditorApplication.timeSinceStartup;int step=0;
  EditorApplication.CallbackFunction tick=null;tick=()=>{
   if(!EditorApplication.isPlaying){EditorApplication.update-=tick;return;}double t=EditorApplication.timeSinceStartup-start;
   bool f=normal.GetComponent<SpriteRenderer>().flipX;if(f!=oldFlip){flips++;oldFlip=f;}bool n=narrow.GetComponent<SpriteRenderer>().flipX;if(n!=oldNarrow){narrowFlips++;oldNarrow=n;}
   walked|=Mathf.Abs(normal.GetComponent<Rigidbody2D>().linearVelocity.x)>1;wallTurn|=wall.GetComponent<SpriteRenderer>().flipX;
   if(step==0){leash&=Vector2.Distance(ghost.transform.position,new Vector2(400,40))<2.08f;float v=ghost.GetComponent<Rigidbody2D>().linearVelocity.x;if(v*oldV<-.01f)ghostReversals++;if(Mathf.Abs(v)>.1f)oldV=v;}
   if(step==0&&t>4){target.transform.position=new Vector3(450,40,0);step++;}
   if(step==1&&t>6){bool home=Vector2.Distance(ghost.transform.position,new Vector2(400,40))<.08f;bool airStable=!air.GetComponent<SpriteRenderer>().flipX&&Mathf.Abs(air.GetComponent<Rigidbody2D>().linearVelocity.x)<.01f;
    string report=$"Airborne mushroom stable: {airStable}\nPatrol moves and turns without jitter: {walked&&flips>0&&flips<8}\nPatrol stays on platform: {normal.transform.position.y>29.9f}\nNarrow platform stable: {narrowFlips==0}\nWall turns patrol: {wallTurn}\nGhost leash stable: {leash&&ghostReversals<3}\nGhost returns home: {home}\nGhost still alive: {ghostObject!=null}\n";
    System.IO.File.WriteAllText("Assets/EnemyAIStabilityReport.txt",report);Debug.Log(report);EditorApplication.update-=tick;EditorApplication.isPlaying=false;
   }
  };EditorApplication.update+=tick;
 }
}
