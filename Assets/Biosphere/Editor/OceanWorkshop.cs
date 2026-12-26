using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using StillSea;
public static class OceanWorkshop {
 const string dir="Assets/Biosphere/";
 class Animal {
  readonly List<V> verts=new List<V>();
  readonly List<int> tris=new List<int>();
  readonly List<Color> tint=new List<Color>();
  readonly int rings,steps;
  public Animal(int lod){ rings=new[]{36,20,12}[lod]; steps=lod==0?3:1;}
  // A section stores the centre and the radii along two perpendicular axes.
  void Loft(V a,V b,int region,params (V p,float r,float w)[] line){
   int offset=verts.Count,n=region==0?rings:Max(8,rings/2);
   for(int j=0;j<=(line.Length-1)*steps;j++){
    int h=Min(j/steps,line.Length-2);
    float t=(float)j/steps-h;
    var q=line[h];var s=line[h+1];
    var prior=line[Max(0,h-1)];var next=line[Min(line.Length-1,h+2)];
    float curve(float l,float m,float n1,float o)=>Max(0,m+.5f*t*((n1-l)+t*((2*l-5*m+4*n1-o)+t*(3*(m-n1)+o-l))));
    V mid=V.Lerp(q.p,s.p,t);
    float r=curve(prior.r,q.r,s.r,next.r),w=curve(prior.w,q.w,s.w,next.w);
    for(int i=0;i<n;i++){
     float phi=2*PI*i/n;
     verts.Add(mid+a*(r*Cos(phi))+b*(w*Sin(phi)));
     tint.Add(new Color(region/8f,(float)j/((line.Length-1)*steps),.5f+.5f*Cos(phi),1));
     if(j==0)continue;
     int u=offset+j*n+i,v=offset+j*n+(i+1)%n;
     tris.Add(u-n);tris.Add(v-n);tris.Add(u);tris.Add(v-n);tris.Add(v);tris.Add(u);
    }
   }
  }
  public Mesh Shape(int k){
   V x=V.right,y=V.up,z=V.forward;
   bool shark=k>=9&&k<=11,angel=k==7,lantern=k==8;
   float r=k==9?.081f:k==10?.109f:k==11?.115f:angel?.079f:lantern?.068f:.098f;
   float d=shark?r*1.03f:angel?.251f:lantern?.102f:.175f;
   float tip=k==10?.049f:shark?.028f:.12f;
   Loft(x,y,0,(-.38f*z,0,0),(-.34f*z,.18f*r,.23f*d),(-.28f*z,.29f*r,.36f*d),
    (-.21f*z,.51f*r,.57f*d),(-.125f*z,.75f*r,.805f*d),(-.024f*z,.91f*r,.949f*d),
    (.093f*z,r,d),(.177f*z,.98f*r,.974f*d),(.266f*z,.891f*r,.887f*d),
    (.34f*z,.73f*r,.731f*d),(.398f*z,.535f*r,.538f*d),
    (.452f*z-y*.006f,(k==10?.419f:.279f)*r,.274f*d),(.482f*z-y*.009f,tip*r,tip*d),(.485f*z-y*.009f,0,0));
   if(shark){
    float fin=k==9?.132f:k==10?.116f:.15f;
    Loft(z,x,1,(y*(d*.67f)+z*.031f,.111f,.03f),(y*d+z*.023f,.074f,.016f),
     (y*(d+fin*.31f)-z*.002f,.048f,.012f),(y*(d+fin*.72f)-z*.029f,.024f,.006f),(y*(d+fin)-z*.066f,0,0));
    Loft(z,x,1,(y*(d*.35f)-z*.24f,.043f,.009f),(y*(d*.68f)-z*.247f,.025f,.006f),(y*(d*.93f)-z*.277f,0,0));
   }
   foreach(int side in new[]{1,-1}){
    V l=side*x;
    float height=shark?(side>0?.189f:k==11?.154f:.094f):angel?.114f:lantern?.089f:.12f;
    float tail=shark?(side>0?.524f:.456f):.495f;
    Loft(z,x,2,(-z*.363f,.049f,.018f),(-z*.401f+y*(height*.32f*side),shark?.044f:.068f,.012f),
     (-z*((tail+.41f)*.5f)+y*(height*.73f*side),shark?.028f:.049f,.007f),(-z*tail+y*(height*side),0,0));
    V joint=l*(.66f*r)+z*.19f-y*(.32f*d);
    float wing=shark?(k==9?.254f:.29f):.16f;
    Loft(z,y,3,(joint,.055f,.016f),(joint+l*(wing*.24f)-z*.053f,.064f,.014f),
     (joint+l*(wing*.63f)-z*.127f-y*.032f,.042f,.009f),(joint+l*(wing*.86f)-z*.187f-y*.044f,.021f,.005f),
     (joint+l*wing-z*.239f-y*.047f,0,0));
    if(shark)Loft(z,y,3,(-.137f*z-y*(d*.53f),.051f,.011f),(-.17f*z+l*.072f-y*(d*.68f),.034f,.01f),(-.21f*z+l*.105f-y*(d*.77f),0,0));
    else Loft(z,x,1,(y*(d*.48f*side),.229f,.026f),(-z*.04f+y*(d*.86f*side),.184f,.013f),
     (-z*.092f+y*(d*1.04f*side),.14f,.009f),(-z*.178f+y*(d*1.19f*side),.071f,.006f),(-z*.32f+y*(d*(angel?1.38f:1.07f)*side),0,0));
    V eye=z*.348f+l*(.70f*r)+y*(d*(shark?.018f:.24f));
    float e=shark?.009f:lantern?.045f:.03f;
    Loft(z,y,4,(eye-l*e*.8f,0,0),(eye,e,e),(eye+l*e*.55f,.75f*e,.75f*e),(eye+l*e*.73f,0,0));
   }
   var m=new Mesh();m.SetVertices(verts);m.SetColors(tint);m.SetTriangles(tris,0);m.RecalculateNormals();m.bounds=new Bounds(V.zero,new V(1.3f,1,1.2f));return m;
  }
 }
 public static void Build(){
  var scene=EditorSceneManager.OpenScene(dir+"Biosphere.unity");
  var dive=Object.FindFirstObjectByType<PelagicDive>();
  var fish=new List<Transform>(dive.school);
  var meshes=new List<Mesh>(dive.detail);
  var shader=AssetDatabase.LoadAssetAtPath<Shader>(dir+"Wildlife.shader");
  var atlas=fish[0].GetComponent<MeshRenderer>().sharedMaterial.GetTexture("_DepthAtlas");
  Material[] mats=new Material[13];
  for(int k=7;k<=12;k++){
   string name=OceanGrowth.Prey[k].Name;
   for(int lod=0;lod<3;lod++){
    var mesh=new Animal(lod).Shape(k);mesh.name=name+" L"+lod;
    AssetDatabase.CreateAsset(mesh,dir+mesh.name+".asset");meshes.Add(mesh);
   }
   var mat=new Material(shader){enableInstancing=true};mat.SetTexture("_DepthAtlas",atlas);mat.SetFloat("_Species",k);
   AssetDatabase.CreateAsset(mat,dir+name+".mat");mats[k]=mat;
  }
  var group=new GameObject("Resident wildlife").transform;
  int count=0;
  foreach(var g in dive.packs){
   count+=g.n;if(g.kind<7)continue;
   for(int j=0;j<g.n;j++){
    var go=new GameObject(OceanGrowth.Prey[g.kind].Name,typeof(MeshRenderer),typeof(MeshFilter));
    var tr=go.transform;tr.SetParent(group,false);
    float a=j*2.4f,rad=g.n==1?0:Sqrt(j*.16f);
    V pos=g.Path(0)+new V(Cos(a)*rad,.35f*Sin(j*1.8f),Sin(a)*rad);
    pos.y=Max(dive.FloorAt(pos)+g.size*.33f,pos.y);
    tr.position=pos;tr.localScale=V.one*(g.size*(.915f+.17f*PelagicDive.Noise(j+24)));
    var view=go.GetComponent<MeshRenderer>();view.sharedMaterial=mats[g.kind];view.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
    go.GetComponent<MeshFilter>().sharedMesh=meshes[g.kind*3];fish.Add(tr);
   }
  }
  if(count!=fish.Count||meshes.Count!=39)throw new System.Exception("Fish array mismatch");
  dive.school=fish.ToArray();dive.detail=meshes.ToArray();EditorUtility.SetDirty(dive);
  EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("SOUND residents "+count);
 }
 public static void Package(){
  var opt=new BuildPlayerOptions{scenes=new[]{dir+"Biosphere.unity"},locationPathName="Stage/Windows14/StillSea.exe",target=BuildTarget.StandaloneWindows64,options=BuildOptions.None};
  var report=BuildPipeline.BuildPlayer(opt).summary;
  Debug.Log("SOUND BUILD "+report.result+" errors="+report.totalErrors);
  if(report.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new System.Exception("Build failed");
 }
}
