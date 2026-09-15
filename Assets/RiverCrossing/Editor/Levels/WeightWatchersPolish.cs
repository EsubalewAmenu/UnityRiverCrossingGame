using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace RiverCrossing.Editor.Levels
{
 public static class WeightWatchersPolish
 {
  [MenuItem("River Crossing/Levels/Polish Weight Watchers")]
  public static void Run()
  {
   if(EditorApplication.isPlaying)return;
   string path="Assets/RiverCrossing/Prefabs/CargoBag.prefab";var root=PrefabUtility.LoadPrefabContents(path);
   foreach(var t in root.GetComponentsInChildren<Transform>()){if(t.name=="Canvas sack")t.localScale=new Vector3(.44f,.41f,.325f);if(t.name=="Gathered opening")t.localScale=new Vector3(.2f,.125f,.18f);}
   PrefabUtility.SaveAsPrefabAsset(root,path);PrefabUtility.UnloadPrefabContents(root);
   path="Assets/RiverCrossing/Prefabs/Girl.prefab";root=PrefabUtility.LoadPrefabContents(path);foreach(var t in root.GetComponentsInChildren<Transform>())if(t.name=="Long hair")t.localScale=new Vector3(.35f,.425f,.15f);PrefabUtility.SaveAsPrefabAsset(root,path);PrefabUtility.UnloadPrefabContents(root);
   path="Assets/RiverCrossing/Prefabs/WoodenRaft.prefab";root=PrefabUtility.LoadPrefabContents(path);foreach(var t in root.GetComponentsInChildren<Transform>())if(t.name=="Timber log")t.localScale=new Vector3(1.55f,.13f,.125f);var boat=root.GetComponent<CrossingBoat>();var wood=AssetDatabase.LoadAssetAtPath<Material>("Assets/RiverCrossing/Art/RaftTimber.mat");
   for(int side=-1;side<=1;side+=2)if(boat.visuals.Find("Oar support "+side)==null)LowPolyArt.Cube("Oar support "+side,boat.visuals,new Vector3(.38f,.35f,side*.51f),new Vector3(.12f,.46f,.12f),wood);
   PrefabUtility.SaveAsPrefabAsset(root,path);PrefabUtility.UnloadPrefabContents(root);
   var d=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/WeightWatchers.asset");d.counterLabel="FAMILY & BAG";EditorUtility.SetDirty(d);AssetDatabase.SaveAssets();EditorSceneManager.OpenScene(WeightWatchersSetup.ScenePath);
  }
 }
}
