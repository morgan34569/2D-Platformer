using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class Stage2LevelFiveSetup
{
 static Material mat;static Sprite sand,stone,moving,spike,flag;static GameFlowManager flow;
 [MenuItem("Tools/Stages/Build Level Five Stage2 _F2")]
 public static void Build()
 {
  if(EditorApplication.isPlaying)return;
  EditorSceneManager.SaveOpenScenes();
  const string backup="Assets/Scenes/Stage2-before-level5.unity";
  if(AssetDatabase.LoadAssetAtPath<SceneAsset>(backup)==null)AssetDatabase.CopyAsset("Assets/Scenes/Stage2.unity",backup);
  var scene=EditorSceneManager.OpenScene("Assets/Scenes/Stage2.unity");
  var player=Object.FindAnyObjectByType<PlayerMovement>();flow=Object.FindAnyObjectByType<GameFlowManager>();var camera=Camera.main;
  var bg=Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None).Where(r=>r.sortingOrder<0).OrderByDescending(r=>r.bounds.size.x*r.bounds.size.y).First();
  var keep=new[]{player.transform.root.gameObject,flow.transform.root.gameObject,camera.transform.root.gameObject,bg.transform.root.gameObject};
  foreach(var root in scene.GetRootGameObjects())if(!keep.Contains(root)&&root.GetComponentInChildren<Canvas>(true)==null&&root.name!="EventSystem"&&!root.name.Contains("Global Light"))Object.DestroyImmediate(root);
  mat=player.GetComponent<SpriteRenderer>().sharedMaterial;
  var sprites=AssetDatabase.LoadAllAssetsAtPath("Assets/Sprite/Grounds.png").OfType<Sprite>().ToArray();
  stone=sprites.First(s=>s.name=="Grounds_33");moving=Crop("RuinsMoving",new Rect(16,607,140,36));sand=Crop("RuinsSand",new Rect(1090,732,80,73));
  spike=sprites.First(s=>s.name=="Grounds_9");flag=sprites.First(s=>s.name=="Grounds_17");
  player.transform.position=new Vector3(1.5f,1.2f,0);
  bg.name="Backgrounds_0";bg.color=new Color(1f,0.93f,0.82f);
  foreach(var c in bg.GetComponents<Collider2D>())Object.DestroyImmediate(c);
  var fd=new SerializedObject(flow);fd.FindProperty("timeLimit").floatValue=240;fd.FindProperty("nextSceneName").stringValue="BossStage";fd.ApplyModifiedPropertiesWithoutUndo();
  Ground("01 Start",0,10,0);Enemy(7,0);Item("Mushroom",3,0.5f);Box(5,2.6f);Coins(3,6,1.2f);
  Pit(10,19);Move(14.5f,0.3f,3.2f,1.6f,1.1f);Coins(12,16,1.5f);
  Ground("02 Landing",19,29,0.8f);Enemy(23,0.8f);CheckpointAt(26,0.8f);Box(27,3.4f);
  Ground("03 Trap corridor",29,44,0);Trap(33);Trap(39);Coins(31,41,1.1f);
  Ground("04 Rest",44,49,0);CheckpointAt(46,0);Item("Heart",47.5f,0.5f);Box(45,2.7f);
  Pit(49,69);
  Fall(51,0.2f);Fall(55,1);Fall(59,1.6f);Fall(63,1);Fall(67,0.2f);
  for(int i=0;i<5;i++)Item("Coin",51+4*i,2.3f+(i==2?0.8f:0));
  Move(59,3.5f,3,2.5f,1.2f);Coins(57,61,4.7f);
  Ground("05 Rest ledge",69,77,0);CheckpointAt(71,0);Item("IceFlower",74,0.5f);
  Pit(77,91);Move(80.5f,0.5f,3,1.8f,1.15f);Move(87,1.3f,3,1.6f,1.4f);Coins(79,88,2.8f);
  Ground("06 Gate approach",91,106,1);Enemy(98,1);Platform("Key ledge",95,2.4f,3,0.5f,stone);Box(100,3.6f);
  var ghost=Item("Ghost",84,4.3f);if(ghost!=null){var g=new SerializedObject(ghost.GetComponent<GhostAI>());g.FindProperty("detectionRange").floatValue=9;g.FindProperty("attackRange").floatValue=9;g.FindProperty("leashRadius").floatValue=3;g.FindProperty("attackCooldown").floatValue=3.5f;g.ApplyModifiedPropertiesWithoutUndo();}
  Gate(103,1);Sign(2,3.6f,"RUINS");Sign(25,4.3f,"CHECKPOINT");Sign(32,6.7f,"WATCH ABOVE");Sign(46,3.7f,"KEEP MOVING");
  var follow=camera.GetComponent<CameraFollow>();if(follow==null)follow=camera.gameObject.AddComponent<CameraFollow>();var cd=new SerializedObject(follow);cd.FindProperty("target").objectReferenceValue=player.transform;cd.FindProperty("offset").vector3Value=new Vector3(2f,1.5f,-10);cd.FindProperty("background").objectReferenceValue=bg;cd.ApplyModifiedPropertiesWithoutUndo();camera.orthographicSize=5.5f;camera.transform.position=player.transform.position+new Vector3(2,1.5f,-10);
  Wall(-0.3f,0);Wall(106,1);
  EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("Stage2 Level5 rebuilt: 106 units, checkpoints, moving/crumbling platforms, slam traps, enemies and key gate -> BossStage.");
 }
 static Sprite Crop(string name,Rect rect){string path="Assets/Sprite/"+name+".asset";var s=AssetDatabase.LoadAssetAtPath<Sprite>(path);if(s!=null)return s;var tex=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Sprite/Grounds.png");s=Sprite.Create(tex,rect,new Vector2(0.5f,0.5f),100,0,SpriteMeshType.FullRect);s.name=name;AssetDatabase.CreateAsset(s,path);return s;}
 static GameObject Platform(string name,float x,float top,float width,float height,Sprite sprite){var o=new GameObject(name);o.layer=LayerMask.NameToLayer("Ground");o.transform.position=new Vector3(x,top-height/2,0);var r=o.AddComponent<SpriteRenderer>();r.sprite=sprite;r.sharedMaterial=mat;r.drawMode=SpriteDrawMode.Tiled;r.size=new Vector2(width,height);o.AddComponent<BoxCollider2D>().size=new Vector2(width,height);return o;}
 static void Ground(string n,float a,float b,float top){Platform(n,(a+b)/2,top,b-a,1,sand);}
 static GameObject Item(string name,float x,float y){var p=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/"+name+".prefab");if(p==null)return null;var o=(GameObject)PrefabUtility.InstantiatePrefab(p);o.transform.position=new Vector3(x,y,0);return o;}
 static void Enemy(float x,float top){var o=Item("Enemy",x,top+0.55f);var d=new SerializedObject(o.GetComponent<EnemyPatrol>());d.FindProperty("moveSpeed").floatValue=1.6f;d.ApplyModifiedPropertiesWithoutUndo();}
 static void Coins(float a,float b,float y){for(float x=a;x<=b;x+=1.5f)Item("Coin",x,y);}
 static void Box(float x,float y){Item("QuestionBlock",x,y);}
 static void Move(float x,float top,float width,float range,float speed){var o=Platform("Moving crossing",x,top,width,0.3f,moving);o.AddComponent<Rigidbody2D>().bodyType=RigidbodyType2D.Kinematic;var m=o.AddComponent<MovingPlatform>();var d=new SerializedObject(m);d.FindProperty("horizontalRange").floatValue=range;d.FindProperty("moveSpeed").floatValue=speed;d.ApplyModifiedPropertiesWithoutUndo();}
 static void Fall(float x,float top){var o=Platform("Crumbling step",x,top,2.2f,0.3f,stone);o.AddComponent<Rigidbody2D>().bodyType=RigidbodyType2D.Kinematic;var f=o.AddComponent<FallingPlatform>();var d=new SerializedObject(f);d.FindProperty("dropDelay").floatValue=0.75f;d.ApplyModifiedPropertiesWithoutUndo();}
 static void Pit(float a,float b){var o=Platform("Spike pit",(a+b)/2,-1.7f,b-a,0.5f,spike);o.tag="Hazard";o.layer=0;o.GetComponent<BoxCollider2D>().isTrigger=true;}
 static void Trap(float x){var o=Platform("Falling ruin block",x,6,1.5f,1.5f,stone);o.tag="Hazard";o.layer=0;o.GetComponent<BoxCollider2D>().isTrigger=true;o.AddComponent<Rigidbody2D>();o.AddComponent<RuinsFallingTrap>();}
 static void CheckpointAt(float x,float top){var o=new GameObject("Ruins Checkpoint");o.transform.position=new Vector3(x,top+1,0);var r=o.AddComponent<SpriteRenderer>();r.sprite=flag;r.sharedMaterial=mat;r.sortingOrder=2;var b=o.AddComponent<BoxCollider2D>();b.size=new Vector2(1,2);b.isTrigger=true;o.AddComponent<Checkpoint>();}
 static TextMesh Sign(float x,float y,string text){var o=new GameObject(text);o.transform.position=new Vector3(x,y,0);var t=o.AddComponent<TextMesh>();t.text=text;t.characterSize=0.16f;t.fontSize=32;t.anchor=TextAnchor.MiddleCenter;t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");o.GetComponent<MeshRenderer>().sharedMaterial=t.font.material;return t;}
 static void Wall(float x,float top){Platform("Boundary",x,top+5,0.4f,7,stone).GetComponent<SpriteRenderer>().enabled=false;}
 static void Gate(float x,float top){var o=Platform("Ruins Exit Gate",x,top+2.6f,2,2.6f,stone);o.GetComponent<BoxCollider2D>().isTrigger=true;var door=o.GetComponent<SpriteRenderer>();door.sprite=Crop("RuinsDoor",new Rect(1131,195,95,95));door.drawMode=SpriteDrawMode.Simple;o.transform.localScale=Vector3.one*2.6f;o.GetComponent<BoxCollider2D>().size=new Vector2(0.65f,1f);var gate=o.AddComponent<RuinsGate>();var label=Sign(x,top+3.2f,"FIND KEY");var key=Platform("Ruins Key",95,3.7f,0.6f,0.6f,Crop("RuinsKeyIcon",new Rect(1275,336,45,90)));key.GetComponent<SpriteRenderer>().drawMode=SpriteDrawMode.Simple;key.layer=0;key.GetComponent<BoxCollider2D>().isTrigger=true;var kd=new SerializedObject(key.AddComponent<RuinsKey>());kd.FindProperty("gate").objectReferenceValue=gate;kd.ApplyModifiedPropertiesWithoutUndo();var d=new SerializedObject(gate);d.FindProperty("flow").objectReferenceValue=flow;d.FindProperty("key").objectReferenceValue=key;d.FindProperty("label").objectReferenceValue=label;d.ApplyModifiedPropertiesWithoutUndo();}
}


