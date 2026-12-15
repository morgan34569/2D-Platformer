using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using Object=UnityEngine.Object;
public static class StageHudSetup
{
 [MenuItem("Tools/Stages/Install Stage And Key HUD #F10")]
 static void Apply()
 {
  if(EditorApplication.isPlaying)return;EditorSceneManager.SaveOpenScenes();string original=EditorSceneManager.GetActiveScene().path;
  string[] paths={"Assets/Scenes/SampleScene.unity","Assets/Scenes/Stage2.unity","Assets/Scenes/BossStage.unity"};
  for(int i=0;i<paths.Length;i++)
  {
   var scene=EditorSceneManager.OpenScene(paths[i]);var canvas=Object.FindAnyObjectByType<Canvas>();
   var lives=canvas.GetComponentsInChildren<Text>(true).First(t=>t.name=="LivesText");
   var head=canvas.GetComponentsInChildren<Image>(true).First(t=>t.name=="PlayerHeadIcon");
   var gate=Object.FindAnyObjectByType<RuinsGate>();
   var keyIcon=ImageAt(canvas,"KeyHeadIcon");keyIcon.sprite=AssetDatabase.LoadAllAssetsAtPath("Assets/Sprite/Objects.png").OfType<Sprite>().First(s=>s.name=="Objects_4");keyIcon.preserveAspect=true;keyIcon.raycastTarget=false;
   CopyBelow(keyIcon.rectTransform,head.rectTransform,54);keyIcon.rectTransform.sizeDelta=new Vector2(40,40);
   var count=TextAt(canvas,"KeyCountText",lives);CopyBelow(count.rectTransform,lives.rectTransform,54);count.rectTransform.sizeDelta=new Vector2(180,44);count.fontSize=28;count.text=gate!=null?$"× 0 / {gate.RequiredKeys}":"× 0";
   var stage=TextAt(canvas,"StageNumberText",lives);stage.text=i==2?"STAGE BOSS":"STAGE "+(i+1);stage.fontSize=28;stage.alignment=TextAnchor.MiddleCenter;
   var rect=stage.rectTransform;rect.anchorMin=rect.anchorMax=new Vector2(.5f,1);rect.pivot=new Vector2(.5f,1);rect.anchoredPosition=new Vector2(0,-20);rect.sizeDelta=new Vector2(260,44);
   var old=canvas.GetComponentsInChildren<Text>(true).FirstOrDefault(t=>t.name=="Desert Keys");if(old!=null)old.gameObject.SetActive(false);
   if(gate!=null){var gd=new SerializedObject(gate);gd.FindProperty("objectiveText").objectReferenceValue=null;gd.ApplyModifiedPropertiesWithoutUndo();}
   var hud=canvas.GetComponent<StageHud>();if(hud==null)hud=canvas.gameObject.AddComponent<StageHud>();var d=new SerializedObject(hud);d.FindProperty("stageText").objectReferenceValue=stage;d.FindProperty("keyCountText").objectReferenceValue=count;d.FindProperty("gate").objectReferenceValue=gate;d.FindProperty("stageNumber").intValue=i+1;d.ApplyModifiedPropertiesWithoutUndo();
   EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
  }
  EditorSceneManager.OpenScene(original);AssetDatabase.SaveAssets();System.IO.File.WriteAllText("Assets/StageHudSetupReport.txt","Installed stage number and key icon/count on SampleScene, Stage2, BossStage.");Debug.Log("Stage/key HUD installed.");
 }
 static Image ImageAt(Canvas canvas,string name){var r=canvas.GetComponentsInChildren<Image>(true).FirstOrDefault(x=>x.name==name);if(r!=null)return r;var o=new GameObject(name,typeof(RectTransform),typeof(Image));o.transform.SetParent(canvas.transform,false);return o.GetComponent<Image>();}
 static Text TextAt(Canvas canvas,string name,Text model){var r=canvas.GetComponentsInChildren<Text>(true).FirstOrDefault(x=>x.name==name);if(r==null){var o=new GameObject(name,typeof(RectTransform),typeof(Text),typeof(Outline));o.transform.SetParent(canvas.transform,false);r=o.GetComponent<Text>();}r.font=model.font;r.fontStyle=FontStyle.Bold;r.color=Color.white;r.alignment=TextAnchor.MiddleLeft;r.raycastTarget=false;r.horizontalOverflow=HorizontalWrapMode.Overflow;var outline=r.GetComponent<Outline>();outline.effectColor=new Color(0,0,0,.85f);outline.effectDistance=new Vector2(1.5f,-1.5f);return r;}
 static void CopyBelow(RectTransform target,RectTransform source,float offset){target.anchorMin=source.anchorMin;target.anchorMax=source.anchorMax;target.pivot=source.pivot;target.anchoredPosition=source.anchoredPosition+Vector2.down*offset;target.localScale=source.localScale;}
}
