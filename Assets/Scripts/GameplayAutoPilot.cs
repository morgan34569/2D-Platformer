#if UNITY_EDITOR
// Developed with AI assistance (OpenAI Codex). Temporary scripted input for a genuine physics-based demonstration.
// No teleportation, invulnerability, extra lives, unlocks, or direct enemy damage is used.
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;
using Object=UnityEngine.Object;
[DefaultExecutionOrder(10000)]
public class GameplayAutoPilot:MonoBehaviour
{
 class Stop { public string platform,caption;public float x,dwell;public bool bump,drop;public Stop(string p,float px=0,string c="",float d=.12f,bool b=false,bool fall=false){platform=p;x=px;caption=c;dwell=d;bump=b;drop=fall;} }
 readonly BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
 List<Stop> route; int index; string currentScene;PlayerMovement player;Rigidbody2D body;Collider2D box;PlayerPowerUp power;PlayerShoot shoot;
 FieldInfo horizontal,jump,remaining,facing;MethodInfo movementTick;
 float atTarget=-1,lastJump=-10,nextShot,sceneStart,lastStatus,lastDeath,lastX;int deaths;bool dropDone;
 TMP_Text caption;float finishedAt=-1;GameplayCapture recording;Vector2 lastPosition;
 public void Begin(bool capture)
 {
  Application.runInBackground=true;Time.timeScale=1;DontDestroyOnLoad(gameObject);if(capture){recording=gameObject.AddComponent<GameplayCapture>();recording.Begin("full-gameplay",600);}
  SceneManager.sceneLoaded+=Loaded;AdoptScene();
 }
 void Loaded(Scene s,LoadSceneMode m){AdoptScene();}
 void AdoptScene()
 {
  currentScene=SceneManager.GetActiveScene().name;index=0;atTarget=-1;sceneStart=Time.time;finishedAt=-1;dropDone=false;
  player=Object.FindAnyObjectByType<PlayerMovement>();if(player==null)return;
  body=player.GetComponent<Rigidbody2D>();box=player.GetComponent<Collider2D>();power=player.GetComponent<PlayerPowerUp>();shoot=player.GetComponent<PlayerShoot>();
  player.enabled=false;shoot.enabled=false;
  horizontal=typeof(PlayerMovement).GetField("horizontalInput",flags);jump=typeof(PlayerMovement).GetField("jumpRequested",flags);remaining=typeof(PlayerMovement).GetField("jumpsRemaining",flags);
  facing=typeof(PlayerMovement).GetField("<FacingDirection>k__BackingField",flags);movementTick=typeof(PlayerMovement).GetMethod("FixedUpdate",flags);
  player.GetComponent<PlayerRespawn>().Respawned+=Respawned;
  route=BuildRoute(currentScene);CreateCaption();
  File.AppendAllText(GameplayCaptureMenu.Folder+"/play-events.txt",currentScene+" start\n");
 }
 void Respawned()
 {
  deaths++;lastDeath=Time.time;atTarget=-1;
  if(currentScene=="SampleScene"&&index<route.Count&&route[index].drop){dropDone=true;index++;return;}
  // Resume at the latest reached checkpoint, using the unchanged respawn system.
  int nearest=0;float best=float.MaxValue;
  for(int i=0;i<route.Count;i++){Vector2 p=Target(route[i]);float d=Vector2.Distance(p,body.position);if(d<best){best=d;nearest=i;}}
  index=Mathf.Max(0,nearest);File.AppendAllText(GameplayCaptureMenu.Folder+"/play-events.txt",currentScene+" respawn "+body.position+" route "+index+"\n");
 }
 void CreateCaption()
 {
  var canvas=Object.FindAnyObjectByType<Canvas>();if(canvas==null)return;
  var obj=new GameObject("Recording Caption",typeof(RectTransform),typeof(TextMeshProUGUI));obj.transform.SetParent(canvas.transform,false);
  caption=obj.GetComponent<TextMeshProUGUI>();caption.font=TMP_Settings.defaultFontAsset;caption.fontSize=20;caption.fontStyle=FontStyles.Bold;caption.color=Color.white;
  caption.outlineColor=Color.black;caption.outlineWidth=.25f;caption.alignment=TextAlignmentOptions.Center;caption.raycastTarget=false;
  caption.rectTransform.anchorMin=new Vector2(0,0);caption.rectTransform.anchorMax=new Vector2(1,0);caption.rectTransform.pivot=new Vector2(.5f,0);caption.rectTransform.anchoredPosition=new Vector2(0,18);caption.rectTransform.sizeDelta=new Vector2(-40,40);
 }
 List<Stop> BuildRoute(string scene)
 {
  if(scene=="SampleScene")return new List<Stop>{
   new Stop("Tiles_20",-17.24f,"STAGE 1  |  Automated inputs / original game physics",.3f),
   new Stop("Tiles_20",-16.45f,"Ice flower: growth, blue aura and ice shots",.2f),new Stop("Tiles_20",-15.71f,"Fire flower: growth, aura and fireballs",.2f),new Stop("Tiles_20",-14.9f,"Mushroom power-up",.3f),
   new Stop("Grounds_23 (1)",0,"Double jump / heart pickup adds a life"),
   new Stop("Grounds_5",-7.88f,"Question block / aerial route",.05f),
   new Stop("Tiles_20 (3)",.5f,"Flying ghost enemy and air projectiles"),
   new Stop("Tiles_20 (6)",8.79f,"Activate checkpoint flag",1.3f),new Stop("Tiles_20 (6)",10.9f,"Fall / lose a life / return to checkpoint",0,false,true),
   new Stop("Grounds_23 (6)",0,"Ice platforms reset after respawn"),new Stop("Grounds_23 (5)"),new Stop("Grounds_23 (7)"),new Stop("Grounds_23 (8)"),
   new Stop("Tiles_20 (8)",26.1f,"Jump over hazards"),new Stop("Tiles_20 (10)",0,"Moving platforms"),new Stop("Tiles_20 (11)",43.3f),new Stop("Grounds_23 (10)"),new Stop("Tiles_20 (12)",56.5f),new Stop("Grounds_23 (12)"),new Stop("Grounds_23 (11)",73.4f,"Stage clear / transition to Stage 2")};
  if(scene=="Stage2")return new List<Stop>{
   new Stop("01 Desert departure",4.5f,"STAGE 2  |  Desert ruins / collect three keys",1),new Stop("01 Desert departure",8.4f,"Jump on enemies"),
   new Stop("Seesaw - Moving crossing",13.42f,"Tilting seesaw platforms",.3f),new Stop("Seesaw - Moving crossing (1)"),new Stop("02 Canyon camp",29f),
   new Stop("Upper climb A"),new Stop("Seesaw - Moving crossing (2)"),new Stop("Upper key balcony",41.5f,"Upper route / heart pickup"),new Stop("Seesaw - Moving crossing",47f,"First key / bee dive attack",.8f),
   new Stop("Seesaw - Moving crossing (3)"),new Stop("03 Oasis checkpoint",63.64f,"Checkpoint saves progress",1),new Stop("03 Oasis checkpoint",64.3f,"Fire flower pickup",.5f),
   new Stop("Vertical elevator - final tower (1)",0,"Vertical moving platform",1),new Stop("04 Ruin gauntlet",76.1f,"Second key / falling traps",.5f),new Stop("05 Collapse rest",92f),
   new Stop("Seesaw - Crumbling step",96f),new Stop("Seesaw - Crumbling step",104f),new Stop("Crumbling step",108f,"Collapsing platforms"),new Stop("Seesaw - Moving crossing",115.5f),
   new Stop("06 Tower checkpoint",123.88f,"Second checkpoint",1),new Stop("06 Tower checkpoint",124.6f,"Ice flower / slow and blue enemy tint",.6f),
   new Stop("Seesaw - Vertical lift",128f),new Stop("Tower west",132f),new Stop("Seesaw - Vertical lift",136f),new Stop("Key tower",140.5f,"Third key unlocks the exit",.8f),
   new Stop("Vertical elevator - final tower",0,"Vertical platform"),new Stop("07 Final rest",150.1f,"Heart pickup",.5f),new Stop("Seesaw - Moving crossing",157f),new Stop("Disappearing - Crumbling step",162f,"Disappearing platform"),new Stop("Seesaw - Moving crossing",167f),new Stop("08 Desert gate",175f),new Stop("08 Desert gate",182f,"All keys collected / enter portal")};
  return new List<Stop>{new Stop("Entrance Floor",-10f,"BOSS STAGE  |  Entrance and preparation",.6f),new Stop("Entrance Floor",-8f),new Stop("Entrance Step Left",-5f,"Patrolling enemies / stomp or shoot"),new Stop("Entrance Floor",-.5f),new Stop("Entrance Step Right",3.1f),new Stop("Entrance Floor",8f),new Stop("Entrance Floor",12.8f,"Enter the boss arena"),new Stop("Grounds_33",14.7f,"Boss power-up",.5f)};
 }
 Collider2D Platform(Stop stop)
 {
  return Object.FindObjectsByType<Collider2D>(FindObjectsSortMode.None).Where(c=>c.name==stop.platform&&!c.isTrigger).OrderBy(c=>Mathf.Abs(c.bounds.center.x-(stop.x==0?c.bounds.center.x:stop.x))).FirstOrDefault();
 }
 Vector2 Target(Stop stop){var c=Platform(stop);return c!=null?new Vector2(stop.x==0?c.bounds.center.x:stop.x,c.bounds.max.y):new Vector2(stop.x,body!=null?body.position.y:0);}
 void Update()
 {
  if(Time.timeScale!=0){finishedAt=-1;return;}
  if(finishedAt<0)finishedAt=Time.realtimeSinceStartup;
  if(Time.realtimeSinceStartup-finishedAt<1.2f)return;
  var flow=Object.FindAnyObjectByType<GameFlowManager>();
  if(flow!=null&&flow.Lives>0&&currentScene!="BossStage"){flow.NextStage();return;}
  if(recording!=null)recording.Finish();
  File.AppendAllText(GameplayCaptureMenu.Folder+"/play-events.txt","END "+currentScene+" lives "+(flow!=null?flow.Lives:0)+"\n");
  EditorApplication.isPlaying=false;
 }
 void FixedUpdate()
 {
  if(player==null)return;if(currentScene!=SceneManager.GetActiveScene().name){AdoptScene();return;}
  if(Time.timeScale==0)return;
  float axis=0;bool doJump=false;
  if(currentScene=="BossStage"&&Object.FindAnyObjectByType<BossController>()!=null&&body.position.x>13.3f)BossControls(ref axis,ref doJump);
  else if(index<route.Count)
  {
   var stop=route[index];var platform=Platform(stop);Vector2 target=Target(stop);Bounds b=box.bounds;float feet=b.min.y;
   var hit=Physics2D.BoxCast(new Vector2(b.center.x,feet+.06f),new Vector2(b.size.x*.65f,.05f),0,Vector2.down,.18f,LayerMask.GetMask("Ground"));
   bool grounded=hit.collider!=null&&Mathf.Abs(body.linearVelocity.y)<.2f;float dx=target.x-b.center.x;
   if(caption!=null&&stop.caption!="")caption.text=stop.caption;
   bool arrived=Mathf.Abs(dx)<.35f&&grounded&&Mathf.Abs(feet-target.y)<.45f;
   if(stop.drop&&!dropDone)
   {
    axis=1;if(body.position.x>target.x)axis=0;
    if(Time.time-lastDeath<1){dropDone=true;index++;}
   }
   else if(stop.drop&&dropDone){index++;}
   else if(arrived)
   {
    if(atTarget<0){atTarget=Time.time;if(stop.bump){doJump=true;lastJump=Time.time;}}
    if(platform.GetComponent<FallingPlatform>()!=null||Time.time-atTarget>stop.dwell){index++;atTarget=-1;File.AppendAllText(GameplayCaptureMenu.Folder+"/play-events.txt",currentScene+" reached "+index+" "+stop.platform+"\n");}
   }
   else
   {
    axis=Mathf.Clamp(dx*2,-1,1);
    if(grounded&&Time.time-lastJump>.28f)
    {
     bool same=hit.collider==platform;
     float edge=axis>=0?hit.collider.bounds.max.x:hit.collider.bounds.min.x;
     bool nearEdge=Mathf.Abs(edge-b.center.x)<.85f;
     if(!same&&(nearEdge||target.y>feet+.35f&&Mathf.Abs(dx)<4.8f))doJump=true;
     if(same&&target.y>feet+.5f)doJump=true;
    }
    else if(!grounded&&(int)remaining.GetValue(player)==1&&Time.time-lastJump>.38f&&body.linearVelocity.y<.7f)
    {
     if(target.y>feet+.35f||Mathf.Abs(dx)>3.5f)doJump=true;
    }
    if(!grounded&&body.linearVelocity.y<0&&Mathf.Abs(dx)<.6f&&hit.collider==null){}
    if(!grounded&&(int)remaining.GetValue(player)==1&&Time.time-lastJump>.65f&&Mathf.Abs(dx)>.7f&&body.linearVelocity.y<1)doJump=true;
    if(target.y>feet+1.5f&&Mathf.Abs(dx)<3.8f)axis=0;
    if(doJump)lastJump=Time.time;
   }
   // Keep shooting genuine projectiles at nearby enemies when a flower is equipped.
   var enemy=Object.FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None).Where(e=>Mathf.Abs(e.transform.position.x-body.position.x)<9&&Mathf.Abs(e.transform.position.y-body.position.y)<1.5f).OrderBy(e=>Mathf.Abs(e.transform.position.x-body.position.x)).FirstOrDefault();
   if(enemy!=null&&Time.time>=nextShot)Shoot(Mathf.Sign(enemy.transform.position.x-body.position.x));
  }
  if(doJump)File.AppendAllText(GameplayCaptureMenu.Folder+"/play-events.txt","JUMP "+index+" pos "+body.position+" vy "+body.linearVelocity.y+" remaining "+remaining.GetValue(player)+"\n");
  Drive(axis,doJump);
  if(Time.time-lastStatus>.5f)
  {
   lastStatus=Time.time;File.AppendAllText(GameplayCaptureMenu.Folder+"/movement-trace.txt",index+" "+body.position+" v "+body.linearVelocity+" remaining "+remaining.GetValue(player)+"\n");File.WriteAllText(GameplayCaptureMenu.Folder+"/autoplay-status.txt",currentScene+" waypoint "+index+"/"+route.Count+" position "+body.position+" velocity "+body.linearVelocity+" jumps "+remaining.GetValue(player)+" deaths "+deaths+" time "+Time.time+" fire "+power.CanShootFireballs+" ice "+power.CanShootIce+" target "+(index<route.Count?Target(route[index]).ToString():"boss"));
  }
 }
 void Drive(float axis,bool request)
 {
  horizontal.SetValue(player,axis);jump.SetValue(player,request);
  if(Mathf.Abs(axis)>.05f){float sign=Mathf.Sign(axis);facing.SetValue(player,sign);player.GetComponent<SpriteRenderer>().flipX=sign<0;}
  movementTick.Invoke(player,null);
 }
 void Shoot(float direction)
 {
  if(Time.time<nextShot||!power.CanShootFireballs&&!power.CanShootIce)return;
  string field=power.CanShootIce?"iceProjectilePrefab":"fireballPrefab";var prefab=(GameObject)typeof(PlayerShoot).GetField(field,flags).GetValue(shoot);
  var point=(Transform)typeof(PlayerShoot).GetField("firePoint",flags).GetValue(shoot);if(prefab==null||point==null)return;
  var local=point.localPosition;local.x=Mathf.Abs(local.x)*direction;var obj=Object.Instantiate(prefab,player.transform.TransformPoint(local),Quaternion.identity);
  if(power.CanShootIce)obj.GetComponent<IceProjectile>().Launch(direction);else obj.GetComponent<FireballProjectile>().Launch(direction);
  player.GetComponent<Animator>()?.SetTrigger("Shoot");GameAudio.Play(GameSound.Shot);nextShot=Time.time+.4f;
 }
 void BossControls(ref float axis,ref bool request)
 {
  var boss=Object.FindAnyObjectByType<BossController>();if(boss==null||boss.IsDefeated)return;
  var ground=box.bounds.min.y;bool grounded=Mathf.Abs(body.linearVelocity.y)<.1f;
  if(caption!=null)caption.text=boss.CurrentHealth>5?"Boss patrol / fire shots / breath / charge":"Half health: high jump, slam and falling hazards";
  if(!power.CanShootFireballs&&!power.CanShootIce)
  {
   var pickup=Object.FindObjectsByType<PickupItem>(FindObjectsSortMode.None).Where(p=>{int v=(int)typeof(PickupItem).GetField("itemType",flags).GetValue(p);return v==1||v==4;}).OrderBy(p=>Vector2.Distance(p.transform.position,body.position)).FirstOrDefault();
   float target=pickup!=null?pickup.transform.position.x:boss.transform.position.x;
   axis=Mathf.Clamp((target-body.position.x)*2,-1,1);
   if(grounded&&Mathf.Abs(target-body.position.x)<3&&Time.time-lastJump>.8f){request=true;lastJump=Time.time;}
  }
  else
  {
   float side=body.position.x<boss.transform.position.x?-1:1;
   float target=Mathf.Clamp(boss.transform.position.x+side*9,15.5f,37);
   axis=Mathf.Clamp((target-body.position.x)*1.5f,-1,1);
   float elapsed=Time.time-sceneStart;
   if(elapsed>12&&boss.CurrentHealth>5||elapsed>24&&boss.CurrentHealth<=5)Shoot(Mathf.Sign(boss.transform.position.x-body.position.x));
   bool breath=Object.FindObjectsByType<BossPatternHazard>(FindObjectsSortMode.None).Any(p=>p.name=="Boss Flame Breath"&&Mathf.Abs(p.transform.position.x-body.position.x)<8);
   bool danger=breath||Object.FindObjectsByType<BossProjectile>(FindObjectsSortMode.None).Any(p=>Mathf.Abs(p.transform.position.x-body.position.x)<4);
   if(grounded&&(danger||Mathf.Abs(boss.transform.position.x-body.position.x)<4)&&Time.time-lastJump>.8f){request=true;lastJump=Time.time;}
  }
 }
 void OnDestroy(){SceneManager.sceneLoaded-=Loaded;if(player!=null){player.enabled=true;if(shoot!=null)shoot.enabled=true;}}
}
public static class GameplayAutoPilotMenu
{
 [MenuItem("Tools/Video/Record Full Gameplay %#F11")]
 static void Record(){Start(true);}
 [MenuItem("Tools/Video/Rehearse Gameplay %#F12")]
 static void Rehearse(){Start(false);}
 public static void Start(bool capture)
 {
  if(EditorApplication.isPlaying)return;
  EditorApplication.isPaused=false;
  GameplayCaptureMenu.ConfigureView();EditorSceneManager.SaveOpenScenes();EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
  EditorApplication.playModeStateChanged+=Ready;
  SessionState.SetBool("CaptureFullGameplay",capture);EditorApplication.isPlaying=true;
 }
 static void Ready(PlayModeStateChange state)
 {
  if(state!=PlayModeStateChange.EnteredPlayMode)return;EditorApplication.playModeStateChanged-=Ready;
  EditorApplication.delayCall+=()=>{Directory.CreateDirectory(GameplayCaptureMenu.Folder);File.WriteAllText(GameplayCaptureMenu.Folder+"/play-events.txt","");File.WriteAllText(GameplayCaptureMenu.Folder+"/movement-trace.txt","");new GameObject("Temporary Demo Input").AddComponent<GameplayAutoPilot>().Begin(SessionState.GetBool("CaptureFullGameplay",false));};
 }
}
[InitializeOnLoad]
public static class CaptureAutomationBridge
{
 static double next;
 static CaptureAutomationBridge(){EditorApplication.update+=Tick;}
 static void Tick()
 {
  if(EditorApplication.timeSinceStartup<next)return;next=EditorApplication.timeSinceStartup+.5;
  string path=GameplayCaptureMenu.Folder+"/capture-command.txt";if(!File.Exists(path))return;
  string token=File.ReadAllText(path);if(SessionState.GetString("CaptureCommand","")==token)return;
  SessionState.SetString("CaptureCommand",token);
  if(token.StartsWith("stop")){EditorApplication.isPlaying=false;return;}
  if(EditorApplication.isCompiling||EditorApplication.isPlayingOrWillChangePlaymode)return;
  if(token.StartsWith("rehearse"))GameplayAutoPilotMenu.Start(false);
  if(token.StartsWith("record"))GameplayAutoPilotMenu.Start(true);
 }
}
#endif
