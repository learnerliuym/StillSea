using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
namespace StillSea {
public static partial class OceanShelf {
 static void Box(V p,float x,float y,float z,Color c){
  V a=new V(x*.5f,0,0),b=new V(0,y*.5f,0),d=new V(0,0,z*.5f);
  void Face(V center,V tangent,V bitangent){
   grid(1,1,(u,v)=>center+tangent*(u*2-1)+bitangent*(v*2-1),(u,v)=>c);
  }
  foreach(float sign in new[]{-1f,1f}){Face(p+a*sign,b,d);Face(p+b*sign,a,d);Face(p+d*sign,a,b);}
 }
 static void Freighter(){
  var iron=col("614942");var rust=col("984E32");var edge=col("9A765B");var paint=col("B0A18A");var dark=col("101919");
  float Width(float x)=>4.2f*(1-.92f*Pow(Max(0,(x-7)/12),1.58f)-.57f*Pow(Max(0,(-x-12)/7),2));
  float Top(float x)=>1.63f*Pow(Max(0,(x-10)/9),2)+.76f*Pow(Max(0,(-x-13)/6),2);
  V Shell(float x,float t,int side)=>new V(x,Top(x)-7.62f*t,side*Width(x)*(1-.77f*Pow(t,3.31f)));
  for(int i=0;i<34;i++){
   float x1=Lerp(-19,19,i/34f),x2=Lerp(-19,19,(i+1)/34f);
   Color c=Color.Lerp(col("61524B"),rust,rnd(0,.61f));
   foreach(int side in new[]{1,-1}){
    var outside=V.forward*side;
    grid(2,10,(u,v)=>Shell(Lerp(x1,x2,u),v,side),(u,v)=>v>.67f?rust*.52f:c);
    for(int j=0;j<4;j++){
     float t=j*.176f;
     tube(Shell(x1,t,side),Shell(x2,t,side),.042f,.042f,j==0?edge:iron,5);
    }
    tube(Shell(x1,0,side),Shell(x1,.54f,side),.037f,.041f,edge,5);
    if(i%2==1){
     V hole=Shell(x1,.114f,side);
     tube(hole,hole+outside*.102f,.269f,.264f,edge,14);
     tube(hole+outside*.102f,hole+outside*.123f,.194f,.191f,dark,14);
    }
    if(i<6||i>25||i%7!=3){
     V post=Shell(x1,0,side);
     tube(post,post+V.up,.045f,.039f,edge,5);
     foreach(float h in new[]{.45f,.96f})tube(post+V.up*h,Shell(x2,0,side)+V.up*h,.029f,.031f,iron,5);
    }
   }
   grid(3,4,(u,v)=>Shell(Lerp(x1,x2,u),0,1)-V.forward*(2*v*Width(Lerp(x1,x2,u))),(u,v)=>iron);
  }
  foreach(int n in new[]{-1,1})grid(5,11,(u,v)=>V.Lerp(Shell(n*19,v,1),Shell(n*19,v,-1),u),(u,v)=>iron);
  // Raised wheelhouse, frame by frame glazing, funnel, bridge wings and weathered rails.
  Box(new V(-8,1.26f,0),9,2.55f,6.7f,paint);
  Box(new V(-7,2.59f,0),11,.24f,8.9f,rust);
  Box(new V(-6,3.56f,0),6.9f,1.93f,6.82f,paint);
  Box(new V(-6,4.59f,0),7.6f,.23f,7.31f,edge);
  foreach(int side in new[]{1,-1}){
   for(int j=0;j<7;j++){
    Box(new V(-8.89f+j*.96f,3.78f,3.43f*side),.78f,.89f,.11f,dark);
    Box(new V(-2.5f,3.78f,-2.91f+j*.97f),.14f,.89f,.79f,dark);
    Box(new V(-11.5f+j*1.14f,1.57f,3.36f*side),.71f,.92f,.073f,dark);
   }
   for(int j=0;j<12;j++)tube(new V(-12.4f+j,2.6f,4.32f*side),new V(-12.4f+j,3.45f,4.32f*side),.035f,.035f,iron,5);
   tube(new V(-12.4f,3.45f,4.32f*side),new V(-1.4f,3.45f,4.32f*side),.041f,.041f,iron,6);
  }
  var funnel=new V(-10.87f,2.55f,0);var rim=funnel+new V(-1.3f,4.64f,0);
  tube(funnel,rim,1.21f,.93f,rust,24);tube(rim,rim+V.up*.73f,.96f,.96f,iron,24);
  tube(rim+V.up*.73f,rim+V.up*.76f,.82f,.82f,dark,24);
  foreach(int x in new[]{2,9}){
   Box(new V(x,.35f,0),5.8f,.74f,5.54f,edge);Box(new V(x,.73f,0),5.34f,.12f,5.16f,dark);
   for(int j=0;j<4;j++)Box(new V(x-2+j*1.26f,.8f,0),.17f,.21f,5.54f,iron);
  }
  void Cable(V start,V end,float slack){
   V prev=start;
   for(int i=1;i<=23;i++){
    float u=i/23f;V tip=V.Lerp(start,end,u)-V.up*(Sin(PI*u)*slack);
    tube(prev,tip,.029f,.029f,iron,5);prev=tip;
   }
  }
  var fore=new V(11,8.9f,1.13f);var aft=new V(-7.6f,8.8f,.26f);
  foreach(var mast in new[]{fore,aft}){
   V foot=mast==fore?new V(6,0,0):new V(-6,4,0);
   tube(foot,mast,.225f,.109f,edge,9);
   V yard=V.Lerp(foot,mast,.81f);
   tube(yard-V.forward*2.4f,yard+V.forward*2.4f,.069f,.069f,edge);
   foreach(int s in new[]{-1,1})Cable(mast,new V(foot.x,.2f,s*3.8f),.33f);
  }
  Cable(fore,aft,2.9f);Cable(fore,new V(17,1.1f,0),.94f);Cable(aft,new V(-18,.76f,0),1.1f);
  for(int j=0;j<38;j++){
   float x=rnd(-18,17);
   V p=Shell(x,0,-1);
   fan(p-V.up*.19f,1.6f,rnd(.14f,.4f),4,col("B9714D"));
  }
  var tilt=Quaternion.Euler(8,-8,-4);
  for(int i=0;i<vertices.Count;i++)vertices[i]=tilt*vertices[i]+new V(-89,-8.1f,91);
  bake("Freighter",8);
 }
}
}
