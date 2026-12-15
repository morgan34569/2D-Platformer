using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class Stage2LevelSevenSetup
{
 static Material mat;static Sprite sand,stone,moving,spike,flag;static GameFlowManager flow;
 [MenuItem("Tools/Stages/Build Desert Level Seven Stage2 _F11")]
 public static void Build()
 {
  if(EditorApplication.isPlaying)return;
  EditorSceneManager.SaveOpenScenes();
  const string backup="Assets/Scenes/Stage2-before-level7.unity";
  if(AssetDatabase.LoadAssetAtPath<SceneAsset>(backup)==null)AssetDatabase.CopyAsset("Assets/Scenes/Stage2.unity",backup);
  var scene=EditorSceneManager.OpenScene("Assets/Scenes/Stage2.unity");
  var player=Object.FindAnyObjectByType<PlayerMovement>();flow=Object.FindAnyObjectByType<GameFlowManager>();var camera=Camera.main;
  var bg=Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None).Where(r=>r.sortingOrder<0).OrderByDescending(r=>r.bounds.size.x*r.bounds.size.y).First();
  var keep=new[]{player.transform.root.gameObject,flow.transform.root.gameObject,camera.transform.root.gameObject,bg.transform.root.gameObject};
  foreach(var root in scene.GetRootGameObjects())if(!keep.Contains(root)&&root.GetComponentInChildren<Canvas>(true)==null&&root.name!="EventSystem"&&!root.name.Contains("Global Light"))Object.DestroyImmediate(root);
  mat=player.GetComponent<SpriteRenderer>().sharedMaterial;
  var sprites=AssetDatabase.LoadAllAssetsAtPath("Assets/Sprite/Grounds.png").OfType<Sprite>().ToArray();
  stone=Crop("DesertBrick",new Rect(1008,902,70,70));moving=Crop("RuinsMoving",new Rect(16,607,140,36));sand=Crop("RuinsSand",new Rect(1090,732,80,73));
  spike=sprites.First(s=>s.name=="Grounds_9");flag=sprites.First(s=>s.name=="Grounds_17");
  player.transform.position=new Vector3(1.5f,1.2f,0);
  bg.name="Backgrounds_0";bg.color=Color.white;
  var importer=(TextureImporter)AssetImporter.GetAtPath("Assets/Sprite/DesertRuinsBackground.png");importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.maxTextureSize=2048;importer.SaveAndReimport();
  bg.sprite=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/DesertRuinsBackground.png");bg.sortingOrder=-100;
  foreach(var c in bg.GetComponents<Collider2D>())Object.DestroyImmediate(c);
  var fd=new SerializedObject(flow);fd.FindProperty("timeLimit").floatValue=360;fd.FindProperty("nextSceneName").stringValue="BossStage";fd.ApplyModifiedPropertiesWithoutUndo();
  Ground("01 Desert departure",0,10,0);Item("Mushroom",3,0.5f);Box(5,2.6f);Enemy(8,0);Coins(3,7,1.3f);
  Pit(10,24);Move(14,0.3f,2.7f,1.3f,1.2f);Move(20,1,2.7f,1.4f,1.5f);Coins(12,22,2.2f);
  Ground("02 Canyon camp",24,32,1);CheckpointAt(28,1);Box(30,3.8f);
  Pit(32,58);
  Platform("Lower canyon A",34,0,3.8f,0.5f,sand);Move(39,0.5f,3,1.1f,1.3f);Platform("Lower canyon B",44,0,3.8f,0.5f,sand);Move(49,0.8f,3,1.2f,1.6f);Platform("Lower canyon C",54,1,3.8f,0.5f,sand);
  Platform("Upper climb A",33,3,2.5f,0.5f,stone);Platform("Upper climb B",37,5,2.5f,0.5f,stone);Platform("Upper key balcony",41.5f,7,4,0.5f,stone);Move(47,6.8f,2.8f,1.4f,1.6f);Platform("Upper return",52,5,3,0.5f,stone);Elevator(55,3.6f,2.7f,2.3f);
  Ghost(47,9,5);Coins(34,42,8.3f);Item("Heart",41,7.5f);Enemy(44,0);
  Ground("03 Oasis checkpoint",58,66,1);CheckpointAt(61,1);Item("FireFlower",63,1.5f);Box(64,3.8f);
  Ground("04 Ruin gauntlet",66,88,0);TrapAt(70,0);TrapAt(82,0);Spikes(73,2);Spikes(79,2);Swing(76,2,0);Enemy(86,0);
  Platform("Ruin climb",68,2.5f,2.5f,0.5f,stone);Platform("Upper ruins west",72,4.5f,3,0.5f,stone);Move(77,4.5f,2.6f,1.3f,1.8f);Platform("Upper ruins east",82,4.5f,4,0.5f,stone);Platform("Ruin descent",86,2.5f,2.5f,0.5f,stone);Ghost(78,7,4);Coins(71,84,5.7f);
  Ground("05 Collapse rest",88,94,0);CheckpointAt(91,0);Box(92,2.8f);Item("Heart",89,0.5f);
  Pit(94,118);Fall(96,1);Fall(100,2.4f);Fall(104,4);Fall(108,2.4f);Fall(112,1);Move(115.5f,0.6f,2.5f,1,1.6f);Swing(106,6.5f,1.7f);Coins(95,116,5.2f);
  Ground("06 Tower checkpoint",118,126,1);CheckpointAt(121,1);Item("IceFlower",123,1.5f);
  Pit(126,145);Elevator(128,3,2.3f,1.7f);Platform("Tower west",132,5,3,0.6f,stone);Elevator(136,6.5f,2.5f,2.1f);Platform("Key tower",140.5f,9,3.5f,0.7f,stone);Move(144.5f,7,2.6f,1.1f,1.7f);Ghost(137,10,3.5f);Coins(128,141,10.2f);
  Ground("07 Final rest",147,154,4.5f);CheckpointAt(150,4.5f);Item("Heart",151,5);Box(152,7.2f);
  Pit(154,172);Move(157,4.5f,2.7f,1.5f,1.8f);Fall(162,5.2f);Move(167,4.8f,2.7f,1.6f,2);Swing(164,7.7f,0.8f);Coins(155,170,6.3f);
  Ground("08 Desert gate",172,184,4.5f);Enemy(175,4.5f);Gate(181,4.5f);Wall(-0.3f,0);Wall(184,4.5f);
  var gate=Object.FindAnyObjectByType<RuinsGate>();var gd=new SerializedObject(gate);var oldKey=gd.FindProperty("key").objectReferenceValue as GameObject;if(oldKey!=null)Object.DestroyImmediate(oldKey);
  gd.FindProperty("key").objectReferenceValue=null;gd.FindProperty("requiredKeys").intValue=3;
  var hud=new GameObject("Desert Keys",typeof(RectTransform),typeof(UnityEngine.UI.Text),typeof(UnityEngine.UI.Outline));hud.transform.SetParent(Object.FindAnyObjectByType<Canvas>().transform,false);var text=hud.GetComponent<UnityEngine.UI.Text>();text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");text.fontSize=24;text.color=Color.white;text.alignment=TextAnchor.MiddleCenter;text.raycastTarget=false;var rect=hud.GetComponent<RectTransform>();rect.anchorMin=rect.anchorMax=new Vector2(0.5f,1);rect.pivot=new Vector2(0.5f,1);rect.anchoredPosition=new Vector2(0,-20);rect.sizeDelta=new Vector2(250,45);gd.FindProperty("objectiveText").objectReferenceValue=text;gd.ApplyModifiedPropertiesWithoutUndo();
  Key(42,8,gate);Key(82,5.5f,gate);Key(140.5f,10.1f,gate);
  Sign(4,4,"DESERT RUINS");Sign(28,4.5f,"UPPER ROUTE: KEY");Sign(61,4.5f,"RUINS CROSSING");Sign(91,3.7f,"CRUMBLING BRIDGE");Sign(121,4.7f,"CLIMB THE TOWER");Sign(150,8.2f,"FINAL CROSSING");
  var follow=camera.GetComponent<CameraFollow>();if(follow==null)follow=camera.gameObject.AddComponent<CameraFollow>();var cd=new SerializedObject(follow);cd.FindProperty("target").objectReferenceValue=player.transform;cd.FindProperty("offset").vector3Value=new Vector3(2f,1.5f,-10);cd.FindProperty("background").objectReferenceValue=bg;cd.ApplyModifiedPropertiesWithoutUndo();camera.orthographicSize=5.5f;camera.transform.position=player.transform.position+new Vector3(2,1.5f,-10);

  EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("Desert Stage2 rebuilt: 184 units, layered routes, elevators, pendulums, collapsing bridge, three keys and five checkpoints -> BossStage.");
 }
 static void Elevator(float x,float top,float range,float speed){Move(x,top,2.7f,range,speed);var m=Object.FindObjectsByType<MovingPlatform>(FindObjectsSortMode.None).OrderBy(p=>Mathf.Abs(p.transform.position.x-x)).First();m.name="Vertical lift";var d=new SerializedObject(m);d.FindProperty("verticalMotion").boolValue=true;d.ApplyModifiedPropertiesWithoutUndo();}
 static void TrapAt(float x,float top){Trap(x);var t=Object.FindObjectsByType<RuinsFallingTrap>(FindObjectsSortMode.None).OrderBy(p=>Mathf.Abs(p.transform.position.x-x)).First();var d=new SerializedObject(t);d.FindProperty("landingHeight").floatValue=top+0.85f;d.ApplyModifiedPropertiesWithoutUndo();}
 static void Spikes(float x,float width){var o=Platform("Floor spikes",x,0.45f,width,0.45f,spike);o.layer=0;o.tag="Hazard";o.GetComponent<BoxCollider2D>().isTrigger=true;}
 static void Ghost(float x,float y,float radius){var o=Item("Ghost",x,y);var d=new SerializedObject(o.GetComponent<GhostAI>());d.FindProperty("detectionRange").floatValue=8;d.FindProperty("attackRange").floatValue=8;d.FindProperty("leashRadius").floatValue=radius;d.FindProperty("attackCooldown").floatValue=3.2f;d.ApplyModifiedPropertiesWithoutUndo();}
 static void Swing(float x,float y,float phase){var o=new GameObject("Swinging mace");o.transform.position=new Vector3(x,y,0);o.tag="Hazard";var r=o.AddComponent<SpriteRenderer>();r.sprite=Crop("DesertMace",new Rect(670,212,92,92));r.sharedMaterial=mat;r.sortingOrder=4;o.AddComponent<CircleCollider2D>().isTrigger=true;o.AddComponent<Rigidbody2D>();var d=new SerializedObject(o.AddComponent<DesertSwingTrap>());d.FindProperty("phase").floatValue=phase;d.ApplyModifiedPropertiesWithoutUndo();}
 static void Key(float x,float y,RuinsGate gate){var o=new GameObject("Desert Key");o.transform.position=new Vector3(x,y,0);var r=o.AddComponent<SpriteRenderer>();r.sprite=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/RuinsKeyIcon.asset");r.sharedMaterial=mat;r.sortingOrder=5;var c=o.AddComponent<BoxCollider2D>();c.size=new Vector2(0.7f,1);c.isTrigger=true;var d=new SerializedObject(o.AddComponent<RuinsKey>());d.FindProperty("gate").objectReferenceValue=gate;d.ApplyModifiedPropertiesWithoutUndo();}
 static Sprite Crop(string name,Rect rect){string path="Assets/Sprite/"+name+".asset";var s=AssetDatabase.LoadAssetAtPath<Sprite>(path);if(s!=null)return s;var tex=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Sprite/Grounds.png");s=Sprite.Create(tex,rect,new Vector2(0.5f,0.5f),100,0,SpriteMeshType.FullRect);s.name=name;AssetDatabase.CreateAsset(s,path);return s;}
 static GameObject Platform(string name,float x,float top,float width,float height,Sprite sprite){var o=new GameObject(name);o.layer=LayerMask.NameToLayer("Ground");o.transform.position=new Vector3(x,top-height/2,0);var r=o.AddComponent<SpriteRenderer>();r.sprite=sprite;r.sharedMaterial=mat;r.drawMode=SpriteDrawMode.Tiled;r.size=new Vector2(width,height);o.AddComponent<BoxCollider2D>().size=new Vector2(width,height);return o;}
 static void Ground(string n,float a,float b,float top){Platform(n,(a+b)/2,top,b-a,1,sand);}
 static GameObject Item(string name,float x,float y){var p=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/"+name+".prefab");if(p==null)return null;var o=(GameObject)PrefabUtility.InstantiatePrefab(p);o.transform.position=new Vector3(x,y,0);return o;}
 static void Enemy(float x,float top){var o=Item("Enemy",x,top+0.55f);var d=new SerializedObject(o.GetComponent<EnemyPatrol>());d.FindProperty("moveSpeed").floatValue=1.6f;d.ApplyModifiedPropertiesWithoutUndo();}
 static void Coins(float a,float b,float y){for(float x=a;x<=b;x+=1.5f)Item("Coin",x,y);}
 static void Box(float x,float y){Item("QuestionBlock",x,y);}
 static void Move(float x,float top,float width,float range,float speed){var o=Platform("Moving crossing",x,top,width,0.3f,moving);o.AddComponent<Rigidbody2D>().bodyType=RigidbodyType2D.Kinematic;var m=o.AddComponent<MovingPlatform>();var d=new SerializedObject(m);d.FindProperty("horizontalRange").floatValue=range;d.FindProperty("moveSpeed").floatValue=speed;d.ApplyModifiedPropertiesWithoutUndo();}
 static void Fall(float x,float top){var o=Platform("Crumbling step",x,top,2.2f,0.3f,stone);o.AddComponent<Rigidbody2D>().bodyType=RigidbodyType2D.Kinematic;var f=o.AddComponent<FallingPlatform>();var d=new SerializedObject(f);d.FindProperty("dropDelay").floatValue=0.65f;d.ApplyModifiedPropertiesWithoutUndo();}
 static void Pit(float a,float b){var o=Platform("Spike pit",(a+b)/2,-1.7f,b-a,0.5f,spike);o.tag="Hazard";o.layer=0;o.GetComponent<BoxCollider2D>().isTrigger=true;}
 static void Trap(float x){var o=Platform("Falling ruin block",x,6,1.5f,1.5f,stone);o.tag="Hazard";o.layer=0;o.GetComponent<BoxCollider2D>().isTrigger=true;o.AddComponent<Rigidbody2D>();o.AddComponent<RuinsFallingTrap>();}
 static void CheckpointAt(float x,float top){var o=new GameObject("Ruins Checkpoint");o.transform.position=new Vector3(x,top+1,0);var r=o.AddComponent<SpriteRenderer>();r.sprite=flag;r.sharedMaterial=mat;r.sortingOrder=2;var b=o.AddComponent<BoxCollider2D>();b.size=new Vector2(1,2);b.isTrigger=true;o.AddComponent<Checkpoint>();}
 static TextMesh Sign(float x,float y,string text){var o=new GameObject(text);o.transform.position=new Vector3(x,y,0);var t=o.AddComponent<TextMesh>();t.text=text;t.characterSize=0.16f;t.fontSize=32;t.anchor=TextAnchor.MiddleCenter;t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");o.GetComponent<MeshRenderer>().sharedMaterial=t.font.material;return t;}
 static void Wall(float x,float top){Platform("Boundary",x,top+5,0.4f,7,stone).GetComponent<SpriteRenderer>().enabled=false;}
 static void Gate(float x,float top){var o=Platform("Ruins Exit Gate",x,top+2.6f,2,2.6f,stone);o.GetComponent<BoxCollider2D>().isTrigger=true;var door=o.GetComponent<SpriteRenderer>();door.sprite=Crop("RuinsDoor",new Rect(1131,195,95,95));door.drawMode=SpriteDrawMode.Simple;o.transform.localScale=Vector3.one*2.6f;o.GetComponent<BoxCollider2D>().size=new Vector2(0.65f,1f);var gate=o.AddComponent<RuinsGate>();var label=Sign(x,top+3.2f,"FIND KEY");var key=Platform("Ruins Key",95,3.7f,0.6f,0.6f,Crop("RuinsKeyIcon",new Rect(1275,336,45,90)));key.GetComponent<SpriteRenderer>().drawMode=SpriteDrawMode.Simple;key.layer=0;key.GetComponent<BoxCollider2D>().isTrigger=true;var kd=new SerializedObject(key.AddComponent<RuinsKey>());kd.FindProperty("gate").objectReferenceValue=gate;kd.ApplyModifiedPropertiesWithoutUndo();var d=new SerializedObject(gate);d.FindProperty("flow").objectReferenceValue=flow;d.FindProperty("key").objectReferenceValue=key;d.FindProperty("label").objectReferenceValue=label;d.ApplyModifiedPropertiesWithoutUndo();}
}


