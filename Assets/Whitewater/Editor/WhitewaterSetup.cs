using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.Linq;
using System.IO;
using StillSea;
using V=UnityEngine.Vector3;
public static class WhitewaterSetup{
 const string path="Assets/Whitewater/";
 const string model=path+"Whitewater.fbx";
 public static void Build(){
  foreach(var file in new[]{"Hide","Relief","Roughness"}){
   var i=AssetImporter.GetAtPath(path+file+".jpg") as TextureImporter;
   i.textureType=file=="Relief"?TextureImporterType.NormalMap:TextureImporterType.Default;
   i.sRGBTexture=file=="Hide";i.maxTextureSize=file=="Roughness"?1024:2048;i.mipmapEnabled=true;i.anisoLevel=4;
   i.textureCompression=TextureImporterCompression.CompressedHQ;i.SaveAndReimport();
  }
  var scene=EditorSceneManager.OpenScene("Assets/Undertow/Undertow.unity");
  var dive=Object.FindFirstObjectByType<OceanDive>();
  var mat=new Material(Shader.Find("StillSea/Whitewater"));
  mat.SetTexture("_DepthAtlas",AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Undertow/ReefLight.asset"));
  mat.SetFloat("_Kind",4);
  foreach(var file in new[]{"Hide","Relief","Roughness"})mat.SetTexture(file=="Roughness"?"_Rough":"_"+file,AssetDatabase.LoadAssetAtPath<Texture2D>(path+file+".jpg"));
  AssetDatabase.CreateAsset(mat,path+"WhiteShark.mat");
  var pivot=dive.shark;
  while(pivot.childCount>0)Object.DestroyImmediate(pivot.GetChild(0).gameObject);
  var fish=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(model));
  PrefabUtility.UnpackPrefabInstance(fish,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);
  fish.transform.SetParent(pivot,false);fish.transform.rotation=Quaternion.Euler(0,90,0)*fish.transform.rotation;
  var mr=fish.GetComponentInChildren<SkinnedMeshRenderer>();mr.sharedMaterial=mat;
  mr.updateWhenOffscreen=true;
  Debug.Log("SHARK "+mr.bounds+" bones "+mr.bones.Length+" tris "+mr.sharedMesh.GetIndexCount(0)/3);
  var anim=fish.GetComponent<Animator>();if(!anim)anim=fish.AddComponent<Animator>();
  anim.cullingMode=AnimatorCullingMode.AlwaysAnimate;
  dive.swimmer=anim;dive.cruise=AssetDatabase.LoadAllAssetsAtPath(model).OfType<AnimationClip>().First(x=>!x.name.StartsWith("__preview__"));
  AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(scene,path+"Whitewater.unity");Preview();
 }
 public static void Preview(){
  EditorSceneManager.OpenScene(path+"Whitewater.unity");var cam=Camera.main;
  Snap(cam,"WakeView");
  cam.transform.position=new V(3.91f,.36f,1.85f);cam.transform.LookAt(new V(.13f,.043f,.13f));Snap(cam,"SideView");
  cam.transform.position=new V(1.63f,.22f,2.8f);cam.transform.LookAt(new V(.08f,.017f,1.24f));Snap(cam,"FaceView");
 }
 static void Snap(Camera cam,string file){
  var rt=new RenderTexture(1280,720,24);cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;
  var tex=new Texture2D(1280,720,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,1280,720),0,0);tex.Apply();
  File.WriteAllBytes(file+".png",tex.EncodeToPNG());RenderTexture.active=null;cam.targetTexture=null;rt.Release();
  Debug.Log("SCENE READY shader errors "+ShaderUtil.ShaderHasError(Shader.Find("StillSea/Whitewater")));
 }
}
