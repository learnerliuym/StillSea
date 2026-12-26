using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Linq;
using V=UnityEngine.Vector3;
using StillSea;
using static UnityEngine.Mathf;
public static class FathomSetup{
 const string path="Assets/Fathom/";
 static string[] species={"Mackerel","Herring","Sardine","Tang","Snapper","Tuna","Barracuda"};
 static Mesh Load(string name){
  using var reader=new BinaryReader(File.OpenRead(path+"Editor/"+name+".bytes"));
  int n=reader.ReadInt32(),count=reader.ReadInt32();
  V[] vertex=new V[n],normal=new V[n];Vector2[] uv=new Vector2[n];int[] index=new int[count];
  V Read3()=>new V(reader.ReadSingle(),reader.ReadSingle(),reader.ReadSingle());
  for(int i=0;i<n;i++){vertex[i]=Read3();normal[i]=Read3();uv[i]=new Vector2(reader.ReadSingle(),reader.ReadSingle());}
  for(int i=0;i<count;i++)index[i]=reader.ReadUInt16();
  var mesh=new Mesh{name=name,vertices=vertex,normals=normal,uv=uv,triangles=index};mesh.RecalculateTangents();mesh.bounds=new Bounds(V.zero,new V(1f,1.12f,1.1f));
  AssetDatabase.CreateAsset(mesh,path+name+".asset");return mesh;
 }
 static Texture2D Map(string name,string kind){
  var file=path+name+kind+".jpg";
  var ti=(TextureImporter)AssetImporter.GetAtPath(file);
  ti.textureType=kind=="Detail"?TextureImporterType.NormalMap:TextureImporterType.Default;ti.sRGBTexture=kind=="Scale";
  ti.maxTextureSize=kind=="Sheen"?512:1024;
  ti.mipmapEnabled=true;ti.anisoLevel=4;ti.SaveAndReimport();
  return AssetDatabase.LoadAssetAtPath<Texture2D>(file);
 }
 static byte[] Bottom(){
  const int W=FathomDive.Width,H=FathomDive.Height;
  byte[] map=new byte[W*H];
  foreach(var filter in GameObject.Find("Reef").GetComponentsInChildren<MeshFilter>()){
   if(filter.name!="Limestone shelf"&&filter.name!="Sand channel"&&filter.name!="Basalt")continue;
   var pts=filter.sharedMesh.vertices.Select(x=>new V((x.x+47)*4,(x.z+18)*4,(x.y+16)*10)).ToArray();var ind=filter.sharedMesh.triangles;
   for(int i=0;i<ind.Length;i+=3){
    var a=pts[ind[i]];var b=pts[ind[i+1]];var c=pts[ind[i+2]];
    float det=(b.x-a.x)*(c.y-a.y)-(b.y-a.y)*(c.x-a.x);if(Abs(det)<.0001f)continue;
    int x0=Max(0,FloorToInt(Min(a.x,Min(b.x,c.x)))),x1=Min(W-1,CeilToInt(Max(a.x,Max(b.x,c.x))));
    int y0=Max(0,FloorToInt(Min(a.y,Min(b.y,c.y)))),y1=Min(H-1,CeilToInt(Max(a.y,Max(b.y,c.y))));
    for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++){
     float u=((x+.5f-a.x)*(c.y-a.y)-(y+.5f-a.y)*(c.x-a.x))/det;
     float v=((y+.5f-a.y)*(b.x-a.x)-(x+.5f-a.x)*(b.y-a.y))/det;
     if(u<0||v<0||u+v>1)continue;
     int id=x+y*W;map[id]=(byte)Clamp(Max(map[id],a.z*(1-u-v)+b.z*u+c.z*v),0,255);
    }
   }
  }
  return map;
 }

 const string model=path+"Growth.fbx";
 public static void Build(){
  var scene=EditorSceneManager.OpenScene("Assets/SilverRun/SilverRun.unity");
  var old=Object.FindFirstObjectByType<SilverDive>();
  var run=old.gameObject.AddComponent<FathomDive>();
  run.shark=old.shark;run.sky=old.sky;run.eye=old.eye;
  run.sea=old.sea;run.wake=old.wake;run.shoal=old.shoal;run.volume=old.volume;run.muted=old.muted;
  Object.DestroyImmediate(old);Object.DestroyImmediate(GameObject.Find("Shoals"));
  var mats=FathomBed.Build();var atlas=mats[0].GetTexture("_DepthAtlas");
  var skin=new Material(AssetDatabase.LoadAssetAtPath<Material>("Assets/Whitewater/WhiteShark.mat"));
  skin.shader=Shader.Find("StillSea/FathomHunter");skin.SetTexture("_DepthAtlas",atlas);
  AssetDatabase.CreateAsset(skin,path+"Shark.mat");
  var pivot=run.shark;
  while(pivot.childCount>0)Object.DestroyImmediate(pivot.GetChild(0).gameObject);
  var fish=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(model));
  PrefabUtility.UnpackPrefabInstance(fish,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);
  fish.transform.SetParent(pivot,false);fish.transform.rotation=Quaternion.Euler(0,90,0)*fish.transform.rotation;
  var mr=fish.GetComponentInChildren<SkinnedMeshRenderer>();mr.sharedMaterial=skin;run.skin=mr;
  mr.updateWhenOffscreen=true;
  Debug.Log("SHARK "+mr.bounds+" bones "+mr.bones.Length+" tris "+mr.sharedMesh.GetIndexCount(0)/3);
  var anim=fish.GetComponent<Animator>();if(!anim)anim=fish.AddComponent<Animator>();
  anim.cullingMode=AnimatorCullingMode.AlwaysAnimate;
  run.swimmer=anim;run.cruise=AssetDatabase.LoadAllAssetsAtPath(model).OfType<AnimationClip>().First(x=>!x.name.StartsWith("__preview__"));

  Debug.Log("FATHOM poses "+string.Join(" ",Enumerable.Range(0,mr.sharedMesh.blendShapeCount).Select(x=>mr.sharedMesh.GetBlendShapeName(x))));
  run.FindShapes();run.Pose(0);
  run.bottom=Bottom();
  run.detail=new Mesh[21];var materials=new Material[7];
  for(int k=0;k<7;k++){
   string name=species[k];
   for(int d=0;d<3;d++)run.detail[k*3+d]=k<3?AssetDatabase.LoadAssetAtPath<Mesh>("Assets/SilverRun/"+name+d+".asset"):Load(name+d);
   var mat=k<3?new Material(AssetDatabase.LoadAssetAtPath<Material>("Assets/SilverRun/"+name+".mat")):new Material(Shader.Find("StillSea/FathomShoal"));
   mat.shader=Shader.Find("StillSea/FathomShoal");mat.enableInstancing=true;
   if(k>=3){mat.SetTexture("_Hide",Map(name,"Scale"));mat.SetTexture("_Relief",Map(name,"Detail"));mat.SetTexture("_Rough",Map(name,"Sheen"));}
   mat.SetTexture("_DepthAtlas",atlas);mat.SetFloat("_Kind",5);AssetDatabase.CreateAsset(mat,path+name+".mat");materials[k]=mat;
  }
  Random.InitState(7863);
  var group=new GameObject("Shoals").transform;var list=new System.Collections.Generic.List<Transform>();
  foreach(var g in run.packs){
   int k=g.kind;
   var flock=new GameObject(species[k]+" / "+list.Count).transform;flock.SetParent(group);
   for(int j=0;j<g.n;j++){
    var f=new GameObject(species[k]+" "+(j+1)).transform;f.SetParent(flock);
    float a=j*2.39996f,r=Pow(Random.Range(.1f,1f),.56f),u=(j+.5f)/g.n*2-1;
    float half=Max(g.size*1.25f,Sqrt(g.n)*g.size*.71f);
    float spread=Sqrt(1-u*u)*r;
    var pos=g.Path(0)+new V(half*u,half*.46f*Sin(a)*spread,half*.68f*Cos(a)*spread-.26f*u);
    pos.y=Max(pos.y,run.FloorAt(pos)+.7f);
    f.SetPositionAndRotation(pos,Quaternion.Euler(Random.Range(-6f,6f),Random.Range(68f,100f),Random.Range(-6f,6f)));
    f.localScale=V.one*g.size*Random.Range(.87f,1.14f);
    f.gameObject.AddComponent<MeshFilter>().sharedMesh=run.detail[3*k+1];
    var renderer=f.gameObject.AddComponent<MeshRenderer>();renderer.sharedMaterial=materials[k];renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
    list.Add(f);
   }
  }
  run.school=list.ToArray();
  run.eye.transform.position=new V(.64f,.72f,-3.16f);run.eye.transform.LookAt(new V(.5f,-.15f,2.43f));
  AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(scene,path+"Fathom.unity");
  Debug.Log("FATHOM saved. fish="+list.Count+" floor "+run.FloorAt(V.zero)+" materials "+materials.Length);
 }
 public static void Package(){
  var opt=new BuildPlayerOptions{
   scenes=new[]{path+"Fathom.unity"},locationPathName="Stage/Windows10/StillSea.exe",
   target=BuildTarget.StandaloneWindows64,options=BuildOptions.None
  };
  var summary=BuildPipeline.BuildPlayer(opt).summary;
  Debug.Log("FATHOM BUILD "+summary.result+" errors="+summary.totalErrors+" bytes="+summary.totalSize);
  if(summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new System.Exception("Build failed");
 }
}
