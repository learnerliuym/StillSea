using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
namespace StillSea {
public partial class PelagicDive {
 public class Pack {
  public readonly int kind,n;
  public readonly float size,radius,pace;
  public readonly V home;
  public int first;
  public bool asleep;
  public Pack(int k,int count,float x,float y,float z,float length,float r,float speed){
   kind=k;n=count;home=new V(x,y,z);size=length;radius=r;pace=speed;
  }
  public V Path(float time){
   float a=time*pace/radius+home.x*.64f;
   return home+new V(radius*Sin(a),.32f*Sin(time*.67f+home.z),radius*.7f*(Cos(a)-.6f));
  }
 }
 public readonly Pack[] packs={
  new Pack(1,25,-.42f,.02f,4.9f,.415f,1.17f,.58f),
  new Pack(3,11,2.62f,-.43f,5.83f,.38f,.86f,.56f),
  new Pack(0,34,.31f,.29f,12,.58f,1.8f,.89f),
  new Pack(2,37,-1.18f,.36f,20,.33f,2.12f,1.02f),
  new Pack(4,13,-1.6f,-.22f,28,.91f,2.3f,1.03f),
  new Pack(3,17,-4,-1,36,.41f,2,.8f),
  new Pack(4,11,-8,-1.19f,46,.97f,2.4f,1.2f),
  new Pack(0,24,-5,-1.2f,56,.56f,2.35f,1.3f),
  new Pack(1,21,-9,-2.35f,64,.46f,2.34f,1.3f),
  new Pack(5,6,-15,-4.05f,77,1.83f,4.53f,2.92f),
  new Pack(5,5,-13,-7.7f,94,2.06f,5.22f,3.16f),
  new Pack(4,11,-4,-2.1f,87,1.04f,2.67f,1.75f),
  new Pack(2,25,-15,-2.7f,8,.36f,2.6f,1.12f),
  new Pack(0,19,-27,-.28f,-5,.61f,2.51f,1.1f),
  new Pack(3,13,-32,-.66f,15,.39f,1.95f,.9f),
  new Pack(4,12,-23,-1.45f,27,.89f,2.41f,1.56f),
  new Pack(3,13,-30,-.93f,43,.42f,2.93f,.75f),
  new Pack(0,23,-20,-1.52f,53,.57f,3.3f,1.3f),
  new Pack(2,29,-33,-2,62,.35f,2.6f,1.2f),
  new Pack(4,14,-32,-3.2f,81,.98f,2.9f,1.4f),
  new Pack(1,21,-33,-1.85f,96,.47f,2.44f,1.14f),
  new Pack(6,1,-5,.26f,23,1.72f,3.65f,1.9f),
  new Pack(6,2,-12,-.52f,43,1.75f,3.16f,2.24f),
  new Pack(6,2,-29,-1.42f,30,1.9f,4,2.02f),
  new Pack(6,2,-7,-2.89f,69,1.82f,4.05f,2.42f),
  new Pack(6,2,-22,-4.47f,87,1.87f,3.53f,2.2f),
  new Pack(1,23,-51,-2f,6,0.46f,2.3f,1.05f),
  new Pack(0,22,-61,-1f,36,0.64f,2.2f,1.15f),
  new Pack(3,17,-74,-1.8f,33,0.41f,1.5f,0.76f),
  new Pack(4,9,-84,-2.2f,26,1.03f,2.18f,1.53f),
  new Pack(3,19,-90,-1f,43,0.41f,1.5f,0.76f),
  new Pack(2,29,-107,-2f,6,0.38f,2.6f,1.26f),
  new Pack(4,11,-117,-2f,29,1.03f,2.18f,1.53f),
  new Pack(3,16,-123,-1f,48,0.41f,1.5f,0.76f),
  new Pack(0,19,-100,-2f,55,0.64f,2.2f,1.15f),
  new Pack(6,2,-63,-0.8f,21,1.87f,3.35f,2.43f),
  new Pack(6,2,-113,-1f,37,1.87f,3.35f,2.43f),
  new Pack(1,21,-48,-2f,55,0.46f,2.3f,1.05f),
  new Pack(0,25,-55,-4f,76,0.64f,2.2f,1.15f),
  new Pack(6,2,-67,-4f,91,1.87f,3.35f,2.43f),
  new Pack(4,11,-75,-6.6f,79,1.03f,2.18f,1.53f),
  new Pack(2,30,-87,-8.65f,83,0.38f,2.6f,1.26f),
  new Pack(1,25,-98,-6f,88,0.46f,2.3f,1.05f),
  new Pack(4,11,-89,-3f,98,1.03f,2.18f,1.53f),
  new Pack(0,18,-115,-3f,76,0.64f,2.2f,1.15f),
  new Pack(5,4,-122,-8f,102,1.96f,4.41f,3.04f),
  new Pack(4,9,-58,-6f,106,1.03f,2.18f,1.53f),
  new Pack(0,23,-25,-5f,114,0.64f,2.2f,1.15f),
  new Pack(5,6,-36,-5f,134,1.96f,4.41f,3.04f),
  new Pack(2,60,-40,-6f,128,0.38f,2.6f,1.26f),
  new Pack(6,2,-43,-5f,134,1.87f,3.35f,2.43f),
  new Pack(0,24,-6,-3f,135,0.64f,2.2f,1.15f),
  new Pack(1,25,-73,-3f,137,0.46f,2.3f,1.05f),
  new Pack(4,9,-94,-7f,117,1.03f,2.18f,1.53f),
  new Pack(5,5,-119,-9f,133,1.96f,4.41f,3.04f),
  new Pack(6,2,-82,-3f,117,1.87f,3.35f,2.43f),
  new Pack(2,21,-104,-2f,144,0.38f,2.6f,1.26f),
  new Pack(4,8,-64,-11f,154,1.03f,2.18f,1.53f),
  new Pack(0,25,-69,-20f,162,0.64f,2.2f,1.15f),
  new Pack(5,4,-77,-18f,182,1.96f,4.41f,3.04f),
  new Pack(4,10,-80,-27f,181,1.03f,2.18f,1.53f),
  new Pack(1,20,-73,-29f,196,0.46f,2.3f,1.05f),
  new Pack(6,2,-72,-13f,181,1.87f,3.35f,2.43f),
  new Pack(0,19,-75,-8f,203,0.64f,2.2f,1.15f),
  new Pack(5,5,-32,-8f,156,1.96f,4.41f,3.04f),
  new Pack(4,12,-9,-6f,181,1.03f,2.18f,1.53f),
  new Pack(1,19,-44,-3f,192,0.46f,2.3f,1.05f),
  new Pack(4,10,-108,-9f,175,1.03f,2.18f,1.53f),
  new Pack(5,6,-122,-8f,197,1.96f,4.41f,3.04f),
  new Pack(0,21,-22,-2f,204,0.64f,2.2f,1.15f),
  new Pack(2,19,-129,-1f,153,0.38f,2.6f,1.26f),
  new Pack(0,19,-51,-1f,166,0.64f,2.2f,1.15f),
  new Pack(12,13,-3,.08f,9,.33f,1.6f,.52f),
  new Pack(12,12,-24,-1,20,.32f,1.65f,.52f),
  new Pack(7,14,-15,-1,41,.55f,2.3f,.78f),
  new Pack(8,18,-16,-8,94,.39f,2.75f,.97f),
  new Pack(7,20,-76,-2.1f,28,.59f,2.7f,.68f),
  new Pack(7,14,-100,-1.6f,39,.55f,2.25f,.7f),
  new Pack(9,1,-83,-2.1f,30,2.45f,5.4f,1.83f),
  new Pack(9,1,-112,-2,29,2.58f,5.4f,1.95f),
  new Pack(10,1,-95,-6.8f,84,3.89f,6.1f,2.07f),
  new Pack(10,1,-61,-5,94,3.61f,6.7f,2.2f),
  new Pack(11,1,-52,-5,136,5.1f,9.7f,2.88f),
  new Pack(11,1,-115,-8,130,4.88f,8.3f,2.6f),
  new Pack(8,26,-74,-25.8f,181,.46f,3.3f,1.18f),
  new Pack(8,20,-73,-17.4f,164,.41f,3.3f,1.2f),
  new Pack(8,24,-80,-28,192,.41f,2.8f,1.1f)
 };
 MeshFilter[] filters;
 MeshRenderer[] fins;
 V[] v,origin,goal,start;
 int[] kinds,level;
 float[] alert,respawn,phase,retreat;
 int[] alive;
 V[] centers;
 public float Danger{get;private set;}
 public int Visible{get;private set;}
 public int Target{get;private set;}
 public int Kind(int i)=>kinds[i];
 public bool Active(int i)=>respawn[i]<=0;
 public static float Noise(int i)=>Repeat(Sin(i*34.51f+12f)*421.13f,1);
 public void Rhythm(){
  var data=new MaterialPropertyBlock();
  for(int i=0;i<school.Length;i++){
   float k=Clamp(.90f/Pow(school[i].localScale.x,.48f),.56f,1.39f);
   data.SetVector("_Rhythm",new Vector4(Noise(i)*6.28f,Noise(2*i+5),k,Noise(i+89)));
   school[i].GetComponent<MeshRenderer>().SetPropertyBlock(data);
  }
 }
 void InitFish(){
  int n=school.Length;
  filters=new MeshFilter[n];fins=new MeshRenderer[n];
  v=new V[n];origin=new V[n];goal=new V[n];start=new V[n];
  kinds=new int[n];level=new int[n];
  alert=new float[n];respawn=new float[n];phase=new float[n];retreat=new float[n];
  alive=new int[packs.Length];centers=new V[packs.Length];
  int i=0;
  foreach(var g in packs){
   g.first=i;
   for(int j=0;j<g.n;j++,i++){
    start[i]=school[i].position;origin[i]=start[i]-g.Path(0);
    kinds[i]=g.kind;phase[i]=Noise(i)*PI*2;
    filters[i]=school[i].GetComponent<MeshFilter>();fins[i]=school[i].GetComponent<MeshRenderer>();
   }
  }
  Rhythm();SetupWeb();
 }
 void ResetFish(){
  ResetWeb();Target=-1;Danger=100;
  for(int i=0;i<school.Length;i++){
   school[i].SetPositionAndRotation(start[i],Quaternion.Euler(0,90,0));
   respawn[i]=alert[i]=retreat[i]=0;level[i]=-1;v[i]=V.right*.52f;
   fins[i].enabled=true;
  }
  for(int j=0;j<packs.Length;j++){packs[j].asleep=false;centers[j]=packs[j].Path(0);alive[j]=packs[j].n;}
 }
 bool CloseFood(){
  V p=Mouth;
  for(int i=0;i<school.Length;i++)
   if(fins[i].enabled&&Active(i)&&Prey[kinds[i]].MinStage<=Stage&&(school[i].position-p).sqrMagnitude<(.40f+.43f*Body)*Growth.BiteRadius*Growth.BiteRadius)return true;
  return false;
 }
 void Swim(float dt){
  V nose=Mouth,cam=eye.transform.position,player=shark.position,forward=shark.forward,right=shark.right;
  int close=0;V center=V.zero;
  Think();float top=float.MaxValue;Target=-1;Visible=0;Danger=100;
  for(int j=0;j<packs.Length;j++){
   var g=packs[j];int k=g.kind;
   V anchor=g.Path(Clock),travel=(g.Path(Clock+.09f)-anchor)/.09f;
   float distance=V.Distance(anchor,player);
   bool enemy=Threat(k)&&Stage<Prey[k].MinStage;
   bool edible=Prey[k].MinStage<=Stage;
   // Suspend entire distant groups. Keep tuna reachable via the hunt indicator.
   if(distance>63&&k!=5){
    if(!g.asleep)for(int m=g.first;m<g.first+g.n;m++)fins[m].enabled=false;
    g.asleep=true;alive[j]=0;centers[j]=anchor;continue;
   }
   if(g.asleep){
    g.asleep=false;
    for(int m=g.first;m<g.first+g.n;m++){
     school[m].position=anchor+origin[m];alert[m]=0;v[m]=travel;
    }
   }
   alive[j]=0;centers[j]=V.zero;
   for(int i=g.first;i<g.first+g.n;i++){
    var f=school[i];V q=f.position;
    if(respawn[i]>0){
     if(Clock<respawn[i]||distance<9)continue;
     respawn[i]=0;alert[i]=0;q=f.position=anchor+origin[i];v[i]=travel;
    }
    if(distance>37&&(q-player).sqrMagnitude>36*36){
     f.position=anchor+origin[i];v[i]=travel;alert[i]=0;fins[i].enabled=false;
     alive[j]++;centers[j]+=f.position;
     // Far schools remain on sonar without simulating their steering.
     float farDistance=V.Distance(f.position,nose);
     if(edible&&(farDistance<=Growth.Range||k==5&&Stage>=3&&!Won)){
      float cost=farDistance+(Stage>=3&&!Won&&k!=5?180:0);
      if(cost<top){Target=i;top=cost;}
     }
     continue;
    }
    if(!fins[i].enabled)fins[i].enabled=true;
    if(OrcaFeeds(i,q))continue;Visible++;
    V away=q-nose;
    float d=away.magnitude,a=phase[i],size=f.localScale.x;
    if(d<3){close++;center+=q;}
    float along=V.Dot(away,forward),lateral=(away-along*forward).magnitude;
    float reach=(.98f+.84f*Body+.31f*size)*Growth.BiteRadius;
    float width=(.51f+.49f*Body+.2f*size)*Growth.BiteRadius;
    bool lunging=bitesLeft>0&&bite>0&&along>-.29f-.24f*Body&&along<reach&&lateral<width;
    if(edible&&lunging&&bite<.265f&&bite>.045f&&bitesLeft>0&&!Lost&&d<(.48f+.53f*Body+.29f*size)*Growth.BiteRadius){
     Meal(k);respawn[i]=Clock+13+7*Noise(i);fins[i].enabled=false;bitesLeft--;continue;
    }
    if(!edible&&!enemy&&lunging&&hintEnd<Clock)Hint("长到"+Age[Prey[k].MinStage]+"才能捕食"+Prey[k].Name,1.7f);
    alive[j]++;centers[j]+=q;
    if(edible&&(d<=Growth.Range||k==5&&Stage>=3&&!Won)){
     float cost=d+Max(0,-along)*.7f+(Stage>=3&&!Won&&k!=5?180:0);
     if(cost<top){Target=i;top=cost;}
    }
    float panic=1-SmoothStep(0,1,(d-.75f-.5f*Body)/(.82f+Body+.055f*Abs(speed)));
    alert[i]=Max(panic,alert[i]-dt*.9f);
    float w=alert[i];
    V slot=origin[i]+new V(.26f*Sin(Clock*.84f+a),.17f*Cos(Clock+a),.25f*Sin(Clock*.67f+a));
    V drift=travel+V.ClampMagnitude((anchor+slot-q)*1.1f,g.pace+1.32f);
    V space=V.zero,heading=V.zero;int friends=0;
    float personal=.73f*size;
    for(int m=g.first;m<g.first+g.n;m++){
     if(m==i||!Active(m))continue;
     V delta=q-school[m].position;float sq=delta.sqrMagnitude;
     if(sq>2.3f)continue;
     heading+=v[m];friends++;
     if(sq<personal*personal)space+=delta*(1f/Max(.014f,Sqrt(sq))-1f/personal);
    }
    if(friends>0)drift+=.26f*(heading/friends-v[i]);
    V escape=away.normalized*.78f+right*(.62f*Sign(V.Dot(away,right)+.28f*Sin(a)))+V.up*(.15f+.33f*Sin(a*4));
    float flee=k==5?6.8f:k==6?3.9f:k==4?3.12f:2.42f;
    V want=V.Lerp(drift,escape.normalized*(flee+.44f*panic),w)+space*2.7f;
    React(i,q,drift,ref want);
    FleeOrca(i,q,ref want);V avoid=q-cam;want+=avoid.normalized*(Max(0,1.25f-avoid.magnitude)*4);
    float floor=Max(FloorAt(q),FloorAt(q+v[i]*.39f));
    want.y+=Clamp((floor+.68f-q.y)*4,0,4);
    want.y-=Max(0,q.y-3.2f)*3;
    goal[i]=edible&&lunging?-away*10f:V.ClampMagnitude(want,7.5f);
   }
   centers[j]=alive[j]>0?centers[j]/alive[j]:anchor;
   for(int i=g.first;i<g.first+g.n;i++){
    if(!Active(i)||!fins[i].enabled)continue;
    var f=school[i];
    v[i]=V.Lerp(v[i],goal[i],1-Exp(-dt*(5+7*alert[i])));
    if(v[i].sqrMagnitude>.008f){
     V face=v[i];face.y=Clamp(face.y,-2,2);
     float roll=Clamp(V.Dot(f.right,face)*-14,-26,26);
     f.rotation=Quaternion.Slerp(f.rotation,Quaternion.LookRotation(face)*Quaternion.Euler(0,0,roll),1-Exp(-dt*(7+7*alert[i])));
    }
    V pos=f.position+v[i]*dt;
    pos.x=Clamp(pos.x,West+.45f,East-.1f);pos.z=Clamp(pos.z,South+.6f,North-.6f);
    pos.y=Max(pos.y,FloorAt(pos)+.26f*f.localScale.x+.08f);f.position=pos;
    float dist=V.Distance(cam,pos)/f.localScale.x;
    int lod=dist<(level[i]==0?9:7.75f)?0:dist<(level[i]==1?21:18)?1:2;
    if(lod!=level[i]){level[i]=lod;filters[i].sharedMesh=detail[k*3+lod];}
   }
  }
  if(close>=4&&Clock-lastFlee>4.1f&&Abs(speed)>.65f){
   shoal.transform.position=center/close;shoal.pitch=Random.Range(.91f,1.13f);
   shoal.panStereo=Clamp(V.Dot(eye.transform.right,(center/close-player).normalized),-.75f,.75f);
   shoal.volume=.51f*volume;shoal.Play();lastFlee=Clock;
  }
 }
}
}
