using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using StillSea;

public static class EchoSetup{
 const string dir="Assets/Echo/";
 class Form {
  readonly List<V> verts=new List<V>();
  readonly List<Color32> colors=new List<Color32>();
  readonly List<int> indices=new List<int>();
  // Longitudinal cross sections, with a separate section series for each foil.
  public void Skin(V[] nodes,V[] sizes,V axis,V span,bool pigment=false,int slices=32){
   int offset=verts.Count;
   for(int j=0;j<(nodes.Length-1)*5+1;j++){
    int h=Min(j/5,nodes.Length-2);float f=j*.2f-h;
    V loft(V[] a){
     V p=a[Max(h-1,0)],q=a[h],r=a[h+1],s=a[Min(h+2,a.Length-1)];
     return q+.5f*f*(r-p+f*(2*p-5*q+4*r-s+f*(3*(q-r)+s-p)));
    }
    V center=loft(nodes),radius=loft(sizes);
    for(int i=0;i<slices;i++){
     float t=2*PI*i/slices;
     V point=center+axis*(Cos(t)*Max(.0001f,radius.x))+span*(Sin(t)*Max(.0001f,radius.y));
     verts.Add(point);
     colors.Add(new Color32((byte)(pigment?255:0),0,0,255));
     if(j==0)continue;
     int a=offset+j*slices+i,b=offset+j*slices+(i+1)%slices;
     indices.Add(a-slices);indices.Add(b-slices);indices.Add(a);
     indices.Add(b-slices);indices.Add(b);indices.Add(a);
    }
   }
  }
  public Mesh Create(){
   V x=V.right,y=V.up,z=V.forward;
   V R(float a,float b)=>new V(a,b,0);
   Skin(new[]{-3.92f*z,-3.55f*z,-3.05f*z,-2.4f*z,-1.65f*z,-.66f*z,.35f*z,1.25f*z,2.12f*z,2.72f*z,3.09f*z,3.38f*z-.075f*y,3.56f*z-.105f*y,3.6f*z-.1f*y},
    new[]{R(0,0),R(.116f,.158f),R(.176f,.275f),R(.257f,.416f),R(.407f,.602f),R(.63f,.78f),R(.78f,.869f),R(.81f,.838f),R(.709f,.729f),R(.588f,.603f),R(.478f,.459f),R(.354f,.267f),R(.181f,.128f),R(0,0)},x,y,true,72);
   Skin(new[]{.57f*y-.16f*z,.89f*y-.2f*z,1.19f*y-.27f*z,1.72f*y-.412f*z,2.13f*y-.55f*z,2.38f*y-.66f*z,2.42f*y-.712f*z},
    new[]{R(1.03f,.217f),R(.664f,.126f),R(.462f,.083f),R(.29f,.054f),R(.156f,.031f),R(.064f,.019f),R(0,0)},z,x);
   foreach(int side in new[]{-1,1}){
    V l=x*side;
    Skin(new[]{l*.47f-y*.38f+1.62f*z,l*.82f-y*.55f+1.28f*z,l*1.22f-y*.71f+.93f*z,l*1.49f-y*.92f+.61f*z,l*1.65f-y*1.06f+.46f*z,l*1.72f-y*1.14f+.4f*z},
     new[]{R(.47f,.202f),R(.533f,.127f),R(.61f,.105f),R(.51f,.08f),R(.318f,.055f),R(0,0)},z,y);
    Skin(new[]{-3.6f*z,l*.22f-3.69f*z,l*.63f-3.75f*z,l*.99f-3.91f*z,l*1.29f-4.15f*z,l*1.41f-4.32f*z},
     new[]{R(.33f,.119f),R(.469f,.101f),R(.366f,.078f),R(.27f,.055f),R(.13f,.025f),R(0,0)},z,y);
    var eye=l*.643f+2.46f*z-.09f*y;
    Skin(new[]{eye-.063f*y,eye,eye+.063f*y},new[]{R(0,0),R(.077f,.045f),R(0,0)},z,x,false,18);
   }
   var m=new Mesh{name="Orcinus • 7.9 m"};m.SetVertices(verts);m.SetColors(colors);m.SetTriangles(indices,0);m.RecalculateNormals();m.bounds=new Bounds(V.zero,new V(5,6,10));return m;
  }
 }

 public static void Build(){
  var scene=EditorSceneManager.OpenScene(dir+"Echo.unity");
  var game=Object.FindFirstObjectByType<EchoDive>();
  var mesh=new Form().Create();
  AssetDatabase.CreateAsset(mesh,dir+"Orcinus.asset");
  var material=new Material(AssetDatabase.LoadAssetAtPath<Shader>(dir+"Orca.shader"));
  material.SetTexture("_DepthAtlas",game.school[0].GetComponent<MeshRenderer>().sharedMaterial.GetTexture("_DepthAtlas"));
  AssetDatabase.CreateAsset(material,dir+"Orcinus.mat");
  var obj=new GameObject("Orcinus",typeof(MeshFilter),typeof(MeshRenderer));
  obj.GetComponent<MeshFilter>().sharedMesh=mesh;
  obj.GetComponent<MeshRenderer>().sharedMaterial=material;
  obj.transform.position=new V(-42,-5,128);game.orca=obj.transform;
  Audio(game);
  EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
  Debug.Log("SOUND orca mesh "+mesh.vertexCount+" fish "+game.school.Length);
 }
 public static void Audio(EchoDive game){
  game.calls=AssetDatabase.LoadAssetAtPath<AudioClip>(dir+"Calls.wav");
  game.surge=AssetDatabase.LoadAssetAtPath<AudioClip>(dir+"Surge.wav");
  EditorUtility.SetDirty(game);
 }
 public static void Package(){
  var opt=new BuildPlayerOptions{scenes=new[]{dir+"Echo.unity"},locationPathName="Stage/Windows13/StillSea.exe",target=BuildTarget.StandaloneWindows64,options=BuildOptions.None};
  var summary=BuildPipeline.BuildPlayer(opt).summary;
  Debug.Log("SOUND BUILD "+summary.result+" errors="+summary.totalErrors+" bytes="+summary.totalSize);
  if(summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new System.Exception("Build failed");
 }
}
