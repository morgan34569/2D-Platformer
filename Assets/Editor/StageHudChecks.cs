using TMPro;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using Object=UnityEngine.Object;
public static class StageHudChecks
{
 [MenuItem("Tools/Stages/Test Key HUD #F11")]
 static void Start(){if(EditorApplication.isPlaying)return;EditorApplication.playModeStateChanged+=Ready;EditorApplication.isPlaying=true;}
 static void Ready(PlayModeStateChange s){if(s!=PlayModeStateChange.EnteredPlayMode)return;EditorApplication.playModeStateChanged-=Ready;EditorApplication.delayCall+=Run;}
 static void Run(){var gate=Object.FindAnyObjectByType<RuinsGate>();var texts=Object.FindObjectsByType<TMP_Text>(FindObjectsSortMode.None);var count=texts.First(t=>t.name=="KeyCountText");var stage=texts.First(t=>t.name=="StageNumberText");bool initial=count.text=="× 0 / 3"&&stage.text=="STAGE 2";gate.Unlock();bool one=count.text=="× 1 / 3";gate.Unlock();bool two=count.text=="× 2 / 3";gate.Unlock();bool three=count.text=="× 3 / 3";System.IO.File.WriteAllText("Assets/StageHudCheckReport.txt",$"Stage/initial count: {initial}\nFirst key: {one}\nSecond key: {two}\nThird key retains count: {three}\n");Debug.Log("Stage HUD checks complete");}
}
