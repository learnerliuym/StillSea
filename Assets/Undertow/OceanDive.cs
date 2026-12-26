using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
using UnityEngine.Animations;
namespace StillSea {
public class OceanDive:MonoBehaviour {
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
 void Start(){
  sea.loop=true;sea.volume=0;sea.Play();
  Shader.SetGlobalVector("_Hunter",new Vector4(shark.position.x,shark.position.y,shark.position.z,0));
  home=shark.position;origin=new Vector3[school.Length];
  for(int i=0;i<school.Length;i++)origin[i]=school[i].position;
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
  for(int i=0;i<school.Length;i++){
   var f=school[i];float a=t*.51f+i*.024f;
   var goal=origin[i]+new Vector3(1.37f*Mathf.Sin(a),.27f*Mathf.Sin(a*2+i),1.55f*Mathf.Cos(a));
   var away=f.position-p-rot*Vector3.forward;
   if(away.sqrMagnitude<11.6f){center+=f.position;close++;}
   var sep=Mathf.Max(0,3.85f-away.magnitude);
   var velocity=Vector3.ClampMagnitude(goal-f.position,1.7f)+away.normalized*sep*2.3f+new Vector3(.19f*Mathf.Sin(t*1.62f+i),.081f*Mathf.Sin(i+t*1.4f),.087f*Mathf.Sin(t*2.3f+i));
   var cameraDelta=f.position-eye.transform.position;
   if(cameraDelta.sqrMagnitude<3.24f)velocity+=cameraDelta.normalized*3.2f;
   if(velocity.sqrMagnitude>.001f)f.rotation=Quaternion.Slerp(f.rotation,Quaternion.LookRotation(velocity),dt*5);
   f.position+=velocity*dt;
  }
  if(close>=4&&t-lastFlee>4.7f&&Mathf.Abs(speed)>.65f){
   shoal.transform.position=center/close;
   shoal.pitch=Random.Range(.88f,1.08f);shoal.panStereo=Mathf.Clamp(Vector3.Dot(eye.transform.right,(center/close-p).normalized),-.75f,.75f);
   shoal.volume=.56f*vol;shoal.Play();lastFlee=t;
  }
 }
}
}



