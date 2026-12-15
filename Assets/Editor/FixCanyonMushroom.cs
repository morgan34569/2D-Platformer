using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object=UnityEngine.Object;
public static class FixCanyonMushroom
{
 [MenuItem("Tools/Stages/Fix Only Elevator Area Mushroom #F1")]
 static void Apply(){if(EditorApplication.isPlaying||EditorSceneManager.GetActiveScene().name!="Stage2")return;
 var all=Object.FindObjectsByType<EnemyPatrol>(FindObjectsSortMode.None);var matches=all.Where(e=>e.transform.position.x>87&&e.transform.position.x<94).ToArray();
 if(matches.Length!=1)throw new System.Exception("Expected exactly one marked mushroom in x87..94");
 var e=matches[0];Undo.RecordObject(e,"Fix marked mushroom patrol");var d=new SerializedObject(e);d.FindProperty("ignoreVerticalPlatforms").boolValue=true;d.FindProperty("patrolHalfWidth").floatValue=2;d.ApplyModifiedProperties();PrefabUtility.RecordPrefabInstancePropertyModifications(e);
 EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());EditorSceneManager.SaveOpenScenes();
 System.IO.File.WriteAllText("Assets/MarkedMushroomFixReport.txt",$"Only {e.name} at {e.transform.position}: patrol +/-2, ignores vertical platforms. Other patrols unchanged.");Debug.Log("Marked mushroom fix applied.");}
}
