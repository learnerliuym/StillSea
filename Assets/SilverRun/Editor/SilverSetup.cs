using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Linq;
using V=UnityEngine.Vector3;
using StillSea;
using static UnityEngine.Mathf;
public static class SilverSetup{
 const string path="Assets/SilverRun/";
 static string[] species={"Mackerel","Herring","Sardine"};
 static Mesh Load(string name){
  using var reader=new BinaryReader(File.OpenRead(path+"Editor/"+name+".bytes"));
  int n=reader.ReadInt32(),count=reader.ReadInt32();
  V[] vertex=new V[n],normal=new V[n];Vector2[] uv=new Vector2[n];int[] index=new int[count];
  V Read3()=>new V(reader.ReadSingle(),reader.ReadSingle(),reader.ReadSingle());
  for(int i=0;i<n;i++){vertex[i]=Read3();normal[i]=Read3();uv[i]=new Vector2(reader.ReadSingle(),reader.ReadSingle());}
  for(int i=0;i<count;i++)index[i]=reader.ReadUInt16();
  var mesh=new Mesh{name=name,vertices=vertex,normals=normal,uv=uv,triangles=index};mesh.RecalculateTangents();mesh.bounds=new Bounds(V.zero,new V(.85f,.62f,1.06f));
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
  const int W=SilverDive.Width,H=SilverDive.Height;
  byte[] map=new byte[W*H];
  foreach(var filter in GameObject.Find("Reef").GetComponentsInChildren<MeshFilter>()){
   if(filter.name!="Limestone shelf"&&filter.name!="Sand channel")continue;
   var pts=filter.sharedMesh.vertices.Select(x=>new V((x.x+12)*8,(x.z+10)*8,(x.y+5)*20)).ToArray();var ind=filter.sharedMesh.triangles;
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
  var scene=EditorSceneManager.OpenScene("Assets/Whitewater/Whitewater.unity");
  var old=Object.FindFirstObjectByType<OceanDive>();
  var run=old.gameObject.AddComponent<SilverDive>();
  run.school=old.school;run.shark=old.shark;run.sky=old.sky;run.eye=old.eye;run.cruise=old.cruise;run.swimmer=old.swimmer;
  run.sea=old.sea;run.wake=old.wake;run.shoal=old.shoal;run.volume=old.volume;run.muted=old.muted;
  Object.DestroyImmediate(old);
  run.detail=new Mesh[9];var materials=new Material[3];
  run.bottom=Bottom();
  for(int k=0;k<3;k++){
   string name=species[k];
   for(int d=0;d<3;d++)run.detail[k*3+d]=Load(name+d);
   var mat=new Material(Shader.Find("StillSea/Shoaling"));mat.enableInstancing=true;
   mat.SetTexture("_Hide",Map(name,"Scale"));mat.SetTexture("_Relief",Map(name,"Detail"));mat.SetTexture("_Rough",Map(name,"Sheen"));
   mat.SetTexture("_DepthAtlas",AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Undertow/ReefLight.asset"));mat.SetFloat("_Kind",5);
   AssetDatabase.CreateAsset(mat,path+name+".mat");materials[k]=mat;
  }
  Random.InitState(1761);
  for(int i=0;i<run.school.Length;i++){
   var f=run.school[i];int k=SilverDive.Species(i);
   int j=i-(k==0?0:k==1?48:82),n=k==0?48:k==1?34:54;
   var mid=SilverDive.Patrol(k,0);
   float half=k==0?2.03f:k==1?1.46f:1.92f;
   float theta=j*2.39996f,r=Pow(Random.Range(.07f,1f),.54f),u=(j+.5f)/n*2f-1f;
   float width=Sqrt(1-u*u);
   var displacement=new V(half*u,(k==1?.59f:.91f)*Sin(theta)*width*r,(k==1?.89f:1.24f)*Cos(theta)*width*r-.25f*u);
   var pos=mid+displacement;pos.x=Min(pos.x,4.63f);
   pos.y=Max(pos.y,run.bottom[(int)((pos.x+12)*8)+(int)((pos.z+10)*8)*SilverDive.Width]*.05f-4.43f);
   f.SetPositionAndRotation(pos,Quaternion.Euler(Random.Range(-6f,6f),Random.Range(-99f,-65f),Random.Range(-7f,7f)));
   f.localScale=V.one*((k==0?.61f:k==1?.45f:.35f)*Random.Range(.81f,1.14f));f.name=species[k]+" "+(j+1);
   f.GetComponent<MeshFilter>().sharedMesh=run.detail[3*k];
   var renderer=f.GetComponent<MeshRenderer>();renderer.sharedMaterial=materials[k];renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
  }
  AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(scene,path+"SilverRun.unity");Preview();
 }
 public static void Preview(){
  EditorSceneManager.OpenScene(path+"SilverRun.unity");
  var cam=Camera.main;var dive=Object.FindFirstObjectByType<SilverDive>();dive.Appearance();Snap(cam,"SilverStart");
  cam.transform.position=new V(2.7f,-.43f,1.08f);cam.transform.LookAt(new V(3.78f,-.51f,3.19f));Snap(cam,"SilverNear");
  cam.transform.position=new V(1.58f,.27f,5.15f);cam.transform.LookAt(new V(3.04f,.25f,8.36f));Snap(cam,"SilverMid");
  cam.transform.position=new V(.9f,.54f,18.68f);cam.transform.LookAt(new V(2.33f,.86f,20.98f));Snap(cam,"SilverFar");
  Debug.Log("SILVER shadererror="+ShaderUtil.ShaderHasError(Shader.Find("StillSea/Shoaling")));
 }
 static void Snap(Camera c,string name){
  var rt=RenderTexture.GetTemporary(1280,720,24);c.targetTexture=rt;c.Render();RenderTexture.active=rt;
  var tex=new Texture2D(1280,720,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,1280,720),0,0);tex.Apply();
  File.WriteAllBytes(name+".png",tex.EncodeToPNG());RenderTexture.active=null;c.targetTexture=null;RenderTexture.ReleaseTemporary(rt);
 }
}
