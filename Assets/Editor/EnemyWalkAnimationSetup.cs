using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// AI 도움을 받은 코드 초안이며, 내용을 이해하고 직접 수정함.
public static class EnemyWalkAnimationSetup
{
    private const string SpriteSheetPath = "Assets/Sprite/Enemies.png";
    private const string WalkSpriteFolder = "Assets/Sprite/EnemyWalkFrames";
    private const string PrefabPath = "Assets/Prefabs/Enemy.prefab";
    private const string AnimationFolder = "Assets/Animations/Enemy";
    private const string ClipPath = AnimationFolder + "/GoombaWalk.anim";
    private const string ControllerPath = AnimationFolder + "/Enemy.controller";

    [MenuItem("Tools/Enemy Animation/Build Goomba Walk")]
    private static void BuildGoombaWalk()
    {
        Sprite[] frames = Enumerable.Range(0, 3)
            .Select(index => AssetDatabase.LoadAssetAtPath<Sprite>(
                $"{WalkSpriteFolder}/GoombaWalk{index}.png"))
            .ToArray();

        if (frames.Any(frame => frame == null))
        {
            EditorUtility.DisplayDialog(
                "Enemy Animation",
                "Goomba 걷기 프레임 파일을 찾지 못했습니다. Assets/Sprite/EnemyWalkFrames 폴더를 확인해 주세요.",
                "확인"
            );
            return;
        }

        EnsureFolder("Assets/Animations");
        EnsureFolder(AnimationFolder);
        AnimationClip clip = CreateWalkClip(frames);

        if (AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath) != null)
        {
            AssetDatabase.DeleteAsset(ControllerPath);
        }

        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
        AnimatorState walk = controller.layers[0].stateMachine.AddState("Walk");
        walk.motion = clip;
        controller.layers[0].stateMachine.defaultState = walk;

        GameObject prefabRoot = PrefabUtility.LoadPrefabContents(PrefabPath);
        try
        {
            Animator animator = prefabRoot.GetComponent<Animator>();
            if (animator == null)
            {
                animator = prefabRoot.AddComponent<Animator>();
            }

            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            PrefabUtility.SaveAsPrefabAsset(prefabRoot, PrefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(prefabRoot);
        }

        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog(
            "Enemy Animation",
            "Enemy 프리팹에 Goomba 걷기 애니메이션을 적용했습니다. 씬의 Enemy 인스턴스에도 적용됩니다.",
            "확인"
        );
    }

    private static AnimationClip CreateWalkClip(Sprite[] frames)
    {
        if (AssetDatabase.LoadAssetAtPath<AnimationClip>(ClipPath) != null)
        {
            AssetDatabase.DeleteAsset(ClipPath);
        }

        const float frameRate = 8f;
        AnimationClip clip = new AnimationClip { name = "GoombaWalk", frameRate = frameRate };
        ObjectReferenceKeyframe[] keys = new ObjectReferenceKeyframe[frames.Length];
        for (int i = 0; i < frames.Length; i++)
        {
            keys[i] = new ObjectReferenceKeyframe
            {
                time = i / frameRate,
                value = frames[i]
            };
        }

        EditorCurveBinding binding = EditorCurveBinding.PPtrCurve(
            string.Empty,
            typeof(SpriteRenderer),
            "m_Sprite"
        );
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);

        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = true;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
        AssetDatabase.CreateAsset(clip, ClipPath);
        return clip;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path))
        {
            return;
        }

        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        string folderName = Path.GetFileName(path);
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, folderName);
    }
}
