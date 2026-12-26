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
public static class UndertowBuilder {
 const string folder="Assets/Undertow/", model="Assets/Undertow/MakoBay.fbx";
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
 float a=x-2.5f-.83f*Sin(z*.4f);return -3.05f+Min(10,Pow(Max(0,a-1.1f),1.23f)*.73f)-Min(10,Max(0,-x)*.91f)+.37f*Sin(x*1.61f+z*.4f)+.39f*PerlinNoise(x,z);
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
 static void makeReef(){
 grid(142,222,(u,v)=>{float x=-30+u*55,z=-34+v*102;return new V(x,ground(x,z),z);},(u,v)=>Color.white);bake("Sand channel",0);
 var gardens=new List<V>();
 for(int i=0;i<320;i++){
 float z=rnd(-13,53),x=i%4==0?rnd(-4.1f,1):rnd(4.4f,13);
 float a=rnd(.28f,1.64f);var p=new V(x,ground(x,z)-a*.24f,z);
 var r=new V(a*rnd(.9f,1.64f),a*rnd(.85f,1.74f),a*1.3f);
 rock(p,r,rnd(.56f,1.16f));if(x<9.2f)gardens.Add(p+V.up*r.y*.79f);
 }
 for(int j=0;j<21;j++){
 float z=rnd(-.8f,6.8f),x=rnd(5.48f,6.96f);float h=rnd(.89f,1.82f);
 rock(new V(x,-2.42f,z),new V(1.31f,h,1.24f),rnd(.75f,1.27f));gardens.Add(new V(x,-2.49f+h*.84f,z));
 }
 bake("Limestone shelf",1);
 for(int i=0;i<510;i++){
 float z=rnd(-10,48),x=rnd(-1,6),a=rnd(.025f,.21f);
 rock(new V(x,ground(x,z),z),new V(a,a*.64f,a*.81f),rnd(.66f,1.46f));}
 bake("Rubble",1);
 for(int i=0;i<gardens.Count;i++){
 V p=gardens[i];Color c=col(i%2==0?"C97649":"BA4A49");
 if(i%4==0)fan(p-V.up*.18f,1.57f,rnd(.2f,.49f),5,c);
 if(i%4==1)for(int j=0;j<9;j++){
 var foot=p+new V(rnd(-.32f,.32f),-.23f,rnd(-.3f,.3f));float radius=rnd(.049f,.17f);
 var top=foot+new V(rnd(-.25f,.12f),rnd(.42f,1.21f),rnd(-.12f,.12f));
 tube(foot,top,radius*.55f,radius,c,11);tube(top,top+V.up*.026f,radius,radius*.8f,col("EDA978"),11);tube(top+V.up*.026f,top-V.up*.093f,radius*.8f,0,col("381527"),11);
 }
 if(i%4==2)for(int j=0;j<11;j++){
 float b=rnd(0,6.28f),h=rnd(.18f,.55f);var dir=new V(Cos(b),0,Sin(b));
 V mid=p+dir*h+V.up*rnd(-.06f,.34f);
 tube(p-V.up*.13f,mid,.04f,.03f,col("89563C"));
 grid(4,16,(u,v)=>mid+new V(u*h*Cos(v*PI*2),.07f*u+.022f*u*Sin(v*PI*14),u*h*Sin(v*PI*2)),(u,v)=>Color.Lerp(col("A57747"),col("F0C48E"),Pow(u,8)));
 }
 }
 for(int n=0;n<3;n++){
 var p=new V(5.7f+.36f*Sin(n*5),-1.69f,1.47f+2.43f*n);
 fan(p+new V(.49f,0,-.66f),1.78f+Sin(n)*.26f,.49f+.07f*n,6,col("EA754A"));
 for(int j=0;j<6;j++){
 var b=p+new V(rnd(-.32f,.33f),-.36f,rnd(-.43f,.44f));
 var top=b+new V(rnd(-.27f,.12f),rnd(.92f,2.04f),rnd(-.21f,.23f));
 float r=rnd(.084f,.21f);
 float bend=rnd(-.09f,.09f);
 grid(11,16,(u,v)=>V.Lerp(b,top,u)+new V(Sin(u*PI)*bend,0,0)+new V(Cos(PI*2*v),0,Sin(PI*2*v))*r*(.76f+u*.24f+.06f*Sin(u*31+v*12)),(u,v)=>col(j%2==0?"893531":"A55348"));
 tube(top,top+V.up*.026f,r,.82f*r,col("E7A474"),16);
 tube(top+V.up*.026f,top-V.up*.28f,.82f*r,0,col("361421"),16);
 }
 }
 bake("Sea fans and sponges",2);
 foreach(V p in gardens)for(int j=0;j<10;j++){
 float a=rnd(0,6.28f),l=rnd(.27f,1.01f);
 grid(8,2,(u,v)=>p+new V(Cos(a)*(.24f+u*.34f)+.13f*Sin(a+u*4)+(v-.5f)*.14f*Sin(u*PI),l*u-.22f,Sin(a)*(.25f+.32f*u)+(v-.5f)*.07f),(u,v)=>new Color(.09f+.17f*u,.23f+.22f*u,.137f+.06f*u,u));
 }
 bake("Ribbon kelp",3);
 for(int i=0;i<3400;i++){
 V p=new V(rnd(-15,15),rnd(-3,10),rnd(-12,45));float a=rnd(.002f,.012f),b=rnd(.15f,.61f);
 grid(1,1,(u,v)=>p+new V(u*a*1.4f,v*a*1.4f,0),(u,v)=>new Color(b*.7f,b,b));
 }
 bake("Marine snow",7);
 }
 static GameObject reefFish(int type){
 float h=type==0?.073f:type==1?.121f:.092f;
 Color blue=col(type==0?"235469":type==1?"2C5264":"137183");
 Color silver=col(type==0?"A5CFCC":type==1?"A9BBAB":"91CBB5");
 Color tips=col(type==0?"477B84":type==1?"EBA543":"66B8B8");
 float Curve(float u)=>Pow(Max(0,Sin(PI*u)),.65f)*(.55f+.8f*u)+.125f*(1-u);
 grid(21,18,(u,v)=>{
 float r=Curve(u);
 return new V(.052f*r*Cos(v*2*PI),h*r*Sin(v*2*PI)+.012f*Sin(PI*u),-.251f+u*.527f);
 },(u,v)=>{
 float y=Sin(v*2*PI);var c=Color.Lerp(silver,blue,Mathf.SmoothStep(0,1,(y+.08f)*1.62f));
 if(type==1)c=Color.Lerp(c,blue,.74f*Pow(Abs(Cos(u*PI*4.6f+.31f*y)),10));
 if(type==2)c=Color.Lerp(c,col("E6C16B"),.9f*Exp(-Pow((y-.16f)*6,2)));
 return c;
 });
 foreach(int dir in new[]{-1,1}){
 grid(6,4,(u,v)=>new V(.004f*Sin(v*PI),dir*u*.104f,-.226f-.062f*v-.151f*u+Sin(u*PI)*(.022f+.037f*v)),(u,v)=>Color.Lerp(blue,tips,u+.25f));
 grid(4,6,(u,v)=>new V(0,dir*h*(.43f+.84f*u)*Sin(v*PI)+.013f,-.177f+.26f*v-.07f*u),(u,v)=>Color.Lerp(blue,tips,.47f*u));
 grid(3,6,(u,v)=>new V(dir*(.039f+.049f*u),.018f-u*.06f-(1-u)*v*.04f,.114f-.176f*u-v*.044f*(1-u)),(u,v)=>Color.Lerp(blue,tips,v));
 grid(11,2,(u,v)=>{float x=.14f-.058f*Sin(PI*u)+.004f*v,y=.74f*h*(2*u-1);return new V(dir*(.052f*Curve((x+.251f)/.527f)*Sqrt(1-Pow(y/(h*Curve((x+.251f)/.527f)),2))+.001f),y+.011f,x);},(u,v)=>col("39505A"));
 grid(6,2,(u,v)=>new V(dir*(.054f*Curve((.268f-.056f*u+.251f)/.527f)),.002f+u*.006f+.0045f*v,.268f-.056f*u),(u,v)=>col("283646"));
 void eye(float x,float r,Color c){grid(6,10,(a,b)=>new V(dir*x,.026f,.17f)+r*new V(Sin(a*PI)*Cos(b*2*PI),Cos(a*PI),Sin(a*PI)*Sin(b*2*PI)),(a,b)=>c);}
 eye(.037f,.019f,col("CFB777"));eye(.044f,.0155f,col("041B26"));eye(.057f,.003f,col("CDFFF3"));
 }
 return bake(new[]{"Silverside","Amber bar","Gold line"}[type],5);
 }
 static Transform[] fish(){
 var animals=Enumerable.Range(0,3).Select(reefFish).ToArray();var group=new GameObject("Shoals").transform;var list=new List<Transform>();
 for(int i=0;i<136;i++){
 int index=i<3?i:i<48?0:i<82?1:2;
 var f=i<3?animals[i].transform:Object.Instantiate(animals[index]).transform;f.SetParent(group);
 var center=i<48?new V(3.37f,.15f,7.56f):i<82?new V(4.93f,-1.1f,3.55f):new V(1.36f,.71f,21);
 f.position=center+V.Scale(R.insideUnitSphere,new V(1.98f,1.1f,1.62f));f.rotation=Quaternion.Euler(rnd(-14,13),rnd(-86,-44),0);f.localScale=V.one*rnd(.65f,1.26f);list.Add(f);
 }return list.ToArray();
 }
 static void BakeDepth(){
 const int res=1536;
 var z=new float[res*res];
 V toLight(V p){return new V((p.x+.46f*p.y+16)*32,(p.z-.31f*p.y+12)*32,(p.y+16)/32f);}
 foreach(var filter in reef.GetComponentsInChildren<MeshFilter>()){
  if(filter.name=="Marine snow"||filter.name=="Ribbon kelp")continue;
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
 public static void Build(){
 R.InitState(462);var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
 var shader=Shader.Find("StillSea/Tidal");
 for(int i=0;i<mats.Length;i++){var m=new Material(shader);m.SetFloat("_Kind",i);m.enableInstancing=false;AssetDatabase.CreateAsset(m,folder+"Surface"+i+".mat");mats[i]=m;}
 reef=new GameObject("Reef");makeReef();
 BakeDepth();
 var run=new GameObject("Dive").AddComponent<OceanDive>();run.school=fish();
 var sky=GameObject.CreatePrimitive(PrimitiveType.Sphere);sky.name="Open water";Object.DestroyImmediate(sky.GetComponent<Collider>());sky.transform.localScale=V.one*144;sky.GetComponent<Renderer>().sharedMaterial=mats[6];run.sky=sky.transform;
 var pivot=new GameObject("Shark").transform;run.shark=pivot;
 var actor=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(model));
 PrefabUtility.UnpackPrefabInstance(actor,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);
 actor.transform.SetParent(pivot);
 var meshes=actor.GetComponentsInChildren<Renderer>();
 foreach(var mr in meshes){mr.sharedMaterial=mats[4];if(mr.name=="Mantle"||mr.name.Contains("Eye"))Debug.Log("FORM "+mr.name+" "+mr.bounds);}
 var eyes=meshes.Where(m=>m.name.Contains("Eye")).Select(m=>m.bounds.center).ToArray();
 var head=(eyes[0]+eyes[1])*.5f;head.y=0;actor.transform.rotation=Quaternion.FromToRotation(head.normalized,V.forward)*actor.transform.rotation;
 run.swimmer=actor.GetComponent<Animator>();if(!run.swimmer)run.swimmer=actor.AddComponent<Animator>();run.swimmer.cullingMode=AnimatorCullingMode.AlwaysAnimate;
 run.cruise=AssetDatabase.LoadAllAssetsAtPath(model).OfType<AnimationClip>().First(a=>!a.name.StartsWith("__preview__"));
 var cam=new GameObject("Follow camera").AddComponent<Camera>();cam.tag="MainCamera";cam.fieldOfView=54;cam.nearClipPlane=.06f;cam.farClipPlane=100;
 cam.transform.position=new V(1.58f,1.08f,-4.55f);cam.transform.LookAt(new V(2.03f,-.29f,4));run.eye=cam;
 sky.transform.position=cam.transform.position;
 cam.gameObject.AddComponent<AudioListener>();
 AudioSource sound(string file){
 var go=new GameObject(file);go.transform.SetParent(run.transform);
 var src=go.AddComponent<AudioSource>();src.playOnAwake=false;src.spatialBlend=0;
 src.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(folder+"Audio/"+file+".wav");
 if(!src.clip)throw new System.Exception("Missing "+file);
 return src;
 }
 run.sea=sound("Deep");run.wake=sound("Wake");run.shoal=sound("Scatter");
 AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(scene,folder+"Undertow.unity");
 Preview();
 }
 public static void Preview(){
 EditorSceneManager.OpenScene(folder+"Undertow.unity");var cam=Camera.main;
 Snap(cam,"Near");cam.transform.position=new V(3.91f,.36f,1.85f);cam.transform.LookAt(new V(.13f,.043f,.13f));Snap(cam,"Profile");cam.transform.position=new V(1.19f,-.48f,1.09f);cam.transform.LookAt(new V(4.58f,-1.17f,3.6f));Snap(cam,"School");}
 static void Snap(Camera cam,string file){
 var rt=new RenderTexture(1280,720,24);cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;
 var tex=new Texture2D(1280,720,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,1280,720),0,0);tex.Apply();
 File.WriteAllBytes(file+".png",tex.EncodeToPNG());RenderTexture.active=null;cam.targetTexture=null;rt.Release();
 Debug.Log("SCENE READY "+ShaderUtil.ShaderHasError(Shader.Find("StillSea/Tidal")));
 }
}
}














