// Developed with AI assistance (OpenAI Codex).
using System.Linq;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object=UnityEngine.Object;
public static class ResultScreenSetup
{
    private static TMP_FontAsset font;
    private static Color muted=new Color(.62f,.7f,.81f);
    [MenuItem("Tools/Stages/Install Rated Result Screens")]
    private static void Apply()
    {
        if(EditorApplication.isPlaying)return;
        EditorSceneManager.SaveOpenScenes();string original=EditorSceneManager.GetActiveScene().path;
        font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        var report=new StringBuilder();
        foreach(var path in new[]{"Assets/Scenes/SampleScene.unity","Assets/Scenes/Stage2.unity","Assets/Scenes/BossStage.unity"})
        {
            var scene=EditorSceneManager.OpenScene(path);var flow=Object.FindAnyObjectByType<GameFlowManager>();var data=new SerializedObject(flow);
            foreach(string property in new[]{"clearPanel","gameOverPanel"})
            {var old=data.FindProperty(property).objectReferenceValue as GameObject;if(old!=null)Object.DestroyImmediate(old);}
            var previous=scene.GetRootGameObjects().FirstOrDefault(x=>x.name=="Result Canvas");if(previous!=null)Object.DestroyImmediate(previous);
            var root=new GameObject("Result Canvas",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            var canvas=root.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=100;
            var scaler=root.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1280,720);scaler.matchWidthOrHeight=.5f;
            var clear=MakePanel(root.transform,flow,true,string.IsNullOrEmpty(data.FindProperty("nextSceneName").stringValue));
            var over=MakePanel(root.transform,flow,false,false);
            data.FindProperty("clearPanel").objectReferenceValue=clear.gameObject;data.FindProperty("gameOverPanel").objectReferenceValue=over.gameObject;
            data.FindProperty("clearResultView").objectReferenceValue=clear;data.FindProperty("gameOverResultView").objectReferenceValue=over;
            int budget=Object.FindObjectsByType<PickupItem>(FindObjectsInactive.Include,FindObjectsSortMode.None).Sum(x=>{var d=new SerializedObject(x);return d.FindProperty("itemType").enumValueIndex==(int)PickupType.Coin?d.FindProperty("scoreValue").intValue:0;});
            budget+=Object.FindObjectsByType<EnemyHealth>(FindObjectsInactive.Include,FindObjectsSortMode.None).Length*200;
            budget+=Object.FindObjectsByType<BossController>(FindObjectsInactive.Include,FindObjectsSortMode.None).Length*2000;
            int one=Mathf.Max(100,Mathf.CeilToInt(budget*.25f/100)*100),two=Mathf.Max(one+100,Mathf.CeilToInt(budget*.5f/100)*100),three=Mathf.Max(two+100,Mathf.CeilToInt(budget*.75f/100)*100);
            data.FindProperty("oneStarScore").intValue=one;data.FindProperty("twoStarScore").intValue=two;data.FindProperty("threeStarScore").intValue=three;
            data.ApplyModifiedPropertiesWithoutUndo();
            clear.gameObject.SetActive(false);over.gameObject.SetActive(false);
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            report.AppendLine($"{scene.name}: score targets {one} / {two} / {three}, score budget {budget}; clear and game-over buttons wired.");
        }
        EditorSceneManager.OpenScene(original);AssetDatabase.SaveAssets();
        System.IO.File.WriteAllText("Assets/ResultScreenSetupReport.txt",report.ToString());Debug.Log("Rated stage results and manual retry installed.");
    }
    private static LevelResultView MakePanel(Transform parent,GameFlowManager flow,bool clear,bool final)
    {
        var overlay=Image(clear?"GameClearPanel":"GameOverPanel",parent,new Color(.015f,.025f,.055f,.9f));Stretch(overlay.rectTransform);
        var group=overlay.gameObject.AddComponent<CanvasGroup>();var view=overlay.gameObject.AddComponent<LevelResultView>();
        var shadow=Image("Card Shadow",overlay.transform,new Color(0,0,0,.4f));Box(shadow.rectTransform,Vector2.down*9,new Vector2(658,578));
        var card=Image("Result Card",overlay.transform,new Color(.055f,.09f,.15f));Box(card.rectTransform,Vector2.zero,new Vector2(650,570));
        var accent=Image("Top Accent",card.transform,clear?new Color(1,.76f,.19f):new Color(1,.32f,.38f));Box(accent.rectTransform,new Vector2(0,283),new Vector2(650,4));
        var stage=Text("Result Stage",card.transform,"STAGE RESULT",16,new Vector2(0,236),new Vector2(560,28),muted);
        stage.characterSpacing=5;
        var heading=Text("Result Heading",card.transform,clear?"STAGE CLEAR!":"GAME OVER",44,new Vector2(0,184),new Vector2(610,70),clear?Color.white:new Color(1,.4f,.43f));heading.fontStyle=FontStyles.Bold;
        ResultStar[] stars=new ResultStar[clear?3:0];
        if(clear)for(int i=0;i<3;i++)
        {
            var obj=new GameObject("Star "+(i+1),typeof(RectTransform),typeof(CanvasRenderer),typeof(ResultStar));obj.transform.SetParent(card.transform,false);
            stars[i]=obj.GetComponent<ResultStar>();stars[i].color=new Color(.23f,.3f,.4f);stars[i].raycastTarget=false;
            float size=i==1?108:90;Box(stars[i].rectTransform,new Vector2((i-1)*120,i==1?93:82),new Vector2(size,size));
        }
        else Text("Defeat Hint",card.transform,"Take a breath. Try again.",24,new Vector2(0,90),new Vector2(560,70),muted);
        var caption=Text("Stage Score Caption",card.transform,"STAGE SCORE",14,new Vector2(0,9),new Vector2(560,26),muted);caption.characterSpacing=3;
        var score=Text("Stage Score Value",card.transform,"0",42,new Vector2(0,-32),new Vector2(560,60),Color.white);score.fontStyle=FontStyles.Bold;
        var total=Text("Total Score Value",card.transform,"TOTAL SCORE   0",18,new Vector2(0,-84),new Vector2(560,34),muted);
        var detail=Text("Result Detail",card.transform,clear?"Earn points for up to three stars":"Start again from Stage 1",15,new Vector2(0,-123),new Vector2(580,34),muted);
        var face=Image("Action Button",card.transform,clear?new Color(1,.76f,.19f):new Color(.83f,.19f,.28f));Box(face.rectTransform,new Vector2(0,-204),new Vector2(440,66));
        var button=face.gameObject.AddComponent<Button>();button.targetGraphic=face;var colors=button.colors;colors.highlightedColor=new Color(1,1,.92f);colors.pressedColor=new Color(.76f,.76f,.76f);button.colors=colors;
        var label=Text("Action Label",face.transform,clear?(final?"PLAY AGAIN":"NEXT STAGE"):"RETRY",23,Vector2.zero,new Vector2(420,60),clear?new Color(.08f,.1f,.15f):Color.white);label.fontStyle=FontStyles.Bold;label.characterSpacing=2;
        if(clear&&!final)UnityEventTools.AddPersistentListener(button.onClick,flow.NextStage);else UnityEventTools.AddPersistentListener(button.onClick,flow.RestartLevel);
        var data=new SerializedObject(view);
        Assign(data,"heading",heading);Assign(data,"stageLabel",stage);Assign(data,"stageScoreLabel",score);Assign(data,"totalScoreLabel",total);Assign(data,"detailLabel",detail);Assign(data,"buttonLabel",label);Assign(data,"card",card.rectTransform);Assign(data,"group",group);Assign(data,"actionButton",button);
        var array=data.FindProperty("stars");array.arraySize=stars.Length;for(int i=0;i<stars.Length;i++)array.GetArrayElementAtIndex(i).objectReferenceValue=stars[i];data.ApplyModifiedPropertiesWithoutUndo();return view;
    }
    private static void Assign(SerializedObject data,string name,Object value)=>data.FindProperty(name).objectReferenceValue=value;
    private static Image Image(string name,Transform parent,Color color)
    {var obj=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(Image));obj.transform.SetParent(parent,false);var image=obj.GetComponent<Image>();image.color=color;return image;}
    private static TMP_Text Text(string name,Transform parent,string value,float size,Vector2 pos,Vector2 dimensions,Color color)
    {var obj=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(TextMeshProUGUI));obj.transform.SetParent(parent,false);var text=obj.GetComponent<TextMeshProUGUI>();text.font=font;text.text=value;text.fontSize=size;text.color=color;text.alignment=TextAlignmentOptions.Center;text.textWrappingMode=TextWrappingModes.NoWrap;text.overflowMode=TextOverflowModes.Overflow;text.raycastTarget=false;Box(text.rectTransform,pos,dimensions);return text;}
    private static void Box(RectTransform r,Vector2 p,Vector2 size){r.anchorMin=r.anchorMax=new Vector2(.5f,.5f);r.pivot=new Vector2(.5f,.5f);r.anchoredPosition=p;r.sizeDelta=size;}
    private static void Stretch(RectTransform r){r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=r.offsetMax=Vector2.zero;}
}
