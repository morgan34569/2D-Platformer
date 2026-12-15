using UnityEngine;
using UnityEditor;
using Object=UnityEngine.Object;
public static class ActualPatrolRangeCheck
{
 [MenuItem("Tools/Stages/Test Actual Patrol Range #F2")]
 static void Start(){if(EditorApplication.isPlaying)return;EditorApplication.playModeStateChanged+=Ready;EditorApplication.isPlaying=true;}
 static void Ready(PlayModeStateChange s){if(s!=PlayModeStateChange.EnteredPlayMode)return;EditorApplication.playModeStateChanged-=Ready;EditorApplication.delayCall+=Run;}
 static void Run(){var enemies=Object.FindObjectsByType<EnemyPatrol>(FindObjectsSortMode.None);var starts=new float[enemies.Length];var min=new float[enemies.Length];var max=new float[enemies.Length];var left=new bool[enemies.Length];var right=new bool[enemies.Length];for(int i=0;i<enemies.Length;i++)starts[i]=min[i]=max[i]=enemies[i].transform.position.x;
 // Park the player safely so enemy contact cannot interrupt this route check.
 var player=Object.FindAnyObjectByType<PlayerMovement>();player.enabled=false;var rb=player.GetComponent<Rigidbody2D>();rb.gravityScale=0;rb.position=new Vector2(-20,20);rb.linearVelocity=Vector2.zero;
 double start=EditorApplication.timeSinceStartup;EditorApplication.CallbackFunction tick=null;tick=()=>{if(!EditorApplication.isPlaying){EditorApplication.update-=tick;return;}for(int i=0;i<enemies.Length;i++){var e=enemies[i];if(e==null)continue;float x=e.transform.position.x;min[i]=Mathf.Min(min[i],x);max[i]=Mathf.Max(max[i],x);float speed=e.GetComponent<Rigidbody2D>().linearVelocity.x;left[i]|=speed<-.2f;right[i]|=speed>.2f;}
 if(EditorApplication.timeSinceStartup-start<9)return;var text=new System.Text.StringBuilder();for(int i=0;i<enemies.Length;i++)text.AppendLine($"Start x={starts[i]:F2}; observed {min[i]:F2}..{max[i]:F2}; moves both ways={left[i]&&right[i]}; stays in range={min[i]>=starts[i]-2.6f&&max[i]<=starts[i]+2.6f}");System.IO.File.WriteAllText("Assets/ActualPatrolRangeReport.txt",text.ToString());Debug.Log(text.ToString());EditorApplication.update-=tick;EditorApplication.isPlaying=false;};EditorApplication.update+=tick;}
}
