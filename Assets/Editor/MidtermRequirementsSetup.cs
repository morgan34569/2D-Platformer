using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using Object=UnityEngine.Object;

// AI-assisted setup: preserves level geometry and replaces only Stage2 ghost instances.
public static class MidtermRequirementsSetup
{
 [MenuItem("Tools/Stages/Apply Midterm Requirement Fixes %#F7")]
 static void Apply()
 {
  if(EditorApplication.isPlaying)return;EditorSceneManager.SaveOpenScenes();string original=EditorSceneManager.GetActiveScene().path;
  var beePrefab=CreateBee();
  string[] paths={"Assets/Scenes/SampleScene.unity","Assets/Scenes/Stage2.unity","Assets/Scenes/BossStage.unity"};int replaced=0;
  foreach(string path in paths)
  {
   var scene=EditorSceneManager.OpenScene(path);var flow=Object.FindAnyObjectByType<GameFlowManager>();var d=new SerializedObject(flow);d.FindProperty("timeLimit").floatValue=180;
   var canvas=Object.FindAnyObjectByType<Canvas>();var lives=canvas.GetComponentsInChildren<Text>(true).First(t=>t.name=="LivesText");var head=canvas.GetComponentsInChildren<Image>(true).First(t=>t.name=="PlayerHeadIcon");
   var count=canvas.GetComponentsInChildren<Text>(true).FirstOrDefault(t=>t.name=="CoinCountText");if(count==null){var o=new GameObject("CoinCountText",typeof(RectTransform),typeof(Text),typeof(Outline));o.transform.SetParent(canvas.transform,false);count=o.GetComponent<Text>();}
   count.font=lives.font;count.fontSize=26;count.fontStyle=FontStyle.Bold;count.color=Color.white;count.alignment=TextAnchor.MiddleLeft;count.raycastTarget=false;count.text="× 00";var outline=count.GetComponent<Outline>();outline.effectColor=Color.black;outline.effectDistance=new Vector2(1.5f,-1.5f);Below(count.rectTransform,lives.rectTransform,108);count.rectTransform.sizeDelta=new Vector2(160,42);
   var icon=canvas.GetComponentsInChildren<Image>(true).FirstOrDefault(t=>t.name=="CoinCountIcon");if(icon==null){var o=new GameObject("CoinCountIcon",typeof(RectTransform),typeof(Image));o.transform.SetParent(canvas.transform,false);icon=o.GetComponent<Image>();}
   icon.sprite=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin.prefab").GetComponentInChildren<SpriteRenderer>().sprite;icon.preserveAspect=true;icon.raycastTarget=false;Below(icon.rectTransform,head.rectTransform,108);icon.rectTransform.sizeDelta=new Vector2(40,40);
   d.FindProperty("coinText").objectReferenceValue=count;d.ApplyModifiedPropertiesWithoutUndo();
   foreach(var boss in Object.FindObjectsByType<BossController>(FindObjectsInactive.Include,FindObjectsSortMode.None)){var bd=new SerializedObject(boss);bd.FindProperty("maxHealth").intValue=10;bd.ApplyModifiedPropertiesWithoutUndo();}
   if(scene.name=="Stage2")foreach(var ghost in Object.FindObjectsByType<GhostAI>(FindObjectsInactive.Include,FindObjectsSortMode.None))
   {
    var bee=(GameObject)PrefabUtility.InstantiatePrefab(beePrefab,scene);bee.name="Bee";bee.transform.position=ghost.transform.position;bee.SetActive(ghost.gameObject.activeSelf);Object.DestroyImmediate(ghost.gameObject);replaced++;
   }
   EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
  }
  EditorSceneManager.OpenScene(original);AssetDatabase.SaveAssets();System.IO.File.WriteAllText("Assets/MidtermRequirementSetupReport.txt",$"Timers 180s in all 3 scenes. Coin count HUD installed. Boss max health 10. Stage2 ghosts replaced by bees: {replaced}. Checkpoint activation animation uses runtime script.");Debug.Log("Midterm requirement fixes applied.");
 }
 static void Below(RectTransform target,RectTransform source,float y){target.anchorMin=source.anchorMin;target.anchorMax=source.anchorMax;target.pivot=source.pivot;target.anchoredPosition=source.anchoredPosition+Vector2.down*y;target.localScale=source.localScale;}
 static Sprite Crop(string name,Rect rect)
 {
  string path="Assets/Sprite/"+name+".asset";var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);if(sprite!=null)return sprite;
  sprite=Sprite.Create(AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Sprite/Enemies.png"),rect,new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect);sprite.name=name;AssetDatabase.CreateAsset(sprite,path);return sprite;
 }
 static GameObject CreateBee()
 {
  var frames=new[]{Crop("BeeHover",new Rect(18,613,120,102)),Crop("BeeFly1",new Rect(146,621,91,89)),Crop("BeeFly2",new Rect(232,604,81,80))};var attack=Crop("BeeDive",new Rect(313,617,133,94));
  var o=(GameObject)Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Ghost.prefab"));o.name="Bee";
  Object.DestroyImmediate(o.GetComponent<GhostAI>());foreach(var animator in o.GetComponentsInChildren<Animator>())Object.DestroyImmediate(animator);
  o.transform.position=Vector3.zero;o.transform.localScale=Vector3.one*.8f;var sr=o.GetComponent<SpriteRenderer>();sr.sprite=frames[0];sr.drawMode=SpriteDrawMode.Simple;sr.color=Color.white;
  var box=o.GetComponent<BoxCollider2D>();box.isTrigger=false;box.size=new Vector2(.95f,.8f);box.offset=Vector2.zero;var body=o.GetComponent<Rigidbody2D>();body.bodyType=RigidbodyType2D.Kinematic;body.gravityScale=0;body.constraints=RigidbodyConstraints2D.FreezeRotation;
  var ai=o.AddComponent<BeeDiveAI>();var d=new SerializedObject(ai);var array=d.FindProperty("flyFrames");array.arraySize=frames.Length;for(int i=0;i<frames.Length;i++)array.GetArrayElementAtIndex(i).objectReferenceValue=frames[i];d.FindProperty("attackSprite").objectReferenceValue=attack;d.ApplyModifiedPropertiesWithoutUndo();
  var prefab=PrefabUtility.SaveAsPrefabAsset(o,"Assets/Prefabs/Bee.prefab");Object.DestroyImmediate(o);return prefab;
 }
}
