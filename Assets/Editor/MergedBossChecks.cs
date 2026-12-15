using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class MergedBossChecks
{
 [MenuItem("Tools/Boss/Check Combined Stage _F3")]
 static void Run()
 {
  if(!EditorApplication.isPlaying)return;
  var gate=Object.FindAnyObjectByType<BossEncounterEntrance>();var player=Object.FindAnyObjectByType<PlayerMovement>();
  if(gate==null||player==null)return;
  bool asleep=Object.FindAnyObjectByType<BossController>()==null;var handle=SceneManager.GetActiveScene().handle;
  var rb=player.GetComponent<Rigidbody2D>();rb.position=(Vector2)gate.transform.position+Vector2.left*1.2f;rb.linearVelocity=Vector2.zero;
  double started=EditorApplication.timeSinceStartup;bool moved=false;
  EditorApplication.CallbackFunction tick=null;
  tick=()=>{
   if(!EditorApplication.isPlaying){EditorApplication.update-=tick;return;}
   double elapsed=EditorApplication.timeSinceStartup-started;
   if(!moved&&elapsed>0.3){moved=true;rb.position=gate.transform.position;rb.linearVelocity=Vector2.zero;}
   var boss=Object.FindAnyObjectByType<BossController>();
   if(moved&&elapsed>1.2&&boss!=null){
    boss.TakeDamage(2);player.GetComponent<PlayerRespawn>().Respawn();
    bool reset=boss.CurrentHealth==10&&rb.position.x>15;
    string report=$"Boss waits at entrance: {asleep}\nSame-scene encounter: {SceneManager.GetActiveScene().handle==handle}\nCheckpoint and boss reset: {reset}\n";
    System.IO.File.WriteAllText(System.IO.Path.Combine(Application.dataPath,"MergedBossCheckReport.txt"),report);Debug.Log(report);EditorApplication.update-=tick;
   }
   else if(elapsed>8){Debug.LogError("Combined stage test timed out.");EditorApplication.update-=tick;}
  };EditorApplication.update+=tick;
 }
}

