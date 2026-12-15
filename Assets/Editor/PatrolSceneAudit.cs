using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;
public static class PatrolSceneAudit
{
 [MenuItem("Tools/Stages/Audit Actual Patrols #F3")]
 static void Start(){if(EditorApplication.isPlaying)return;EditorApplication.playModeStateChanged+=Ready;EditorApplication.isPlaying=true;}
 static void Ready(PlayModeStateChange s){if(s!=PlayModeStateChange.EnteredPlayMode)return;EditorApplication.playModeStateChanged-=Ready;double begin=EditorApplication.timeSinceStartup;EditorApplication.CallbackFunction tick=null;tick=()=>{if(!EditorApplication.isPlaying){EditorApplication.update-=tick;return;}if(EditorApplication.timeSinceStartup-begin<1)return;var text=new StringBuilder();foreach(var p in Object.FindObjectsByType<EnemyPatrol>(FindObjectsSortMode.None)){
 var c=p.GetComponent<BoxCollider2D>();var b=p.GetComponent<Rigidbody2D>();var d=new SerializedObject(p);text.AppendLine($"{p.name} pos={b.position} vel={b.linearVelocity} bounds={c.bounds} mask={d.FindProperty("groundLayer").intValue} constraints={b.constraints} enabled={p.enabled}");
 foreach(float x in new[]{c.bounds.center.x,c.bounds.min.x-.15f,c.bounds.max.x+.15f}){var hits=Physics2D.RaycastAll(new Vector2(x,c.bounds.min.y+.08f),Vector2.down,.3f);foreach(var h in hits)text.AppendLine($"Ray x={x} hits {h.collider.name} layer={h.collider.gameObject.layer} trigger={h.collider.isTrigger} normal={h.normal} dist={h.distance}");}
 var ct=new ContactPoint2D[16];int n=c.GetContacts(ct);for(int i=0;i<n;i++)text.AppendLine($"Contact {ct[i].collider.name}/{ct[i].otherCollider.name} {ct[i].normal}");
 }System.IO.File.WriteAllText("Assets/PatrolSceneAudit.txt",text.ToString());Debug.Log("Patrol audit saved");EditorApplication.update-=tick;EditorApplication.isPlaying=false;};EditorApplication.update+=tick;}
}
