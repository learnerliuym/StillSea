using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
using UnityEngine.Animations;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

namespace StillSea {
public partial class FathomDive : MonoBehaviour {
 public Transform shark,sky;
 public Camera eye;
 public Animator swimmer;
 public AnimationClip cruise;
 public SkinnedMeshRenderer skin;
 public AudioSource sea,wake,shoal;
 [Range(0,1)] public float volume=.68f;
 public bool muted;
 public float lastRush=-5,lastFlee=-5;
 public float lastSnap=-5,lastHit=-5;
 public Transform[] school;
 public Mesh[] detail;
 [HideInInspector] public byte[] bottom;
 public const int Width=240,Height=504;
 public const float West=-40,East=4,South=-12,North=100;
 public static readonly float[] Length={1.65f,2.55f,3.65f,5f};
 static readonly int[] Threshold={0,18,64,164};
 static readonly string[] Age={"幼鲨","少年鲨","亚成体","成年大白鲨"};
 public static readonly string[] Species={"鲭鱼","鲱鱼","沙丁鱼","蓝吊","红鲷","蓝鳍金枪鱼","大梭鱼"};
 static readonly int[] Required={0,0,0,0,1,3,2};
 static readonly int[] Food={2,2,1,2,5,12,8};
 public int Stage{get;private set;}
 public int XP{get;private set;}
 public int Score{get;private set;}
 public int Eaten{get;private set;}
 public int Combo{get;private set;}
 public float Life{get;private set;}
 public float Stamina{get;private set;}
 public bool Won{get;private set;}
 public bool Lost=>Life<=0;
 public bool Playing{get;private set;}
 public bool Paused{get;private set;}
 public int Zone=>shark.position.z<31?0:shark.position.z<65?1:2;
 public static readonly string[] Waters={"白沙湾","海藻林","玄武深沟"};
 public float Clock{get;private set;}
 public Vector3 Mouth=>shark.TransformPoint(0,-.23f,1.87f);
 public float Body=>shark.localScale.x;
 const float BiteTime=.36f;
 int[] shapes;
 PlayableGraph graph;
 AnimationClipPlayable motion;
 float yaw,pitch,bank,speed,orbit,range,age,bite,nextBite,invulnerable,resetHold;
 float lastMeal,stamp,damage,growth,edge;
 bool boosting,winded;
 Vector3 spawn;
 string popup="",hint="";
 float hintEnd;
 AudioSource impact;
 int best,bitesLeft;
 bool resetting;
 public float FloorAt(V p){
  int x=Clamp((int)((p.x+47)*4),0,Width-1),z=Clamp((int)((p.z+18)*4),0,Height-1);
  return bottom[x+Width*z]*.10f-16;
 }
 public void FindShapes(){
  shapes=new int[5];var m=skin.sharedMesh;
  string[] names={"Pup","Young","Subadult","Gape","Snap"};
  for(int j=0;j<names.Length;j++){
   shapes[j]=-1;
   for(int i=0;i<m.blendShapeCount;i++)if(m.GetBlendShapeName(i).EndsWith(names[j]))shapes[j]=i;
   if(shapes[j]<0)throw new System.InvalidOperationException("Missing shark shape "+names[j]);
  }
 }
 public void Pose(float phase,float open=0,float shut=0){
  if(shapes==null)FindShapes();
  int j=Min(2,FloorToInt(phase));float k=phase-j;
  shark.localScale=V.one*(Lerp(Length[j],Length[j+1],k)*.2f);
  for(int i=0;i<3;i++)skin.SetBlendShapeWeight(shapes[i],100*Clamp01(1-Abs(phase-i)));
  skin.SetBlendShapeWeight(shapes[3],open*100);skin.SetBlendShapeWeight(shapes[4],shut*100);
  Shader.SetGlobalFloat("_BodyScale",Body);
 }
 void Start(){
  spawn=shark.position;
  impact=gameObject.AddComponent<AudioSource>();impact.playOnAwake=false;impact.spatialBlend=0;
  sea.loop=true;sea.volume=0;sea.Play();
  swimmer.applyRootMotion=false;
  graph=PlayableGraph.Create("Shark");
  var output=AnimationPlayableOutput.Create(graph,"Swim",swimmer);
  motion=AnimationClipPlayable.Create(graph,cruise);output.SetSourcePlayable(motion);graph.Play();
  best=PlayerPrefs.GetInt("Fathom.Best",0);
  InitFish();MakeMist();ResetRun();BuildHUD();PaintHUD();
 }
 void OnDestroy(){if(graph.IsValid())graph.Destroy();SaveScore();if(compass)Destroy(compass);if(font)Destroy(font);ClearMist();}
 void OnApplicationQuit(){SaveScore();}
 void OnApplicationFocus(bool focus){if(!focus&&Playing&&!Lost&&!Application.isBatchMode)Paused=true;}
 void SaveScore(){
  if(Application.isBatchMode||Score<=best)return;
  best=Score;PlayerPrefs.SetInt("Fathom.Best",best);PlayerPrefs.Save();
 }
 void ResetRun(){
  SaveScore();Clock=age=speed=yaw=bank=pitch=orbit=damage=growth=edge=invulnerable=resetHold=bite=nextBite=0;
  Score=Combo=Eaten=Stage=XP=0;Life=Stamina=100;
  Playing=Paused=Won=boosting=winded=false;range=1;
  lastFlee=lastRush=lastMeal=stamp=lastHit=lastSnap=-5;
  bitesLeft=0;ClearBubbles();hintEnd=0;popup=hint="";
  shark.SetPositionAndRotation(spawn,Quaternion.identity);Pose(0);
  wake.Stop();shoal.Stop();impact.Stop();ResetFish();Follow(1,true);
 }
 void Hint(string message,float seconds){hint=message;hintEnd=Clock+seconds;}
 void Meal(int kind){
  int gain=Food[kind];
  Combo=Clock-lastMeal<2.8f?Min(Combo+1,8):1;lastMeal=stamp=Clock;
  Eaten++;XP+=gain;Score+=gain*10*Combo;Life=Min(100,Life+3.4f+gain*1.7f);
  Stamina=Min(100,Stamina+3.5f);
  popup=Species[kind]+"   +"+(gain*10*Combo)+(Combo>1?"    ×"+Combo+" 连捕":"");
  if(Stage<3&&XP>=Threshold[Stage+1]){
   Stage++;growth=3.1f;Life=Stamina=100;
   Hint(new[]{"","可捕食红鲷","可以反击大梭鱼","潜入深沟，捕获蓝鳍金枪鱼"}[Stage],3.1f);
  }
  if(kind==5&&!Won){
   Won=true;growth=5;Score+=1000;SaveScore();
   Hint("深沟狩猎完成   +1000    继续探索或长按 R 重开",6);
  }
  ScatterBubbles();
  if(Clock-lastSnap>.19f){
   lastSnap=Clock;impact.pitch=1.48f-.14f*Stage;impact.volume=volume*.43f;impact.PlayOneShot(shoal.clip);
  }
 }
 void Hurt(){
  if(invulnerable>0||Lost)return;
  Life=Max(0,Life-(Stage==0?25:18));damage=1;Combo=0;invulnerable=2.4f;lastHit=Clock;
  Hint("大梭鱼袭击   ·   冲刺脱离",1.8f);
  impact.pitch=.58f;impact.volume=.8f*volume;impact.PlayOneShot(wake.clip);
 }
 void Update(){
  var keys=Keyboard.current;var mouse=Mouse.current;
  float dt=Min(Time.deltaTime,.06f);
  bool press=keys!=null&&keys.spaceKey.isPressed||mouse!=null&&mouse.leftButton.isPressed;
  if(keys!=null){
   if(keys.mKey.wasPressedThisFrame)muted=!muted;
   if((keys.escapeKey.wasPressedThisFrame||keys.pKey.wasPressedThisFrame)&&!Lost)Paused=!Paused;
   if(Paused&&keys.qKey.wasPressedThisFrame){SaveScore();Application.Quit();return;}
   if(!keys.rKey.isPressed)resetting=false;
   resetHold=keys.rKey.isPressed&&!resetting?resetHold+dt:0;
   if(resetHold>.85f||Lost&&keys.rKey.wasPressedThisFrame){resetting=true;ResetRun();PaintHUD();return;}
  }
  sea.mute=shoal.mute=wake.mute=impact.mute=muted||Paused;
  if(Paused||Lost){motion.SetSpeed(0);PaintHUD();return;}
  float turn=0,lift=0,drive=0;bool dash=false;
  if(keys!=null){
   turn=(keys.dKey.isPressed?1:0)-(keys.aKey.isPressed?1:0);
   lift=(keys.upArrowKey.isPressed?1:0)-(keys.downArrowKey.isPressed?1:0);
   drive=(keys.wKey.isPressed?1:0)-(keys.sKey.isPressed?.55f:0);
   dash=keys.leftShiftKey.isPressed&&drive>0;
  }
  if(press||turn!=0||lift!=0||drive!=0)Playing=true;
  Clock+=dt;
  damage=Max(0,damage-dt*1.4f);invulnerable-=dt;growth=Max(0,growth-dt);
  if(Clock-lastMeal>=2.8f)Combo=0;
  if(Playing)Life=Max(0,Life-dt*(.82f+.08f*Stage+(boosting?.82f:0)));
  if(Life<=0){SaveScore();PaintHUD();return;}
  if(Stamina<.01f)winded=true;if(Stamina>30)winded=false;
  bool rush=dash&&!winded;
  Stamina=Clamp(Stamina+dt*(rush?-24:14),0,100);
  if(rush&&!boosting&&Clock-lastRush>1.6f){
   wake.volume=volume*.45f;wake.pitch=.85f+.043f*Stage;wake.Play();lastRush=Clock;
  }
  boosting=rush;
  age=MoveTowards(age,Stage,dt*.84f);Pose(age);
  bite=Max(0,bite-dt);nextBite-=dt;
  if(nextBite<=0&&(press||CloseFood())){bite=BiteTime;nextBite=.43f;bitesLeft=Stage==0?2:3;}
  yaw+=turn*Lerp(105,72,Body)*dt;bank=Lerp(bank,-turn*14,dt*5);pitch=Lerp(pitch,-lift*19,dt*5);
  float targetSpeed=drive*(rush?6.7f+Body*2.6f:3.06f+Body*1.35f);
  if(press&&bite>.20f&&drive>0)targetSpeed+=1.9f;
  speed=Lerp(speed,targetSpeed,dt*4.5f);
  var rot=Quaternion.Euler(0,yaw,0);
  var p=shark.position+dt*(rot*V.forward*speed+V.up*lift*(rush?4.1f:2.73f));
  var free=p;p.x=Clamp(p.x,West,East);p.z=Clamp(p.z,South,North);
  if((free-p).sqrMagnitude>.000001f)edge=Clock+.65f;
  float clearance=FloorAt(p);
  for(int i=-2;i<=2;i++){
   V sample=p+rot*V.forward*(i*Body*1.06f);
   clearance=Max(clearance,FloorAt(sample));
   if(i==0){clearance=Max(clearance,FloorAt(sample+rot*V.right*Body));clearance=Max(clearance,FloorAt(sample-rot*V.right*Body));}
  }
  float floor=clearance+.29f+.62f*Body;
  p.y=Max(floor,Min(3.65f,p.y));
  shark.SetPositionAndRotation(p,Quaternion.Euler(pitch,yaw,bank));
  motion.SetSpeed(.65+Abs(speed)*.14+(1-Body)*.35);
  if(motion.GetTime()>=cruise.length)motion.SetTime(motion.GetTime()%cruise.length);
  if(mouse!=null){
   if(mouse.rightButton.isPressed)orbit+=mouse.delta.ReadValue().x*.21f;
   else orbit=LerpAngle(orbit,0,1-Exp(-dt*2.35f));
   range=Clamp(range-mouse.scroll.ReadValue().y*.00058f,.79f,1.5f);
  }
  Follow(dt,false);
  sea.volume=MoveTowards(sea.volume,volume*(.43f+.024f*Abs(speed)),dt*.84f);
  sea.pitch=Lerp(sea.pitch,.91f+.032f*Abs(speed),dt*3);
  Swim(dt);UpdateMist(dt);
  if(Lost)SaveScore();
  PaintHUD();
 }
 void LateUpdate(){
  float a=1-bite/BiteTime;
  float open=SmoothStep(0,1,a/.26f)*(1-SmoothStep(0,1,(a-.36f)/.27f));
  float shut=SmoothStep(0,1,(a-.43f)/.21f)*(1-SmoothStep(0,1,(a-.7f)/.30f));
  Pose(age,open,shut);
 }
 void Follow(float dt,bool snap){
  Shader.SetGlobalFloat("_FathomTime",Clock);
  V p=shark.position;
  Shader.SetGlobalVector("_Hunter",new Vector4(p.x,p.y,p.z,yaw*Deg2Rad));
  var rot=Quaternion.Euler(0,yaw,0);
  float k=.35f+.65f*Body;
  var offset=Quaternion.Euler(0,yaw+orbit,0)*new V(1.13f*k,1.29f*k,-5.55f*range*k);
  var look=p+rot*new V(.88f*k,-.26f*k+Sin(-pitch*Deg2Rad)*2,4.3f*k);
  look=V.Lerp(look,p,SmoothStep(0,1,Abs(DeltaAngle(0,orbit))/56));
  V cam=V.Lerp(eye.transform.position,p+offset,snap?1:1-Exp(-dt*9));
  float h=FloorAt(cam)+.46f;
  for(int i=1;i<6;i++){
   float u=i/6f;V q=V.Lerp(cam,p,u);
   h=Max(h,cam.y+(FloorAt(q)+.25f-q.y)/(1-u));
  }
  cam.y=Max(cam.y,Min(h,p.y+4.5f));
  eye.transform.position=cam;eye.transform.LookAt(look);
  eye.fieldOfView=Lerp(eye.fieldOfView,boosting?62:55,dt*4);sky.position=cam;
 }
}
}
