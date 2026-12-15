using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class MergeBossScenes
{
 [MenuItem("Tools/Boss/Merge Entrance And Arena _F4")]
 public static void Merge()
 {
  if(EditorApplication.isPlaying)return;
  EditorSceneManager.SaveOpenScenes();
  var main=EditorSceneManager.OpenScene("Assets/Scenes/BossApproach.unity");
  var gate=GameObject.Find("Boss Room Entrance");
  if(gate.GetComponent<BossEncounterEntrance>()!=null){Debug.LogWarning("Already merged.");return;}
  var camera=Camera.main;
  var source=EditorSceneManager.OpenScene("Assets/Scenes/BossStage.unity",OpenSceneMode.Additive);
  var boss=source.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<BossController>(true)).First();
  var data=new SerializedObject(boss);
  float dy=-4f-data.FindProperty("groundY").floatValue;
  const float dx=26f;
  var left=source.GetRootGameObjects().First(r=>r.name=="BossArenaLeftWall");
  foreach(var root in source.GetRootGameObjects())
  {
   bool keep=root==boss.gameObject||root.name.Contains("Wall")||root.name.StartsWith("Grounds_")||root.name=="BossArenaFloor"||root.name=="Level-end_5"||root.name.StartsWith("Boss Fire")||root.name.StartsWith("Boss Ice");
   if(!keep)continue;
   SceneManager.MoveGameObjectToScene(root,main);root.transform.position+=new Vector3(dx,dy,0);
  }
  data.Update();data.FindProperty("arenaLeft").floatValue+=dx;data.FindProperty("arenaRight").floatValue+=dx;data.FindProperty("groundY").floatValue=-4f;data.ApplyModifiedPropertiesWithoutUndo();
  boss.gameObject.SetActive(false);left.SetActive(false);
  Object.DestroyImmediate(gate.GetComponent<LevelGoal>());
  var encounter=gate.AddComponent<BossEncounterEntrance>();var e=new SerializedObject(encounter);
  e.FindProperty("boss").objectReferenceValue=boss.gameObject;e.FindProperty("arenaWall").objectReferenceValue=left;
  e.FindProperty("entryPosition").vector2Value=new Vector2(data.FindProperty("arenaLeft").floatValue+0.5f,-2.8f);
  e.FindProperty("cameraPosition").vector3Value=new Vector3(dx,0.17f,-10f);e.FindProperty("cameraSize").floatValue=6.5f;e.ApplyModifiedPropertiesWithoutUndo();
  var flow=main.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<GameFlowManager>(true)).First();
  var f=new SerializedObject(flow);f.FindProperty("nextSceneName").stringValue="";f.FindProperty("timeLimit").floatValue=240f;f.ApplyModifiedPropertiesWithoutUndo();
  var end=GameObject.Find("Entrance Floor");end.GetComponent<SpriteRenderer>().size=new Vector2(33f,0.8f);end.GetComponent<BoxCollider2D>().size=new Vector2(33f,0.8f);
  EditorSceneManager.CloseScene(source,true);
  // Keep the separate entrance scene as a backup; the live route uses the combined BossStage.
  EditorSceneManager.SaveScene(main,"Assets/Scenes/BossStage.unity");
  EditorSceneManager.OpenScene("Assets/Scenes/Stage2.unity");
  var stage=new SerializedObject(Object.FindAnyObjectByType<GameFlowManager>());stage.FindProperty("nextSceneName").stringValue="BossStage";stage.ApplyModifiedPropertiesWithoutUndo();EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());EditorSceneManager.SaveOpenScenes();
  EditorBuildSettings.scenes=EditorBuildSettings.scenes.Where(s=>!s.path.EndsWith("BossApproach.unity")).ToArray();
  EditorSceneManager.OpenScene("Assets/Scenes/BossStage.unity");Debug.Log("Merged BossStage: corridor -> entrance/checkpoint -> boss battle in the same scene.");
 }
}
