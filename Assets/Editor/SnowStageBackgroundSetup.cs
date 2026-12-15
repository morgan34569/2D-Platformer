using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class SnowStageBackgroundSetup
{
 [MenuItem("Tools/Stages/Apply Snow Ice Stage1 Background %#F12")]
 static void Apply()
 {
  if(EditorApplication.isPlaying)return;EditorSceneManager.SaveOpenScenes();
  const string path="Assets/Sprite/SnowIceCliffsBackground.png";
  AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
  var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.spritePixelsPerUnit=100;importer.mipmapEnabled=false;importer.maxTextureSize=2048;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.filterMode=FilterMode.Bilinear;importer.SaveAndReimport();
  var scene=EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");var o=GameObject.Find("Backgrounds_0");if(o==null)o=new GameObject("Backgrounds_0",typeof(SpriteRenderer));var background=o.GetComponent<SpriteRenderer>();
  Undo.RecordObject(background,"Apply snow ice background");background.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);background.color=Color.white;background.drawMode=SpriteDrawMode.Simple;background.sortingOrder=-100;
  var camera=Camera.main;var follow=camera.GetComponent<CameraFollow>();var settings=new SerializedObject(follow);settings.FindProperty("background").objectReferenceValue=background;settings.ApplyModifiedPropertiesWithoutUndo();
  var bounds=background.sprite.bounds;float scale=Mathf.Max(camera.orthographicSize*2/bounds.size.y,camera.orthographicSize*2*camera.aspect/bounds.size.x)*1.02f;background.transform.localScale=new Vector3(scale,scale,1);background.transform.position=new Vector3(camera.transform.position.x,camera.transform.position.y,background.transform.position.z);
  EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Selection.activeGameObject=o;
  System.IO.File.WriteAllText("Assets/SnowBackgroundApplyReport.txt","SampleScene: SnowIceCliffsBackground.png applied; CameraFollow background linked; full-screen aspect-preserving coverage enabled.");Debug.Log("Stage1 snow ice cliffs background applied.");
 }
}
