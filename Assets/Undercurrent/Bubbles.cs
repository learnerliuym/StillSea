using UnityEngine;
using V=UnityEngine.Vector3;
namespace StillSea {
public partial class UndercurrentDive {
 const int Capacity=104;
 struct Bubble{public V p,velocity; public float life,size;}
 Bubble[] bubbles=new Bubble[Capacity];
 V[] points=new V[Capacity*4];
 Color32[] tint=new Color32[Capacity*4];
 int cursor;
 Mesh mist;
 Material froth;
 void MakeMist(){
  var go=new GameObject("Bite • bubbles");go.transform.SetParent(transform,false);
  mist=new Mesh{name="Air"};mist.MarkDynamic();
  go.AddComponent<MeshFilter>().sharedMesh=mist;
  froth=new Material(Resources.Load<Shader>("FathomMist"));
  go.AddComponent<MeshRenderer>().sharedMaterial=froth;
  var uv=new Vector2[points.Length];var triangles=new int[6*Capacity];
  for(int i=0;i<Capacity;i++){
   int k=i*4,l=i*6;
   uv[k]=new Vector2(-1,-1);uv[k+1]=new Vector2(1,-1);uv[k+2]=new Vector2(1,1);uv[k+3]=new Vector2(-1,1);
   triangles[l]=k;triangles[l+1]=k+1;triangles[l+2]=k+2;
   triangles[l+3]=k;triangles[l+4]=k+2;triangles[l+5]=k+3;
  }
  mist.vertices=points;mist.uv=uv;mist.colors32=tint;mist.triangles=triangles;
 }
 void ClearMist(){if(mist)Destroy(mist);if(froth)Destroy(froth);}
 void ClearBubbles(){System.Array.Clear(bubbles,0,Capacity);UpdateMist(0);}
 void ScatterBubbles(){
  for(int i=0;i<18;i++){
   V dir=Random.onUnitSphere;
   bubbles[cursor]=new Bubble{p=Mouth+dir*(.15f+.19f*Body),velocity=dir*Random.Range(.31f,1.55f)+V.up*.35f,life=Random.Range(.33f,.99f),size=Random.Range(.009f,.036f)*(.44f+.56f*Body)};
   cursor=(cursor+1)%Capacity;
  }
 }
 void UpdateMist(float dt){
  V right=eye.transform.right,up=eye.transform.up;
  for(int i=0;i<Capacity;i++){
   ref Bubble b=ref bubbles[i];
   int j=4*i;
   if(b.life<=0){points[j]=points[j+1]=points[j+2]=points[j+3]=shark.position;continue;}
   b.life-=dt;b.p+=dt*b.velocity;b.velocity=V.Lerp(b.velocity,V.up*.67f,dt*2.3f);
   V x=right*b.size,y=up*b.size;
   points[j]=b.p-x-y;points[j+1]=b.p+x-y;points[j+2]=b.p+x+y;points[j+3]=b.p-x+y;
   tint[j]=tint[j+1]=tint[j+2]=tint[j+3]=new Color(1,1,1,Mathf.Clamp01(b.life*2));
  }
  mist.vertices=points;mist.colors32=tint;mist.bounds=new Bounds(shark.position,V.one*30);
 }
}
}


