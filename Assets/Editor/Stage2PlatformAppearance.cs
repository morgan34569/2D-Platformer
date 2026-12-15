using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;
public static class Stage2PlatformAppearance
{
 [MenuItem("Tools/Stages/Set Marked Platform Sprites #F7")]
 static void Apply()
 {
  if(EditorApplication.isPlaying||EditorSceneManager.GetActiveScene().name!="Stage2")return;
  var seesaw=AssetDatabase.LoadAllAssetsAtPath("Assets/Sprite/Objects.png").OfType<Sprite>().First(s=>s.name=="Objects_5");
  var disappearing=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/RuinsMoving.asset");
  int red=0,blue=0;
  foreach(var p in Object.FindObjectsByType<SeesawPlatform>(FindObjectsSortMode.None)){Set(p.gameObject,seesaw);red++;}
  foreach(var p in Object.FindObjectsByType<DisappearingPlatform>(FindObjectsSortMode.None)){Set(p.gameObject,disappearing);blue++;}
  EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());EditorSceneManager.SaveOpenScenes();
  System.IO.File.WriteAllText("Assets/PlatformAppearanceReport.txt",$"Seesaw sprite Objects_5: {red}\nDisappearing sprite RuinsMoving: {blue}\n");
  Debug.Log($"Platform sprites updated: {red} seesaws, {blue} disappearing platforms.");
 }
 static void Set(GameObject o,Sprite sprite)
 {
  var r=o.GetComponent<SpriteRenderer>();var c=o.GetComponent<BoxCollider2D>();
  Undo.RecordObject(r,"Change platform appearance");
  // Stretch one complete platform, so the centre hinge appears only once.
  r.sprite=sprite;r.drawMode=SpriteDrawMode.Sliced;r.size=c.size;
 }
}
