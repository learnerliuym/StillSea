using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
using UnityEngine.Animations;
namespace StillSea {
public class SilverDive:MonoBehaviour {
 public Transform shark,sky;
 public Camera eye;
 public AnimationClip cruise;
 public Animator swimmer;
 public Transform[] school;
 Vector3[] origin;
 Vector3 home;
 float yaw,bank,pitch,speed;
 PlayableGraph graph;
 AnimationClipPlayable motion;
 [Header("Underwater sound")]
 public AudioSource sea, wake, shoal;
 [Range(0,1)] public float volume=.68f;
 public bool muted;
 public float lastRush=-5,lastFlee=-5;
 float followAngle,range=4.55f;
 bool wasBoosting;
 [Header("Shoal rendering")]
 public Mesh[] detail;
 [HideInInspector] public byte[] bottom;
 MeshFilter[] filters;
 V[] v,positions,goal;
 float[] alert,offset;
 int[] levels;
 public int Triangles {get;private set;}
 public int NearCount {get;private set;}
 public int MidCount {get;private set;}
 public static int Species(int i)=>i<48?0:i<82?1:2;
 static float Noise(int n)=>Mathf.Repeat(Mathf.Sin(n*34.51f+12f)*421.13f,1);
 public const int Width=160,Height=376;
 float FloorAt(V pos){
  int x=Clamp((int)((pos.x+12)*8),0,Width-1),z=Clamp((int)((pos.z+10)*8),0,Height-1);
  return bottom[x+z*Width]*.05f-5;
 }
 public static V Patrol(int g,float t){
  if(g==0)return new V(1.64f+1.72f*Cos(t*.57f+.45f),.24f+.34f*Sin(t*.71f),8.94f-1.32f*Sin(t*.57f+.45f));
  if(g==1)return new V(3.13f+.89f*Cos(t*.71f+.83f),-.59f+.21f*Sin(t*.84f),4.03f-.98f*Sin(t*.71f+.83f));
  return new V(.84f+2.14f*Cos(t*.53f+.65f),.73f+.45f*Sin(t*.59f),21.6f-1.64f*Sin(t*.53f+.65f));
 }
 public void Appearance(){
  var block=new MaterialPropertyBlock();
  for(int i=0;i<school.Length;i++){
   block.SetVector("_Rhythm",new Vector4(Noise(i)*6.28f,Noise(2*i+5),Noise(i+37),Noise(i+89)));
   school[i].GetComponent<MeshRenderer>().SetPropertyBlock(block);
  }
 }
 void Start(){
  sea.loop=true;sea.volume=0;sea.Play();
  Shader.SetGlobalVector("_Hunter",new Vector4(shark.position.x,shark.position.y,shark.position.z,0));
  home=shark.position;origin=new Vector3[school.Length];
  int count=school.Length;
  filters=new MeshFilter[count];v=new V[count];positions=new V[count];goal=new V[count];alert=new float[count];offset=new float[count];levels=new int[count];
  Appearance();
  for(int i=0;i<count;i++){
   var f=school[i];origin[i]=f.position-Patrol(Species(i),0);
   v[i]=f.forward*.79f;filters[i]=f.GetComponent<MeshFilter>();levels[i]=-1;this.offset[i]=Noise(i)*6.283f;
  }
  if(swimmer&&cruise){
   swimmer.applyRootMotion=false;
   graph=PlayableGraph.Create("Cruise");var output=AnimationPlayableOutput.Create(graph,"Swim",swimmer);
   motion=AnimationClipPlayable.Create(graph,cruise);output.SetSourcePlayable(motion);graph.Play();
  }
 }
 void OnDestroy(){if(graph.IsValid())graph.Destroy();}
 void Update(){
  var k=Keyboard.current;float dt=Time.deltaTime,t=Time.time;
  float turn=0,lift=0,drive=0;bool boost=false;
  if(k!=null){
   turn=(k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0);
   lift=(k.upArrowKey.isPressed?1:0)-(k.downArrowKey.isPressed?1:0);
   drive=(k.wKey.isPressed?(k.leftShiftKey.isPressed?6:2.9f):0)-(k.sKey.isPressed?1.7f:0);
   boost=k.wKey.isPressed&&k.leftShiftKey.isPressed; if(k.mKey.wasPressedThisFrame)muted=!muted;
   if(k.rKey.wasPressedThisFrame){followAngle=0;range=4.55f;shark.position=home;yaw=speed=bank=pitch=0;}
  }
  yaw+=turn*66*dt;bank=Mathf.Lerp(bank,-turn*15,dt*5);pitch=Mathf.Lerp(pitch,-lift*14,dt*5);
  speed=Mathf.Lerp(speed,drive,dt*3);
  var rot=Quaternion.Euler(0,yaw,0);
  var p=shark.position+dt*(rot*Vector3.forward*speed+Vector3.up*lift*1.9f);
  p.x=Mathf.Clamp(p.x,-8,3.5f);p.y=Mathf.Clamp(p.y,-.72f,3.1f);p.z=Mathf.Clamp(p.z,-6,31);
  shark.SetPositionAndRotation(p,Quaternion.Euler(pitch,yaw,bank));
  if(graph.IsValid()){
   motion.SetSpeed(.68+Mathf.Abs(speed)*.18);
   if(motion.GetTime()>=cruise.length)motion.SetTime(motion.GetTime()%cruise.length);
  }
  Shader.SetGlobalVector("_Hunter",new Vector4(p.x,p.y,p.z,yaw*Mathf.Deg2Rad));
  var mouse=Mouse.current;
  if(mouse!=null){
   if(mouse.rightButton.isPressed)followAngle+=mouse.delta.ReadValue().x*.21f;
   else followAngle=Mathf.LerpAngle(followAngle,0,1-Mathf.Exp(-dt*2.15f));
   range=Mathf.Clamp(range-mouse.scroll.ReadValue().y*.0026f,3.45f,6.8f);
  }
  var orbit=rot*Quaternion.Euler(0,followAngle,0);
  var offset=orbit*new Vector3(1.58f,1.08f,-range);
  var look=p+rot*new Vector3(2.03f,-.29f,4);
  look=Vector3.Lerp(look,p,Mathf.SmoothStep(0,1,Mathf.Abs(Mathf.DeltaAngle(0,followAngle))/55));
  var point=p+offset;
  point.x=Mathf.Min(point.x,4.18f);point.y=Mathf.Max(point.y,.26f);
  eye.transform.position=Vector3.Lerp(eye.transform.position,point,1-Mathf.Exp(-7*dt));
  eye.transform.LookAt(look);sky.position=eye.transform.position;
  float vol=muted?0:volume;
  sea.mute=wake.mute=shoal.mute=muted;
  sea.volume=Mathf.MoveTowards(sea.volume,vol*(.43f+.027f*Mathf.Abs(speed)),dt*.84f);
  sea.pitch=Mathf.Lerp(sea.pitch,.91f+Mathf.Abs(speed)*.039f,dt*3);
  if(boost&&!wasBoosting&&t-lastRush>1.8f){wake.volume=.41f*vol;wake.pitch=Random.Range(.75f,.93f);wake.Play();lastRush=t;}
  wasBoosting=boost;
  int close=0;Vector3 center=Vector3.zero;
  for(int i=0;i<school.Length;i++)positions[i]=school[i].position;
  // Build steering from one snapshot so the order of fish never biases the school.
  var nose=p+rot*V.forward*1.29f;
  V cameraPosition=eye.transform.position;
  for(int g=0;g<3;g++){
   int first=g==0?0:g==1?48:82,stop=g==0?48:g==1?82:school.Length;
   V anchor=Patrol(g,t),travel=(Patrol(g,t+.09f)-anchor)/.09f;
   for(int i=first;i<stop;i++){
    V q=positions[i],away=q-nose;float d=away.magnitude;
    if(d<3.18f){center+=q;close++;}
    float danger=1-SmoothStep(0,1,(d-1.55f)/(1.63f+.18f*Abs(speed)));
    alert[i]=Max(danger,alert[i]-dt*.84f);
    float w=alert[i],a=this.offset[i];
    V homeOffset=origin[i]+new V(.23f*Sin(t*.84f+a),.16f*Cos(t+a),.17f*Sin(t*.67f+a));
    V drift=travel+V.ClampMagnitude((anchor+homeOffset-q)*1.12f,1.59f);
    V space=V.zero,heading=V.zero;int friends=0;
    float personal=.69f*school[i].localScale.x;
    for(int j=first;j<stop;j++){
     if(j==i)continue;
     V delta=q-positions[j];float sq=delta.sqrMagnitude;
     if(sq>1.46f)continue;
     heading+=v[j];friends++;
     if(sq<personal*personal)space+=delta*(1f/Max(.014f,Sqrt(sq))-1f/personal);
    }
    if(friends>0)drift+=.26f*(heading/friends-v[i]);
    V escape=away.normalized*.84f+rot*V.right*(.59f*Sign(V.Dot(away,rot*V.right)+.29f*Sin(a)))+V.up*(.19f+.28f*Sin(a*4));
    V target=V.Lerp(drift,escape.normalized*(3.5f+1.4f*danger),w)+space*2.6f;
    V avoid=q-cameraPosition;
    target+=avoid.normalized*(Max(0,1.65f-avoid.magnitude)*3.9f);
    float floor=Max(FloorAt(q),FloorAt(q+v[i]*.44f));
    target.y+=Clamp((floor+.62f-q.y)*4,0,3.2f);
    target.x-=Max(0,q.x-4.16f)*3.2f;
    target.y-=Max(0,q.y-3.15f)*2.4f;
    goal[i]=V.ClampMagnitude(target,5.1f);
   }
  }
  NearCount=MidCount=Triangles=0;
  for(int i=0;i<school.Length;i++){
   var f=school[i];var q=positions[i];
   int kind=Species(i);
   v[i]=V.Lerp(v[i],goal[i],1-Exp(-dt*(4.48f+7f*alert[i])));
   if(v[i].sqrMagnitude>.008f){
    V face=v[i];face.y=Clamp(face.y,-1.32f,1.32f);
    float bank=Clamp(V.Dot(f.right,face)*-15f,-26,26);
    f.rotation=Quaternion.Slerp(f.rotation,Quaternion.LookRotation(face)*Quaternion.Euler(0,0,bank),1-Exp(-dt*(7+7*alert[i])));
   }
   f.position=q+v[i]*dt;
   float distance=V.Distance(cameraPosition,f.position)/f.localScale.x;
   int lod=distance<(levels[i]==0?8.5f:7.4f)?0:distance<(levels[i]==1?21f:18f)?1:2;
   if(lod!=levels[i]){filters[i].sharedMesh=detail[kind*3+lod];levels[i]=lod;}
   if(lod==0)NearCount++;else if(lod==1)MidCount++;
   Triangles+=(int)filters[i].sharedMesh.GetIndexCount(0)/3;
  }
  if(close>=4&&t-lastFlee>4.7f&&Mathf.Abs(speed)>.65f){
   shoal.transform.position=center/close;
   shoal.pitch=Random.Range(.88f,1.08f);shoal.panStereo=Mathf.Clamp(Vector3.Dot(eye.transform.right,(center/close-p).normalized),-.75f,.75f);
   shoal.volume=.56f*vol;shoal.Play();lastFlee=t;
  }
 }
}
}






