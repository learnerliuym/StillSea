using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Linq;
using V=UnityEngine.Vector3;
using StillSea;
using static UnityEngine.Mathf;
public static class SoundingsSetup{
 const string path="Assets/Soundings/";
 static string[] species={"Mackerel","Herring","Sardine","Tang","Snapper","Tuna","Barracuda"};
 static byte[] Bottom(){
  const int W=SoundingsDive.Width,H=SoundingsDive.Height;
  byte[] map=new byte[W*H];
  foreach(var filter in GameObject.Find("Reef").GetComponentsInChildren<MeshFilter>()){
   if(filter.name!="Limestone shelf"&&filter.name!="Sand channel"&&filter.name!="Basalt"&&filter.name!="Escarpments"&&filter.name!="Freighter")continue;
   var pts=filter.sharedMesh.vertices.Select(x=>new V((x.x+144)*4,(x.z+22)*4,(x.y+40)*5)).ToArray();var ind=filter.sharedMesh.triangles;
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


 public static void Build(){
  var scene=EditorSceneManager.OpenScene("Assets/Undercurrent/Undercurrent.unity");
  var old=Object.FindFirstObjectByType<UndercurrentDive>();
  var run=old.gameObject.AddComponent<SoundingsDive>();
  run.shark=old.shark;run.sky=old.sky;run.eye=old.eye;run.swimmer=old.swimmer;run.cruise=old.cruise;
  run.skin=old.skin;run.sea=old.sea;run.wake=old.wake;run.shoal=old.shoal;
  run.volume=old.volume;run.muted=old.muted;run.detail=old.detail;run.portraits=old.portraits;
  Object.DestroyImmediate(old);Object.DestroyImmediate(GameObject.Find("Shoals"));
  var sea=OceanShelf.Build();
  var atlas=sea[0].GetTexture("_DepthAtlas");
  var hero=new Material(run.skin.sharedMaterial);hero.shader=Shader.Find("StillSea/SoundingsHunter");
  hero.SetTexture("_DepthAtlas",atlas);AssetDatabase.CreateAsset(hero,path+"Shark.mat");run.skin.sharedMaterial=hero;
  var materials=new Material[7];
  for(int k=0;k<7;k++){
   var mat=new Material(AssetDatabase.LoadAssetAtPath<Material>("Assets/Fathom/"+species[k]+".mat"));
   mat.shader=Shader.Find("StillSea/SoundingsShoal");mat.SetTexture("_DepthAtlas",atlas);
   mat.enableInstancing=true;AssetDatabase.CreateAsset(mat,path+species[k]+".mat");materials[k]=mat;
  }
  run.bottom=Bottom();
  foreach(var v in SoundingsDive.Sites)Debug.Log("SOUND beacon "+v+" bottom="+run.FloorAt(v));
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
  MakeGlow();AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(scene,path+"Soundings.unity");
  Debug.Log("SOUND saved. fish="+list.Count+" floor "+run.FloorAt(V.zero)+" materials "+materials.Length);
 }

 public static void Lighting(){
  var scene=EditorSceneManager.OpenScene(path+"Soundings.unity");
  MakeGlow();AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(scene,path+"Soundings.unity");
 }
 static void MakeGlow(){
  var v=new System.Collections.Generic.List<V>();var uv=new System.Collections.Generic.List<Vector2>();
  var c=new System.Collections.Generic.List<Color>();var indices=new System.Collections.Generic.List<int>();
  void Light(V p,Color color){
   int n=v.Count;
   for(int k=0;k<4;k++){v.Add(p);c.Add(color);uv.Add(new Vector2(k==0||k==3?-1:1,k<2?-1:1));}
   indices.AddRange(new[]{n,n+1,n+2,n,n+2,n+3});
  }
  foreach(var p in SoundingsDive.Sites){
   Light(p,new Color(1,.62f,.17f,1.64f));
   Light(p+V.up,new Color(.16f,.95f,.82f,1.17f));
  }
  var flowers=GameObject.Find("Lanterns").GetComponent<MeshFilter>().sharedMesh;
  var pts=flowers.vertices;var shades=flowers.colors;
  for(int i=10;i<pts.Length;i+=50){
   var tint=shades[i];tint.a=.64f;
   Light(pts[i]-V.up*.17f,tint);
  }
  var mesh=new Mesh();mesh.SetVertices(v);mesh.SetUVs(0,uv);mesh.SetColors(c);mesh.SetTriangles(indices,0);mesh.RecalculateBounds();
  var mat=new Material(Shader.Find("StillSea/SoundingsGlow"));
  AssetDatabase.CreateAsset(mesh,path+"Luminescence.asset");
  AssetDatabase.CreateAsset(mat,path+"Luminescence.mat");
  var go=GameObject.Find("Soft light")??new GameObject("Soft light");go.transform.SetParent(GameObject.Find("Reef").transform);
  if(!go.TryGetComponent<MeshFilter>(out var filter))filter=go.AddComponent<MeshFilter>();filter.sharedMesh=mesh;
  if(!go.TryGetComponent<MeshRenderer>(out var render))render=go.AddComponent<MeshRenderer>();render.sharedMaterial=mat;
  Debug.Log("SOUND light quads "+v.Count/4);
 }
 public static void Package(){
  var opt=new BuildPlayerOptions{
   scenes=new[]{path+"Soundings.unity"},locationPathName="Stage/Windows12/StillSea.exe",
   target=BuildTarget.StandaloneWindows64,options=BuildOptions.None
  };
  var summary=BuildPipeline.BuildPlayer(opt).summary;
  Debug.Log("SOUND BUILD "+summary.result+" errors="+summary.totalErrors+" bytes="+summary.totalSize);
  if(summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new System.Exception("Build failed");
 }
}
