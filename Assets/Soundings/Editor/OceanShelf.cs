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
public static partial class OceanShelf {
 const string folder="Assets/Soundings/";
 static List<V> vertices=new List<V>();static List<int> ix=new List<int>();static List<Color> colors=new List<Color>();
 static GameObject reef;static Material[] mats=new Material[12];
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
 float local=Lerp(old,basin,blend);
 float west=SmoothStep(0,1,(-x-41)/18),north=SmoothStep(0,1,(z-102)/22);
 float ridges=PerlinNoise(x*.062f,z*.058f);
 float relief=1.55f*Sin(z*.21f+x*.09f)+.25f*Sin(x*.86f+z*.15f)+2.2f*(ridges-.5f);
 float coral=-5.65f+relief;
 float harbor=-14.48f+.28f*relief;
 float offshore=-17f+2*relief;
 float cut=Abs(x+75+5*Sin((z-180)*.109f));
 float canyon=-36+1.3f*relief+21*SmoothStep(0,1,(cut-8)/14);
 float remote=Lerp(coral,harbor,SmoothStep(0,1,(z-48)/25));
 remote=Lerp(remote,offshore,SmoothStep(0,1,(z-104)/18));
 remote=Lerp(remote,canyon,SmoothStep(0,1,(z-135)/37));
 return Lerp(local,remote,Max(west,north));
 }
 static void rock(V pos,V r,float scale){
 float seed=rnd(0,60);
 grid(9,14,(u,v)=>{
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
  reef=GameObject.Find("Reef");R.InitState(9713);
  for(int i=0;i<mats.Length;i++){
   mats[i]=new Material(Shader.Find("StillSea/SoundingsBed"));mats[i].SetFloat("_Kind",i);
   AssetDatabase.CreateAsset(mats[i],folder+"Surface"+i+".mat");
  }
  foreach(var r in reef.GetComponentsInChildren<MeshRenderer>())r.sharedMaterial=mats[(int)r.sharedMaterial.GetFloat("_Kind")];
  GameObject.Find("Open water").GetComponent<MeshRenderer>().sharedMaterial=mats[6];
  Object.DestroyImmediate(reef.transform.Find("Sand channel").gameObject);
  grid(395,555,(u,v)=>{float x=-166+u*197,z=-40+v*277;return new V(x,ground(x,z),z);},(u,v)=>Color.white);
  bake("Sand channel",0);
  var gardens=new List<V>();var abyss=new List<V>();
  for(int i=0;i<526;i++){
   float x=rnd(-147,14),z=rnd(-23,229);
   if(x>-54&&z<112||Abs(x+89)<22&&Abs(z-90)<13)continue;
   float a=rnd(.65f,4.55f),h=a*rnd(.75f,1.62f);
   if(z<63){a*=.56f;h*=.45f;}
   V p=new V(x,ground(x,z)-h*.35f,z);
   rock(p,new V(a,h,a*rnd(.68f,1.59f)),rnd(.54f,1.31f));
   if(z<64&&x<-47)gardens.Add(p+V.up*h*.78f);
   if(z>150)abyss.Add(p+V.up*h*.75f);
  }
  for(int i=0;i<82;i++){
   float angle=rnd(0,PI*2),r=rnd(4.5f,15f);
   float x=-78+r*Cos(angle),z=29+r*Sin(angle),a=rnd(.61f,1.72f);
   V p=new V(x,ground(x,z),z);
   rock(p,V.one*a,rnd(.7f,1.2f));gardens.Add(p+V.up*a*.79f);
  }
  for(int i=0;i<38;i++)foreach(int side in new[]{-1,1}){
   float z=147+i*2.04f;
   float x=-75-5*Sin((z-180)*.109f)+side*rnd(11,16);
   float y=ground(x,z),a=rnd(2.2f,4.7f),h=Min(-5-y,rnd(8,20));
   for(int j=0;j<5;j++){
    V p=new V(x+side*.48f*j,y+h*j*.21f,z);
    rock(p,new V(a-j*.27f,3.6f+rnd(-.6f,.6f),a*1.12f),rnd(.8f,1.19f));
    if(j%2==0)abyss.Add(p+V.up*2.83f-V.right*side*(a-j*.29f)*.51f);
   }
  }
  for(int j=0;j<48;j++){
   float x=-76+rnd(-10,10),z=180+rnd(-14,14);
   if(Abs(x+76)<3.8f&&Abs(z-180)<5)continue;
   V p=new V(x,ground(x,z),z);
   float a=rnd(.52f,1.76f),h=rnd(1.2f,8);
   rock(p,new V(a,h,a),.8f);abyss.Add(p+V.up*h*.88f);
  }
  bake("Escarpments",1);
  foreach(var p in gardens) Garden(p);
  bake("Atolls",9);
  foreach(var p in abyss){
   for(int i=0;i<8;i++){
    var foot=p+new V(rnd(-.8f,.8f),-.44f,rnd(-.8f,.8f));
    var tip=foot+new V(rnd(-.2f,.2f),rnd(.66f,1.84f),rnd(-.2f,.2f));
    tube(foot,tip,.027f,.009f,col("256594"),4);
    var c=col(i%4==0?"BB92FA":"54F7E2");
    grid(4,7,(u,v)=>tip+new V(.089f*Sin(u*PI)*Cos(v*PI*2),.17f*Cos(u*PI),.089f*Sin(u*PI)*Sin(v*PI*2)),(u,v)=>c);
   }
  }
  bake("Lanterns",11);
  Freighter();
  foreach(var p in SoundingsDive.Sites){
   var ring=col("B48440");
   float floor=ground(p.x,p.z);
   tube(new V(p.x,floor-.6f,p.z),p,.055f,.025f,col("4C585C"));
   tube(p-V.up*.51f,p+V.up*.44f,.22f,.22f,ring,12);
   for(int i=-1;i<=1;i+=2)tube(p+V.up*.41f*i,p+V.up*.56f*i,.33f,.32f,col("6B8586"),16);
  }
  bake("Anchors",8);
  foreach(var p in SoundingsDive.Sites){
   tube(p-V.up*.32f,p+V.up*.31f,.245f,.245f,col("FFD876"),18);
   for(int i=0;i<3;i++){
    float radius=.38f+.125f*i;
    grid(30,5,(u,v)=>p+new V(Cos(u*PI*2)*(radius+.016f*Sin(v*PI*2)),.7f+.26f*i+Cos(v*PI*2)*.016f,Sin(u*PI*2)*(radius+.016f*Sin(v*PI*2))),(u,v)=>col("92FFF6"));
   }
  }
  bake("Signals",10);
  for(int i=0;i<15000;i++){
   V p=new V(rnd(-135,8),rnd(-31,4),rnd(-13,213));float radius=rnd(.003f,.022f);
   grid(1,1,(u,v)=>p+new V(u*radius,v*radius,0),(u,v)=>new Color(.36f,.56f,.59f));
  }
  bake("Spray",7);
  BakeDepth();return mats;
 }
 static void Garden(V p){
  string[] colors={"DD6839","C7495A","D38254","AF5668","CA9E69"};
  Color baseColor=col(colors[R.Range(0,colors.Length)]);
  int k=R.Range(0,4);
  if(k==0){
   fan(p-V.up*.41f,1.57f,rnd(.38f,.78f),6,baseColor);
   fan(p-V.up*.31f,1.16f,rnd(.24f,.42f),5,col("FFAC67"));
  }else if(k==1){
   for(int j=0;j<15;j++){
    float a=rnd(.041f,.168f);V root=p+new V(rnd(-.52f,.52f),-.47f,rnd(-.51f,.51f)),tip=root+new V(rnd(-.3f,.3f),rnd(.72f,1.6f),rnd(-.21f,.21f));
    tube(root,tip,a*.48f,a,baseColor,8);
    tube(tip,tip+V.up*.04f,a,a*.7f,col("FFCD9A"),8);
    tube(tip+V.up*.04f,tip-V.up*.16f,a*.7f,0,col("451633"),8);
   }
  }else{
   tube(p-V.up*.65f,p+V.up*.92f,.24f,.08f,baseColor);
   for(int j=0;j<6;j++){
    V center=p+new V(.24f*Sin(j*2.4f),j*.21f-.14f,.29f*Cos(j*2.4f));
    float a=rnd(.51f,1.14f)*(1-j*.082f);
    grid(5,26,(u,v)=>{
     float r=a*u*(1+.11f*Sin(PI*12*v+3*u)+.051f*Sin(22*PI*v));
     return center+new V(r*Sin(PI*2*v),r*(.27f+.11f*Cos(PI*14*v))+.032f*Sin(u*49),r*Cos(PI*2*v));
    },(u,v)=>Color.Lerp(baseColor*.58f,col("FFD9A5"),Pow(u,6)));
   }
  }
 }
 static void BakeDepth(){
 const int res=2048;
 var z=new float[res*res];
 V toLight(V p){return new V((p.x+.46f*p.y+168)*8,(p.z-.31f*p.y+24)*8,(p.y+40)/56f);}
 foreach(var filter in reef.GetComponentsInChildren<MeshFilter>()){
  if(filter.name=="Marine snow"||filter.name=="Ribbon kelp"||filter.name=="Canopy"||filter.name=="Drift"||filter.name=="Spray"||filter.name=="Signals")continue;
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
