#if UNITY_EDITOR
// Developed with AI assistance (OpenAI Codex). Editor-only recording; never included in game builds.
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Media;
using Unity.Collections;
using Object=UnityEngine.Object;
public static class GameplayCaptureMenu
{
 public const string Folder=@"C:/Users/morga/Documents/Codex/2026-10-24/midterm-exam-3d-game-basic-2026/gameplay-video";
 [MenuItem("Tools/Video/Inspect Recording Route %#F1")]
 static void Inspect()
 {
  if(EditorApplication.isPlaying)return;
  EditorSceneManager.SaveOpenScenes();string original=EditorSceneManager.GetActiveScene().path;var report=new StringBuilder();
  foreach(string scene in new[]{"SampleScene","Stage2","BossStage"})
  {
   EditorSceneManager.OpenScene("Assets/Scenes/"+scene+".unity");Physics2D.SyncTransforms();report.AppendLine("SCENE "+scene);
   foreach(var c in Object.FindObjectsByType<Collider2D>(FindObjectsInactive.Include,FindObjectsSortMode.None).OrderBy(c=>c.bounds.center.x))
   {
    if(c.gameObject.layer!=LayerMask.NameToLayer("Ground")&&c.GetComponent<Checkpoint>()==null&&c.GetComponent<RuinsKey>()==null&&c.GetComponent<PickupItem>()==null&&c.GetComponent<LevelGoal>()==null&&c.GetComponent<RuinsGate>()==null&&c.GetComponent<BossEncounterEntrance>()==null&&c.GetComponent<EnemyHealth>()==null)continue;
    Bounds b=c.bounds;
    report.AppendLine(c.name+" | "+c.transform.position.ToString("F2")+" | bounds "+b.min.ToString("F2")+" to "+b.max.ToString("F2")+" | "+string.Join(",",c.GetComponents<MonoBehaviour>().Where(x=>x!=null).Select(x=>x.GetType().Name))+" | trigger "+c.isTrigger);
   }
  }
  Directory.CreateDirectory(Folder);File.WriteAllText(Folder+"/route-audit.txt",report.ToString());EditorSceneManager.OpenScene(original);Debug.Log("Recording route inspected.");
 }
 [MenuItem("Tools/Video/Record Capture Test %#&F8")]
 static void Test()
 {
  if(EditorApplication.isPlaying)return;
  ConfigureView();EditorSceneManager.SaveOpenScenes();EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
  EditorApplication.playModeStateChanged+=Ready;EditorApplication.isPlaying=true;
 }
 public static void ConfigureView()
 {
  try {
   var assembly=typeof(Editor).Assembly;var sizesType=assembly.GetType("UnityEditor.GameViewSizes");
   var singleton=typeof(ScriptableSingleton<>).MakeGenericType(sizesType).GetProperty("instance",System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.FlattenHierarchy).GetValue(null);
   var groupType=assembly.GetType("UnityEditor.GameViewSizeGroupType");
   var group=sizesType.GetMethod("GetGroup").Invoke(singleton,new[]{Enum.Parse(groupType,"Standalone")});
   var gt=group.GetType();int index=(int)gt.GetMethod("GetBuiltinCount").Invoke(group,null)+(int)gt.GetMethod("GetCustomCount").Invoke(group,null);
   var sizeType=assembly.GetType("UnityEditor.GameViewSize");var mode=assembly.GetType("UnityEditor.GameViewSizeType");
   var size=Activator.CreateInstance(sizeType,new object[]{Enum.Parse(mode,"FixedResolution"),1280,720,"Gameplay 720p"});
   gt.GetMethod("AddCustomSize").Invoke(group,new[]{size});
   var view=EditorWindow.GetWindow(assembly.GetType("UnityEditor.GameView"));
   view.GetType().GetProperty("selectedSizeIndex",System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).SetValue(view,index);
   view.Focus();
  } catch(Exception e){Debug.LogWarning("Recording view: "+e.Message);}
 }
 static void Ready(PlayModeStateChange state)
 {
  if(state!=PlayModeStateChange.EnteredPlayMode)return;EditorApplication.playModeStateChanged-=Ready;
  EditorApplication.delayCall+=()=>new GameObject("Editor Gameplay Capture").AddComponent<GameplayCapture>().Begin("capture-test",8);
 }
}
public class GameplayCapture:MonoBehaviour
{
 MediaEncoder encoder;RenderTexture capture,scaled;Texture2D texture;bool recording;int frames;float seconds;string path;
 public void Begin(string name,float duration)
 {
  DontDestroyOnLoad(gameObject);Directory.CreateDirectory(GameplayCaptureMenu.Folder);path=GameplayCaptureMenu.Folder+"/"+name+".mp4";seconds=duration;
  var video=new VideoTrackAttributes{frameRate=new MediaRational(30),width=1280,height=720,includeAlpha=false};
  var audio=new AudioTrackAttributes{sampleRate=new MediaRational(AudioSettings.outputSampleRate),channelCount=2,language="en"};
  encoder=new MediaEncoder(path,video,audio);
  scaled=new RenderTexture(1280,720,0,RenderTextureFormat.ARGB32);scaled.Create();texture=new Texture2D(1280,720,TextureFormat.RGBA32,false);
  Time.captureFramerate=30;AudioRenderer.Start();recording=true;StartCoroutine(Capture());
 }
 IEnumerator Capture()
 {
  while(recording)
  {
   yield return new WaitForEndOfFrame();
   if(!recording||encoder==null)yield break;
   if(capture==null||capture.width!=Screen.width||capture.height!=Screen.height){if(capture!=null){capture.Release();Destroy(capture);}capture=new RenderTexture(Screen.width,Screen.height,0,RenderTextureFormat.ARGB32);capture.Create();}
   ScreenCapture.CaptureScreenshotIntoRenderTexture(capture);Graphics.Blit(capture,scaled,new Vector2(1,-1),new Vector2(0,1));
   var old=RenderTexture.active;RenderTexture.active=scaled;texture.ReadPixels(new Rect(0,0,1280,720),0,0,false);texture.Apply(false,false);RenderTexture.active=old;
   encoder.AddFrame(texture);
   if(frames==60)File.WriteAllBytes(GameplayCaptureMenu.Folder+"/capture-preview.png",texture.EncodeToPNG());
   int n=AudioRenderer.GetSampleCountForCaptureFrame()*2;
   if(n>0){using(var samples=new NativeArray<float>(n,Allocator.Temp)){AudioRenderer.Render(samples);encoder.AddSamples(samples);}}
   frames++;
   if(frames%30==0)File.WriteAllText(GameplayCaptureMenu.Folder+"/recording-status.txt",SceneManager.GetActiveScene().name+" | "+(frames/30)+"s | "+path);
   if(frames>=seconds*30){Finish();EditorApplication.isPlaying=false;}
  }
 }
 public void Finish()
 {
  if(!recording)return;recording=false;AudioRenderer.Stop();Time.captureFramerate=0;encoder.Dispose();encoder=null;
  File.WriteAllText(GameplayCaptureMenu.Folder+"/capture-result.txt",path+"\nFrames: "+frames+"\nDuration: "+(frames/30f));
  Debug.Log("Saved video: "+path);
 }
 void OnDestroy(){Finish();if(capture!=null)capture.Release();if(scaled!=null)scaled.Release();if(texture!=null)Destroy(texture);}
}

#endif

