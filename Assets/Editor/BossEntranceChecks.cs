using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class BossEntranceChecks
{
 [MenuItem("Tools/Boss/Check Entrance Transition _F5")]
 public static void Run()
 {
  if(!EditorApplication.isPlaying||SceneManager.GetActiveScene().name!="BossApproach")return;
  var player=Object.FindAnyObjectByType<PlayerMovement>();var gate=GameObject.Find("Boss Room Entrance");
  if(player==null||gate==null){Debug.LogError("Entrance player or gate missing.");return;}
  bool layout=Object.FindAnyObjectByType<BossController>()==null&&Object.FindObjectsByType<EnemyPatrol>(FindObjectsSortMode.None).Length==2;
  var rb=player.GetComponent<Rigidbody2D>();rb.position=new Vector2(11.8f,-3.2f);rb.linearVelocity=Vector2.zero;
  double start=EditorApplication.timeSinceStartup;bool moved=false;
  EditorApplication.CallbackFunction tick=null;
  tick=()=>{
   if(!EditorApplication.isPlaying){EditorApplication.update-=tick;return;}
   if(SceneManager.GetActiveScene().name=="BossStage"){
    bool pass=Object.FindAnyObjectByType<BossController>()!=null;
    System.IO.File.WriteAllText(System.IO.Path.Combine(Application.dataPath,"BossEntranceCheckReport.txt"),$"Entrance layout: {layout}\nPhysical entrance trigger loads BossStage: {pass}\n");
    Debug.Log("Entrance transition check: "+pass);EditorApplication.update-=tick;return;
   }
   if(!moved&&EditorApplication.timeSinceStartup-start>0.4){moved=true;rb.position=new Vector2(13,-3.2f);rb.linearVelocity=Vector2.zero;}
   if(EditorApplication.timeSinceStartup-start>8){Debug.LogError("Entrance transition timed out.");EditorApplication.update-=tick;}
  };EditorApplication.update+=tick;
 }
}
