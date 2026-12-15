// Developed with AI assistance (OpenAI Codex).
using System.Linq;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;
public static class AudioTmpSetup
{
    [MenuItem("Tools/Stages/Apply Audio And TextMeshPro %#F4")]
    private static void Apply()
    {
        if (EditorApplication.isPlaying) return;
        EditorSceneManager.SaveOpenScenes();
        string original = EditorSceneManager.GetActiveScene().path;
        var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        if (font == null) { Debug.LogError("TMP font not imported yet. Retry after import."); return; }
        var material = AssetDatabase.LoadAssetAtPath<Material>("Assets/Resources/UIOutline.mat");
        if (material == null)
        {
            material = new Material(font.material); material.name = "UI Outline";
            material.EnableKeyword("OUTLINE_ON"); material.SetFloat(ShaderUtilities.ID_OutlineWidth, .15f);
            material.SetColor(ShaderUtilities.ID_OutlineColor, Color.black);
            AssetDatabase.CreateAsset(material, "Assets/Resources/UIOutline.mat");
        }
        material.SetFloat(ShaderUtilities.ID_FaceDilate, .12f);
        material.SetFloat(ShaderUtilities.ID_OutlineWidth, .2f);
        EditorUtility.SetDirty(material);
        var config = AssetDatabase.LoadAssetAtPath<GameAudioConfig>("Assets/Resources/GameAudioConfig.asset");
        if (config == null) { config = ScriptableObject.CreateInstance<GameAudioConfig>(); AssetDatabase.CreateAsset(config,"Assets/Resources/GameAudioConfig.asset"); }
        config.jump = Clip("jump.ogg"); config.coin = Clip("coin.ogg"); config.shot = Clip("boss7_shot.mp3");
        config.gameOver = Clip("gameover 1.mp3"); config.levelClear = Clip("levelclear.mp3");
        EditorUtility.SetDirty(config);
        var report = new StringBuilder();
        foreach (var path in new[]{"Assets/Scenes/SampleScene.unity","Assets/Scenes/Stage2.unity","Assets/Scenes/BossStage.unity"})
        {
            var scene = EditorSceneManager.OpenScene(path); int converted = 0;
            foreach (var old in Object.FindObjectsByType<Text>(FindObjectsInactive.Include,FindObjectsSortMode.None))
            {
                var obj = old.gameObject;
                string value = old.text; int size = old.fontSize; Color color = old.color;
                var style = old.fontStyle; var align = old.alignment; bool ray = old.raycastTarget;
                bool rich = old.supportRichText, enabled = old.enabled;
                bool wrap = old.horizontalOverflow == HorizontalWrapMode.Wrap;
                bool auto = old.resizeTextForBestFit; int min = old.resizeTextMinSize, max = old.resizeTextMaxSize;
                bool outlined = old.GetComponent<Outline>() != null;
                var buttons = Object.FindObjectsByType<Button>(FindObjectsInactive.Include,FindObjectsSortMode.None).Where(x=>x.targetGraphic==old).ToArray();
                foreach (var effect in obj.GetComponents<BaseMeshEffect>()) Object.DestroyImmediate(effect);
                Object.DestroyImmediate(old);
                var text = obj.AddComponent<TextMeshProUGUI>(); text.font = font;
                if (outlined) text.fontSharedMaterial = material;
                text.text=value; text.fontSize=size; text.color=color;
                text.fontStyle = (style==FontStyle.Bold || style==FontStyle.BoldAndItalic ? FontStyles.Bold : FontStyles.Normal)
                    | (style==FontStyle.Italic || style==FontStyle.BoldAndItalic ? FontStyles.Italic : FontStyles.Normal);
                text.alignment = Align(align); text.richText=rich; text.raycastTarget=ray;
                text.textWrappingMode=wrap?TextWrappingModes.Normal:TextWrappingModes.NoWrap;
                text.overflowMode=TextOverflowModes.Overflow; text.margin=Vector4.zero;
                text.enableAutoSizing=auto; text.fontSizeMin=min; text.fontSizeMax=max; text.enabled=enabled;
                text.extraPadding=true;
                foreach(var button in buttons) button.targetGraphic=text;
                converted++;
            }
            foreach(var label in Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include,FindObjectsSortMode.None))
                if(new[]{"TimerText","ScoreText","LivesText","CoinCountText","KeyCountText","StageNumberText"}.Contains(label.name)) label.fontStyle=FontStyles.Bold;
            foreach(var flow in Object.FindObjectsByType<GameFlowManager>(FindObjectsInactive.Include,FindObjectsSortMode.None))
            {
                Bind(flow,"timerText","TimerText"); Bind(flow,"scoreText","ScoreText");
                Bind(flow,"livesText","LivesText"); Bind(flow,"coinText","CoinCountText");
            }
            foreach(var hud in Object.FindObjectsByType<StageHud>(FindObjectsInactive.Include,FindObjectsSortMode.None))
            { Bind(hud,"stageText","StageNumberText"); Bind(hud,"keyCountText","KeyCountText"); }
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
            report.AppendLine(scene.name+": converted "+converted+", legacy UI Text remaining "+Object.FindObjectsByType<Text>(FindObjectsInactive.Include,FindObjectsSortMode.None).Length);
        }
        foreach(GameSound sound in System.Enum.GetValues(typeof(GameSound)))
        { var clip=config.Clip(sound); report.AppendLine(sound+": "+(clip!=null?clip.name+" ("+clip.length.ToString("0.00")+"s)":"MISSING")); }
        EditorSceneManager.OpenScene(original); AssetDatabase.SaveAssets();
        System.IO.File.WriteAllText("Assets/AudioTmpSetupReport.txt",report.ToString());
        Debug.Log("Audio and TextMeshPro migration complete.");
    }
    private static AudioClip Clip(string name) => AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sounds/"+name);
    private static void Bind(Object component,string property,string name)
    {
        var value=Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include,FindObjectsSortMode.None).FirstOrDefault(x=>x.name==name);
        if(value==null) throw new System.Exception("Missing TMP label: "+name);
        var data=new SerializedObject(component);data.FindProperty(property).objectReferenceValue=value;data.ApplyModifiedPropertiesWithoutUndo();
    }
    private static TextAlignmentOptions Align(TextAnchor a) => a switch
    {
        TextAnchor.UpperLeft=>TextAlignmentOptions.TopLeft, TextAnchor.UpperCenter=>TextAlignmentOptions.Top,
        TextAnchor.UpperRight=>TextAlignmentOptions.TopRight, TextAnchor.MiddleLeft=>TextAlignmentOptions.Left,
        TextAnchor.MiddleCenter=>TextAlignmentOptions.Center, TextAnchor.MiddleRight=>TextAlignmentOptions.Right,
        TextAnchor.LowerLeft=>TextAlignmentOptions.BottomLeft, TextAnchor.LowerCenter=>TextAlignmentOptions.Bottom,
        _=>TextAlignmentOptions.BottomRight
    };
}
