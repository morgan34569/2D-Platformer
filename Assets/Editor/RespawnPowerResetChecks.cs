using UnityEngine;
using UnityEditor;
using Object=UnityEngine.Object;
public static class RespawnPowerResetChecks
{
 [MenuItem("Tools/Stages/Test Respawn Power Reset %#F8")]
 static void Start(){if(EditorApplication.isPlaying)return;EditorApplication.playModeStateChanged+=Ready;EditorApplication.isPlaying=true;}
 static void Ready(PlayModeStateChange s){if(s!=PlayModeStateChange.EnteredPlayMode)return;EditorApplication.playModeStateChanged-=Ready;EditorApplication.delayCall+=Run;}
 static void Run()
 {
  var power=Object.FindAnyObjectByType<PlayerPowerUp>();var player=power.GetComponent<PlayerMovement>();player.enabled=false;var respawn=power.GetComponent<PlayerRespawn>();var body=power.GetComponent<Rigidbody2D>();body.gravityScale=0;respawn.SetCheckpoint(new Vector2(-20,20));body.position=new Vector2(-20,20);body.linearVelocity=Vector2.zero;
  var flow=Object.FindAnyObjectByType<GameFlowManager>();flow.AddLife(5);var lifeField=typeof(GameFlowManager).GetField("lives",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);int before=(int)lifeField.GetValue(flow);
  Vector3 small=power.transform.localScale;int index=0;bool[] passed=new bool[3];int events=0;bool eventSmall=true;respawn.Respawned+=()=>{events++;eventSmall&=!power.HasPowerUp&&Vector3.Distance(power.transform.localScale,small)<.001f;};
  double next=EditorApplication.timeSinceStartup+.2;EditorApplication.CallbackFunction tick=null;tick=()=>{
   if(!EditorApplication.isPlaying){EditorApplication.update-=tick;return;}if(EditorApplication.timeSinceStartup<next)return;
   if(index<3){if(index==0)power.CollectMushroom();else if(index==1)power.CollectFireFlower();else power.CollectIceFlower();bool acquired=power.HasPowerUp;
    player.ApplyKnockback(new Vector2(3,3),.25f);respawn.Respawn();
    var aura=power.GetComponentInChildren<ParticleSystem>();float lockTime=(float)typeof(PlayerMovement).GetField("knockbackControlTimer",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(player);
    passed[index]=acquired&&!power.HasPowerUp&&!power.CanShootFireballs&&!power.CanShootIce&&Vector3.Distance(power.transform.localScale,small)<.001f&&!aura.isPlaying&&aura.particleCount==0&&body.linearVelocity.sqrMagnitude<.001f&&lockTime==0;
    index++;next=EditorApplication.timeSinceStartup+.65;return;
   }
   string report=$"Mushroom death resets to small: {passed[0]}\nFire flower death resets to small/no aura/no shooting: {passed[1]}\nIce flower death resets to small/no aura/no shooting: {passed[2]}\nExactly three lives spent: {before-(int)lifeField.GetValue(flow)==3}\nRespawn events see small player: {events==3&&eventSmall}\nCheckpoint preserved: {Vector2.Distance(body.position,new Vector2(-20,20))<.01f}\n";
   System.IO.File.WriteAllText("Assets/RespawnPowerResetCheckReport.txt",report);Debug.Log(report);EditorApplication.update-=tick;EditorApplication.isPlaying=false;
  };EditorApplication.update+=tick;
 }
}
