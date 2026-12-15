using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class BossApproachSetup
{
 const string Path="Assets/Scenes/BossApproach.unity";
 [MenuItem("Tools/Boss/Create Entrance Stage _F6")]
 public static void Build()
 {
  if(EditorApplication.isPlaying)return;
  if(AssetDatabase.LoadAssetAtPath<SceneAsset>(Path)!=null){Debug.LogWarning("Entrance already exists.");return;}
  EditorSceneManager.SaveOpenScenes();
  AssetDatabase.CopyAsset("Assets/Scenes/BossStage.unity",Path);
  var scene=EditorSceneManager.OpenScene(Path);
  var player=Object.FindAnyObjectByType<PlayerMovement>();
  var flow=Object.FindAnyObjectByType<GameFlowManager>();
  var camera=Camera.main;
  var backdrop=Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None).Where(r=>r.sortingOrder<=-50).OrderByDescending(r=>r.bounds.size.x*r.bounds.size.y).First();
  var tile=Object.FindObjectsByType<BoxCollider2D>(FindObjectsSortMode.None).Where(c=>!c.isTrigger&&c.gameObject.layer==LayerMask.NameToLayer("Ground")&&c.bounds.size.x>4f).OrderByDescending(c=>c.bounds.size.x).Select(c=>c.GetComponent<SpriteRenderer>()).Where(r=>r!=null).Select(r=>r.sprite).FirstOrDefault();
  if(tile==null)tile=AssetDatabase.LoadAllAssetsAtPath("Assets/Sprite/Grounds.png").OfType<Sprite>().First(s=>s.name=="Grounds_23");
  Material mat=player.GetComponent<SpriteRenderer>().sharedMaterial;
  var keep=new[]{player.transform.root.gameObject,flow.transform.root.gameObject,camera.transform.root.gameObject,backdrop.transform.root.gameObject};
  foreach(var root in scene.GetRootGameObjects())if(!keep.Contains(root)&&root.GetComponentInChildren<Canvas>(true)==null&&root.name!="EventSystem"&&!root.name.Contains("Global Light"))Object.DestroyImmediate(root);
  backdrop.name="Entrance Background";
  foreach(var c in backdrop.GetComponents<Collider2D>())Object.DestroyImmediate(c);
  var data=new SerializedObject(flow);data.FindProperty("nextSceneName").stringValue="BossStage";data.FindProperty("timeLimit").floatValue=90f;data.ApplyModifiedPropertiesWithoutUndo();
  player.transform.position=new Vector3(-12f,-2.5f,0f);
  const float floor=-4f;
  Platform("Entrance Floor",tile,mat,0,floor-0.4f,30,0.8f);
  Platform("Entrance Step Left",tile,mat,-5,floor+1.15f,3.5f,0.6f);
  Platform("Entrance Step Right",tile,mat,3,floor+1.15f,3.5f,0.6f);
  var spike=AssetDatabase.LoadAllAssetsAtPath("Assets/Sprite/Grounds.png").OfType<Sprite>().FirstOrDefault(s=>s.name=="Grounds_9");
  if(spike!=null)foreach(float x in new[]{-5f,3f}){var obj=Platform("Entrance Spikes",spike,mat,x,floor+0.25f,1.8f,0.5f);obj.tag="Hazard";obj.layer=0;obj.GetComponent<BoxCollider2D>().isTrigger=true;}
  Spawn("Enemy",-0.5f,floor+0.5f);Spawn("Enemy",7,floor+0.5f);
  Spawn("Mushroom",-10,floor+0.5f);Spawn("Heart",9.5f,floor+0.6f);Spawn("FireFlower",11,floor+0.6f);
  for(int i=0;i<3;i++){Spawn("Coin",-6+i,floor+2.2f);Spawn("Coin",2+i,floor+2.2f);}
  var gate=new GameObject("Boss Room Entrance");gate.transform.position=new Vector3(13,floor+1.2f,0);
  var sr=gate.AddComponent<SpriteRenderer>();sr.sprite=AssetDatabase.LoadAllAssetsAtPath("Assets/Sprite/Level-end.png").OfType<Sprite>().FirstOrDefault(s=>s.name=="Level-end_5");
  if(sr.sprite!=null)gate.transform.localScale=Vector3.one*(3f/sr.sprite.bounds.size.y);
  sr.sharedMaterial=mat;sr.sortingOrder=2;
  var box=gate.AddComponent<BoxCollider2D>();box.isTrigger=true;box.size=new Vector2(1.5f,2.5f)/gate.transform.localScale.x;
  var goal=gate.AddComponent<LevelGoal>();var gd=new SerializedObject(goal);gd.FindProperty("gameFlowManager").objectReferenceValue=flow;gd.ApplyModifiedPropertiesWithoutUndo();
  camera.orthographicSize=5.5f;camera.transform.position=player.transform.position+new Vector3(0,2,-10);
  var follow=camera.GetComponent<CameraFollow>();if(follow==null)follow=camera.gameObject.AddComponent<CameraFollow>();
  var cd=new SerializedObject(follow);cd.FindProperty("target").objectReferenceValue=player.transform;cd.FindProperty("offset").vector3Value=new Vector3(0,2,-10);cd.FindProperty("background").objectReferenceValue=backdrop;cd.ApplyModifiedPropertiesWithoutUndo();
  EditorSceneManager.SaveScene(scene);
  var scenes=EditorBuildSettings.scenes.ToList();if(!scenes.Any(s=>s.path==Path))scenes.Add(new EditorBuildSettingsScene(Path,true));EditorBuildSettings.scenes=scenes.ToArray();
  EditorSceneManager.OpenScene("Assets/Scenes/Stage2.unity");var sd=new SerializedObject(Object.FindAnyObjectByType<GameFlowManager>());sd.FindProperty("nextSceneName").stringValue="BossApproach";sd.ApplyModifiedPropertiesWithoutUndo();EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());EditorSceneManager.SaveOpenScenes();
  EditorSceneManager.OpenScene(Path);Debug.Log("Entrance ready: Stage2 -> BossApproach -> BossStage.");
 }
 static GameObject Platform(string name,Sprite sprite,Material mat,float x,float y,float w,float h)
 {
  var obj=new GameObject(name);obj.transform.position=new Vector3(x,y,0);obj.layer=LayerMask.NameToLayer("Ground");
  var sr=obj.AddComponent<SpriteRenderer>();sr.sprite=sprite;sr.sharedMaterial=mat;sr.drawMode=SpriteDrawMode.Tiled;sr.size=new Vector2(w,h);
  obj.AddComponent<BoxCollider2D>().size=new Vector2(w,h);return obj;
 }
 static void Spawn(string name,float x,float y)
 {
  var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/"+name+".prefab");if(prefab==null)return;
  var obj=(GameObject)PrefabUtility.InstantiatePrefab(prefab);obj.name="Entrance "+name;obj.transform.position=new Vector3(x,y,0);
 }
}

