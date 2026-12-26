using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Linq;
using System.Collections.Generic;
using System.IO;
using V=UnityEngine.Vector3;
using R=UnityEngine.Random;
using static UnityEngine.Mathf;
namespace StillSea {
public static class FathomBed {
 const string folder="Assets/Fathom/";
 static List<V> vertices=new List<V>();static List<int> ix=new List<int>();static List<Color> colors=new List<Color>();
 static GameObject reef;static Material[] mats=new Material[8];
 static float rnd(float lo=0,float hi=1)=>R.Range(lo,hi);
 static Color col(string hex){ColorUtility.TryParseHtmlString("#"+hex,out var c);return c;}
 static void grid(int n,int m,System.Func<float,float,V> fn,System.Func<float,float,Color> paint){
 for(int i=0;i<=n;i++)for(int j=0;j<=m;j++){
 float a=(float)i/n,b=(float)j/m;int k=vertices.Count;
 vertices.Add(fn(a,b));colors.Add(paint(a,b));
 if(i*j>0)ix.AddRange(new[]{k-m-2,k-m-1,k,k-m-2,k,k-1});
 }}
 static GameObject bake(string name,int kind){
 var mesh=new Mesh{name=name,indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};mesh.SetVertices(vertices);mesh.SetColors(colors);mesh.SetTriangles(ix,0);mesh.RecalculateNormals();mesh.RecalculateBounds();
 AssetDatabase.CreateAsset(mesh,folder+name+".asset");vertices.Clear();colors.Clear();ix.Clear();
 var go=new GameObject(name);go.transform.SetParent(reef.transform);go.AddComponent<MeshFilter>().sharedMesh=mesh;go.AddComponent<MeshRenderer>().sharedMaterial=mats[kind];return go;
 }
 static float ground(float x,float z){
 float a=x-2.5f-.83f*Sin(z*.4f);float old=-3.05f+Min(10,Pow(Max(0,a-1.1f),1.23f)*.73f)-Min(10,Max(0,-x)*.91f)+.37f*Sin(x*1.61f+z*.4f)+.39f*PerlinNoise(x,z);
 float shelf=-3.6f-2.4f*PerlinNoise(x*.09f,z*.077f)+.43f*Sin(x*1.05f+.71f*z);
 float pass=x+14+Sin(z*.2f)*5;
 float basin=Lerp(shelf,-13.75f+2.23f*PerlinNoise(x*.16f,z*.079f),SmoothStep(0,1,(z-55)/19));
 basin+=SmoothStep(0,1,(Abs(pass)-9)/12)*SmoothStep(0,1,(z-56)/17)*5.9f;
 basin+=SmoothStep(0,1,(-x-32)/11)*3.3f+SmoothStep(0,1,(x-2)/9)*5.8f;
 float blend=Max(SmoothStep(0,1,(z-40)/17),SmoothStep(0,1,(-x-7)/12));
 return Lerp(old,basin,blend);
 }
 static void rock(V pos,V r,float scale){
 float seed=rnd(0,60);
 grid(14,21,(u,v)=>{
 float a=PI*u,b=PI*2*v;V h=new V(Sin(a)*Cos(b),Cos(a),Sin(a)*Sin(b));
 float q=.73f+.44f*PerlinNoise(h.x*1.9f+h.y+seed,h.z*2+h.y)+.13f*PerlinNoise(h.x*8+h.z*3+seed,h.z*6+h.y*9);
 return pos+V.Scale(h,r)*q;
 },(u,v)=>new Color(scale,scale,scale,1-u));
 }
 static void tube(V p,V tip,float r,float end,Color c,int sides=7){
 V dir=(tip-p).normalized,right=V.Cross(dir,Abs(dir.x)>.88f?V.up:V.right).normalized,fwd=V.Cross(dir,right);
 grid(1,sides,(u,v)=>V.Lerp(p,tip,u)+(Cos(2*PI*v)*right+Sin(2*PI*v)*fwd)*Lerp(r,end,u),(u,v)=>c*(.75f+u*.25f));
 }
 static void fan(V p,float ang,float len,int level,Color c){
 var tip=p+new V(Cos(ang),Sin(ang),rnd(-.22f,.22f))*len;
 tube(p,tip,len*.071f,len*.044f,c,4);
 if(level>0){fan(tip,ang+rnd(.18f,.56f),len*.76f,level-1,c);fan(tip,ang-rnd(.24f,.6f),len*.78f,level-1,c);}
 }

 public static Material[] Build(){
  R.InitState(4879);
  reef=GameObject.Find("Reef");
  var shader=Shader.Find("StillSea/FathomBed");
  for(int i=0;i<8;i++){
   mats[i]=new Material(shader);mats[i].SetFloat("_Kind",i);
   AssetDatabase.CreateAsset(mats[i],folder+"Sea"+i+".mat");
  }
  foreach(var r in reef.GetComponentsInChildren<MeshRenderer>())r.sharedMaterial=mats[(int)r.sharedMaterial.GetFloat("_Kind")];
  GameObject.Find("Open water").GetComponent<MeshRenderer>().sharedMaterial=mats[6];
  Object.DestroyImmediate(reef.transform.Find("Sand channel").gameObject);
  grid(216,368,(u,v)=>{float x=-69+u*96,z=-42+v*178;return new V(x,ground(x,z),z);},(u,v)=>Color.white);
  bake("Sand channel",0);
  var crowns=new List<V>();
  for(int i=0;i<345;i++){
   float z=rnd(-24,119),x=rnd(-53,11);
   if(z<49&&x>-8)continue;
   float a=rnd(.34f,2.3f),h=a*rnd(.56f,1.65f);
   if(z>63&&Abs(x+14+Sin(z*.2f)*5)>9&&i%3==0){a*=1.48f;h+=rnd(2,6);}
   V p=new V(x,ground(x,z)-h*.32f,z);
   rock(p,new V(a,h,a*rnd(.74f,1.6f)),rnd(.43f,1.03f));crowns.Add(p+V.up*h*.86f);
  }
  // Submerged basalt pinnacles along the two rims of the canyon.
  foreach(int side in new[]{-1,1})for(int i=0;i<14;i++){
   float z=65+3.52f*i,x=-14-5*Sin(z*.2f)+side*rnd(10,14);
   float h=rnd(4.1f,10f);V p=new V(x,ground(x,z),z);
   for(int j=0;j<4;j++){
    float a=3.52f-j*.61f;
    rock(p+V.up*h*.22f*j+V.right*j*side*.32f,new V(a,h*.35f,a*1.2f),rnd(.52f,.92f));
   }
   crowns.Add(p+V.up*h*.94f+V.right*side*.94f);
  }
  bake("Basalt",1);
  foreach(V p in crowns){
   if(p.y>2)continue;
   if(rnd()<.55f)fan(p-V.up*.27f,1.57f,rnd(.27f,.59f),5,col(p.z<62?"C87447":"CE8589"));
   else for(int i=0;i<8;i++){
    var foot=p+new V(rnd(-.44f,.44f),-.35f,rnd(-.44f,.44f));
    float rad=rnd(.06f,.16f);var rim=foot+new V(rnd(-.21f,.21f),rnd(.65f,1.37f),rnd(-.23f,.23f));
    tube(foot,rim,rad*.64f,rad,col("A76244"),8);tube(rim,rim+V.up*.03f,rad,rad*.82f,col("FFD594"),8);
    tube(rim+V.up*.03f,rim-V.up*.16f,rad*.82f,0,col("361A25"),8);
   }
  }
  bake("Gorgonians",2);
  for(int i=0;i<220;i++){
   float z=rnd(28,66),x=rnd(-44,6);
   if(Abs(x+6+Sin(z*.19f)*4)<3.8f||x>3&&z<47)continue;
   var root=new V(x,ground(x,z)-.22f,z);
   for(int j=0;j<4;j++){
    float ang=rnd(0,6.28f),h=rnd(1.7f,7.4f),w=rnd(.09f,.26f),lean=rnd(.3f,1.45f);
    Color tint=col(j%2==0?"4D7037":"7C8143");
    grid(19,3,(u,v)=>{
     float a=ang+u*2.8f+.63f*Sin(u*7+ang),span=(v-.5f)*w*Pow(Sin(PI*u)*.94f+.06f,.34f);
     return root+new V(lean*u*Cos(ang)+.38f*Sin(u*5+ang)+span*Cos(a),h*u+.028f*Sin(u*36+v*2),lean*u*Sin(ang)+.31f*Cos(u*5+ang)+span*Sin(a));
    },(u,v)=>{var c=tint*(.32f+.8f*u+.12f*Sin(PI*v));c.a=u*1.7f;return c;});
   }
  }
  bake("Canopy",3);
  for(int i=0;i<13800;i++){
   V p=new V(rnd(-49,14),rnd(-12,6),rnd(-19,114));if(p.z<38&&p.x>-12&&p.y>-3)continue;
   float r=rnd(.003f,.014f),k=rnd(.16f,.55f);
   grid(1,1,(u,v)=>p+new V(u*r,v*r,.34f*u*r),(u,v)=>new Color(.71f*k,k,k));
  }
  bake("Drift",7);BakeDepth();return mats;
 }
 static void BakeDepth(){
 const int res=2048;
 var z=new float[res*res];
 V toLight(V p){return new V((p.x+.46f*p.y+72)*16,(p.z-.31f*p.y+18)*16,(p.y+16)/32f);}
 foreach(var filter in reef.GetComponentsInChildren<MeshFilter>()){
  if(filter.name=="Marine snow"||filter.name=="Ribbon kelp"||filter.name=="Canopy"||filter.name=="Drift")continue;
  var mesh=filter.sharedMesh;
  var pts=mesh.vertices.Select(toLight).ToArray();
  var ind=mesh.triangles;
  for(int i=0;i<ind.Length;i+=3){
   var a=pts[ind[i]];var b=pts[ind[i+1]];var c=pts[ind[i+2]];
   float det=(b.x-a.x)*(c.y-a.y)-(b.y-a.y)*(c.x-a.x);if(Abs(det)<.0001f)continue;
   int x0=Max(0,FloorToInt(Min(a.x,Min(b.x,c.x)))),x1=Min(res-1,CeilToInt(Max(a.x,Max(b.x,c.x))));
   int y0=Max(0,FloorToInt(Min(a.y,Min(b.y,c.y)))),y1=Min(res-1,CeilToInt(Max(a.y,Max(b.y,c.y))));
   for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++){
    float u=((x+.5f-a.x)*(c.y-a.y)-(y+.5f-a.y)*(c.x-a.x))/det;
    float v=((y+.5f-a.y)*(b.x-a.x)-(x+.5f-a.x)*(b.y-a.y))/det;
    if(u<0||v<0||u+v>1)continue;
    int id=x+y*res;z[id]=Max(z[id],a.z*(1-u-v)+b.z*u+c.z*v);
   }
  }
 }
 var tex=new Texture2D(res,res,TextureFormat.R16,false,true);tex.wrapMode=TextureWrapMode.Clamp;
 tex.SetPixelData(z.Select(f=>(ushort)Clamp((int)(65535*f),0,65535)).ToArray(),0);tex.Apply(false,true);
 AssetDatabase.CreateAsset(tex,folder+"ReefLight.asset");
 foreach(var m in mats){m.SetTexture("_DepthAtlas",tex);EditorUtility.SetDirty(m);}
 }
}
}
