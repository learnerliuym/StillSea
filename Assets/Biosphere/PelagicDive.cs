using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
using UnityEngine.Animations;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

namespace StillSea {
public partial class PelagicDive : MonoBehaviour {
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
 public const int Width=640,Height=968;
 public const float West=-132,East=4,South=-12,North=208;
 public Texture2D[] portraits;
 public readonly OceanGrowth Growth = new OceanGrowth();
 public static readonly float[] Length = OceanGrowth.Lengths;
 static readonly string[] Age = OceanGrowth.Forms;
 static readonly int[] Threshold = OceanGrowth.Thresholds;
 static readonly OceanGrowth.Catch[] Prey = OceanGrowth.Prey;
 public int Stage => Growth.Stage;
 public int XP => Growth.XP;
 public bool InSkills {get; private set;}
 public int FinalStage {get; private set;}
 public float FinalSP {get; private set;}
 public int FinalXP {get; private set;}
 public int Record => best;
 public int Score{get;private set;}
 public int Eaten{get;private set;}
 public int Combo{get;private set;}
 public float Life{get;private set;}
 public float Stamina{get;private set;}
 public bool Won{get;private set;}
 public bool Lost=>Life<=0;
 public bool Playing{get;private set;}
 public bool Paused{get;private set;}
 public int Zone=>Region(shark.position);
 public static readonly string[] Waters={"白沙湾","海藻林","玄武深沟","绯红珊瑚礁","沉船湾","外海","星火裂谷"};
 public static int Region(V p)=>p.z>=150?6:p.z>=110?5:p.x< -40?(p.z<61?3:4):p.z<31?0:p.z<65?1:2;
 public float Clock{get;private set;}
 public Vector3 Mouth=>shark.TransformPoint(0,-.23f,1.87f);
 public float Body=>shark.localScale.z;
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
 int best,bitesLeft,mealCount,mealXP,mealKind;
 float mealSP;
 bool resetting;
 public float FloorAt(V p){
  int x=Clamp((int)((p.x+144)*4),0,Width-1),z=Clamp((int)((p.z+22)*4),0,Height-1);
  return bottom[x+Width*z]*.2f-40;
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
  int j=Min(Length.Length-2,FloorToInt(phase));float k=phase-j;
  // Keep the approved 5 m mesh intact; give the two fantasy forms a broader trunk.
  float lengthScale=Lerp(Length[j],Length[j+1],k)*.2f;
  float heavy=Max(0,phase-3);
  shark.localScale=new V(1+heavy*.062f,1+heavy*.04f,1)*lengthScale;
  for(int i=0;i<3;i++)skin.SetBlendShapeWeight(shapes[i],100*Clamp01(1-Abs(phase-i)));
  skin.SetBlendShapeWeight(shapes[3],open*100);skin.SetBlendShapeWeight(shapes[4],shut*100);
  Shader.SetGlobalFloat("_BodyScale",Body);
 }
 void Start(){
  spawn=shark.position;
  impact=gameObject.AddComponent<AudioSource>();impact.playOnAwake=false;impact.spatialBlend=0;
  sea.loop=true;sea.volume=0;
#if UNITY_WEBGL && !UNITY_EDITOR
  StartCoroutine(StartAmbient());
#else
  sea.Play();
#endif
  swimmer.applyRootMotion=false;
  graph=PlayableGraph.Create("Shark");
  var output=AnimationPlayableOutput.Create(graph,"Swim",swimmer);
  motion=AnimationClipPlayable.Create(graph,cruise);output.SetSourcePlayable(motion);graph.Play();
  best=PlayerPrefs.GetInt("Fathom.Best",0);
  InitEcho();InitFish();MakeMist();ResetRun();BuildHUD();BuildSkills();BuildChart();PaintHUD();
 }
 void OnDestroy(){if(chartTexture)Destroy(chartTexture);if(graph.IsValid())graph.Destroy();SaveScore();if(compass)Destroy(compass);ClearMist();}
#if UNITY_WEBGL && !UNITY_EDITOR
 System.Collections.IEnumerator StartAmbient(){
  // Audio decoding is asynchronous on the web, even for preloaded clips.
  var clip=sea.clip;
  if(clip.loadState==AudioDataLoadState.Unloaded)clip.LoadAudioData();
  while(clip.loadState==AudioDataLoadState.Loading)yield return null;
  if(clip.loadState==AudioDataLoadState.Loaded)sea.Play();
 }
#endif
 void OnApplicationQuit(){SaveScore();}
 void OnApplicationFocus(bool focus){if(!focus&&Playing&&!Lost&&!Application.isBatchMode&&!InSkills&&!InChart)Paused=true;}
 void SaveScore(){
  if(Score<=best)return;
  best=Score;
  if(Application.isBatchMode)return;
  PlayerPrefs.SetInt("Fathom.Best",best);PlayerPrefs.Save();
 }
 void ResetRun(){
  SaveScore();Clock=age=speed=yaw=bank=pitch=orbit=damage=growth=edge=invulnerable=resetHold=bite=nextBite=0;
  Growth.Reset();Score=Combo=Eaten=FinalXP=FinalStage=0;FinalSP=0;Life=Stamina=100;
  InSkills=false;suppressClick=false;lastSkill=-1;skillMessage="";feedbackUntil=0;
  ResetEcho();ResetVoyage();eye.fieldOfView=55;
  Playing=Paused=Won=boosting=winded=false;range=1;
  lastFlee=lastRush=lastMeal=stamp=lastHit=lastSnap=-5;
  bitesLeft=0;ClearBubbles();hintEnd=0;popup=hint="";
  shark.SetPositionAndRotation(spawn,Quaternion.identity);Pose(0);
  wake.Stop();shoal.Stop();impact.Stop();ResetFish();Follow(1,true);
 }
 void Hint(string message,float seconds){hint=message;hintEnd=Clock+seconds;}
 void EndRun(){
  SaveScore();
  ResetEcho();FinalStage=Stage;FinalXP=XP;FinalSP=Growth.Earned;
  Growth.Reset();Combo=0;InSkills=Paused=false;motion.SetSpeed(0);
  wake.Stop();shoal.Stop();impact.Stop();
  PaintHUD();
 }
 static readonly string[] Milestones={"","现在可以捕食红鲷","可以反击大梭鱼了","潜入深沟，捕获蓝鳍金枪鱼","巨型大白鲨   ·   继续成长至 9 米","远古巨鲨   ·   已达到最大体型"};
 void Meal(int kind){
  int past=Stage;
  bool first=Growth.Earned<OceanGrowth.Cost;
  float beforeSP=Growth.Earned;
  if(!Growth.Feed(kind))return;
  var food=Prey[kind];int gain=food.XP;
  Combo=Clock-lastMeal<2.8f?Min(Combo+1,8):1;lastMeal=stamp=Clock;
  Eaten++;Score+=gain*10*Combo;Life=Min(Growth.Capacity,Life+(3.4f+gain*1.7f)*Growth.MealBonus);
  Stamina=Min(100,Stamina+3.5f);
  if(mealCount==0)mealKind=kind;
  if(mealKind!=kind)mealKind=-1;
  mealCount++;mealXP+=gain;mealSP+=Growth.Earned-beforeSP;
  string label=mealKind<0?"捕食 "+mealCount+" 尾":food.Name+(mealCount==1?"":" ×"+mealCount);
  popup=label+"    +"+mealXP+" 经验"+(mealSP>0?"    +"+mealSP+" SP":"")+(Combo>1?"    "+Combo+" 连捕":"");
  if(first&&Growth.Available>=OceanGrowth.Cost)Hint("已攒够 5 SP    ·    按 Tab 分配技能点",4.4f);
  if(beforeSP<OceanGrowth.Cap&&Growth.Earned==OceanGrowth.Cap)Hint("本局技能点已攒满    ·    Tab 分配剩余点数",4);
  if(Stage>past){
   growth=3.1f;Life=Growth.Capacity;Stamina=100;
   Hint(Milestones[Stage],3.1f);
  }
  if(kind==5&&!Won){
   Won=true;growth=5;Score+=1000;SaveScore();
   Hint("金枪鱼狩猎完成  +1000    ·    G 打开海图",5);
   if(destination<0)NextSite();
  }
  ScatterBubbles();
  if(Clock-lastSnap>.19f){
   lastSnap=Clock;impact.pitch=1.48f-.14f*Stage;impact.volume=volume*.43f;impact.PlayOneShot(shoal.clip);
  }
 }
 void Hurt(int kind){
  if(invulnerable>0||Lost)return;
  Life=Max(0,Life-(kind==11?38:kind==10?32:kind==9?23:Stage==0?25:18)*Growth.DamageRate);damage=1;Combo=0;invulnerable=2.4f;lastHit=Clock;
  Hint(Prey[kind].Name+"袭击   ·   冲刺脱离",1.8f);
  impact.pitch=.58f;impact.volume=.8f*volume;impact.PlayOneShot(wake.clip);
 }
 void Update(){
  var keys=Keyboard.current;var mouse=Mouse.current;
  float dt=Min(Time.deltaTime,.06f);

  if(keys!=null){
   if(keys.mKey.wasPressedThisFrame)muted=!muted;
   if(!InSkills&&!InChart&&(keys.escapeKey.wasPressedThisFrame||keys.pKey.wasPressedThisFrame)&&!Lost)Paused=!Paused;
#if !UNITY_WEBGL || UNITY_EDITOR
   if(Paused&&!InSkills&&!InChart&&keys.qKey.wasPressedThisFrame){SaveScore();Application.Quit();return;}
#endif
   if(!keys.rKey.isPressed)resetting=false;
   resetHold=keys.rKey.isPressed&&!resetting?resetHold+dt:0;
   if(resetHold>.85f||Lost&&keys.rKey.wasPressedThisFrame){resetting=true;ResetRun();PaintHUD();return;}
  }
  bool menuFrame=!Lost&&(ChartInput(keys,mouse)||SkillInput(keys,mouse));
  bool press=(keys!=null&&keys.spaceKey.isPressed)||(mouse!=null&&mouse.leftButton.isPressed&&!suppressClick);
  sea.mute=shoal.mute=wake.mute=impact.mute=muted||Paused||InSkills||InChart;
  EchoMenu(Paused||Lost||menuFrame||InSkills||InChart);if(Paused||Lost||menuFrame||InSkills||InChart){motion.SetSpeed(0);PaintHUD();return;}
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
  if(Playing)Life=Max(0,Life-dt*(.82f+.08f*Stage+(boosting?.82f:0))*Growth.HungerRate-dt*Pressure*Growth.CrushRate);
  if(Lost){EndRun();return;}
  if(Stamina<.01f)winded=true;if(Stamina>30)winded=false;
  bool rush=dash&&!winded;
  Stamina=Clamp(Stamina+dt*(rush?-Growth.SprintDrain:Growth.Recovery),0,100);
  if(rush&&!boosting&&Clock-lastRush>1.6f){
   wake.volume=volume*.45f;wake.pitch=.85f+.043f*Stage;wake.Play();lastRush=Clock;
  }
  boosting=rush;
  age=MoveTowards(age,Stage,dt*.84f);Pose(age);
  bite=Max(0,bite-dt);nextBite-=dt;
  if(nextBite<=0&&(press||CloseFood())){bite=BiteTime;nextBite=.43f;bitesLeft=(Stage==0?2:3)+Growth.ExtraCatch;mealCount=mealXP=0;mealSP=0;}
  yaw+=turn*Growth.TurnRate*Lerp(105,72,Body)*dt;bank=Lerp(bank,-turn*14,dt*5);pitch=Lerp(pitch,-lift*19,dt*5);
  float targetSpeed=drive*(rush?6.7f+Body*2.6f:3.06f+Body*1.35f);
  if(press&&bite>.20f&&drive>0)targetSpeed+=1.9f;
  targetSpeed*=Growth.SwimRate;
  speed=Lerp(speed,targetSpeed,dt*4.5f);
  var rot=Quaternion.Euler(0,yaw,0);
  var p=shark.position+dt*(rot*V.forward*speed+V.up*lift*(rush?4.1f*Growth.DashDepth:2.73f));
  var free=p;p.x=Clamp(p.x,West,East);p.z=Clamp(p.z,South,North);
  if((free-p).sqrMagnitude>.000001f)edge=Clock+.65f;
  float clearance=FloorAt(p);
  for(int i=-4;i<=4;i++){
   V sample=p+rot*V.forward*(i*Body*.53f);
   clearance=Max(clearance,FloorAt(sample));
   if(i==0){clearance=Max(clearance,FloorAt(sample+rot*V.right*Body));clearance=Max(clearance,FloorAt(sample-rot*V.right*Body));}
  }
  float floor=clearance+.29f+.68f*Body;
  p.y=Max(floor,Min(3.65f,p.y));
  shark.SetPositionAndRotation(p,Quaternion.Euler(pitch,yaw,bank));
  motion.SetSpeed(.65+Abs(speed)*.14+(1-Body)*.35);
  if(motion.GetTime()>=cruise.length)motion.SetTime(motion.GetTime()%cruise.length);
  if(mouse!=null){
   if(mouse.rightButton.isPressed)orbit+=mouse.delta.ReadValue().x*.21f;
   else orbit=LerpAngle(orbit,0,1-Exp(-dt*2.35f));
   range=Clamp(range-mouse.scroll.ReadValue().y*.00058f,.79f,1.5f);
  }
  Follow(dt,false);EchoStep(dt);
  sea.volume=MoveTowards(sea.volume,volume*(.43f+.024f*Abs(speed))*(1-.65f*pressure),dt*.84f);
  sea.pitch=Lerp(sea.pitch,.91f+.032f*Abs(speed),dt*3);
  Swim(dt);UpdateMist(dt);if(!Lost)Survey();
  if(Lost){EndRun();return;}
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
  float k=.35f+.65f*Body+Max(0,Body-1)*.43f;
  var offset=Quaternion.Euler(0,yaw+orbit,0)*new V(1.13f*k,1.29f*k,-5.55f*range*k);
  var look=p+rot*new V(.88f*k,-.26f*k+Sin(-pitch*Deg2Rad)*2,4.3f*k);
  if(destination>=0&&Abs(DeltaAngle(0,orbit))<5){
   V approach=Sites[destination]-p;
   look.y+=Clamp(approach.y,-3*k,3*k)*.7f*(1-SmoothStep(0,1,(approach.magnitude-7)/21));
  }
  look=V.Lerp(look,p,SmoothStep(0,1,Abs(DeltaAngle(0,orbit))/56));
  float shoalView=1-SmoothStep(0,1,(V.Distance(p,Sites[2])-13)/14);offset+=new V(-1.45f,1.1f,0)*shoalView;look.y+=.73f*shoalView;V cam=V.Lerp(eye.transform.position,p+offset,snap?1:1-Exp(-dt*9));
  float h=FloorAt(cam)+.46f;
  for(int i=1;i<6;i++){
   float u=i/6f;V q=V.Lerp(cam,p,u);
   h=Max(h,cam.y+(FloorAt(q)+.25f-q.y)/(1-u));
  }
  cam.y=Max(cam.y,Min(h,p.y+4.5f*Max(1,Body)));
  eye.transform.position=cam;eye.transform.LookAt(look);
  eye.fieldOfView=Lerp(eye.fieldOfView,boosting?62:55,dt*4);sky.position=cam;
 }
}
}
