using UnityEngine;
using UnityEngine.UI;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

namespace StillSea {
public partial class PelagicDive {
 static readonly Color Foam=new Color(.88f,.97f,1), Mint=new Color(.36f,.96f,.84f),Gold=new Color(1,.82f,.47f),Red=new Color(1,.43f,.35f);
 static readonly Color Panel=new Color(.011f,.064f,.103f,.67f), Rail=new Color(.58f,.76f,.82f,.23f);
 static readonly Vector2 TL=new Vector2(0,1), TR=Vector2.one, TC=new Vector2(.5f,1),BC=new Vector2(.5f,0),BL=Vector2.zero,BR=Vector2.right,CC=new Vector2(.5f,.5f);
 Font font;
 RectTransform hud;
 Image lifeGauge,dashGauge,evolveGauge,veil;
 RawImage radar;
 Texture2D compass;
 Image[] marks;
 Text wildlife,stageRead,scoreRead,regionRead,lifeRead,chargeRead,feedRead,objective,nearby,notice,feast,watermark,controls,title,caption,stats,help,restart;
 RectTransform modal,readouts;
 Text pointsRead,skillLabel; Image pointsButton;
 RectTransform Box(string id,RectTransform parent,Vector2 pin,float x,float y,float w,float h){
  var r=new GameObject(id,typeof(RectTransform)).GetComponent<RectTransform>();
  r.SetParent(parent,false);r.anchorMin=r.anchorMax=r.pivot=pin;r.anchoredPosition=new Vector2(x,y);r.sizeDelta=new Vector2(w,h);return r;
 }
 Image Fill(RectTransform root,Vector2 pin,float x,float y,float w,float h,Color c){
  var img=Box("Gauge",root,pin,x,y,w,h).gameObject.AddComponent<Image>();img.color=c;img.raycastTarget=false;return img;
 }
 Text Label(RectTransform root,Vector2 pin,float x,float y,float w,float h,int pt,Color tint,bool bold=false){
  var label=Box("Legend",root,pin,x,y,w,h).gameObject.AddComponent<Text>();
  label.font=font;label.fontSize=pt;label.color=tint;label.raycastTarget=false;
  label.alignment=pin.x==0?TextAnchor.MiddleLeft:pin.x==1?TextAnchor.MiddleRight:TextAnchor.MiddleCenter;
  label.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;label.horizontalOverflow=HorizontalWrapMode.Overflow;label.verticalOverflow=VerticalWrapMode.Overflow;
  var shadow=label.gameObject.AddComponent<Shadow>();shadow.effectDistance=new Vector2(0,-1);shadow.effectColor=new Color(0,.028f,.05f,.81f);
  return label;
 }
 void BuildHUD(){
  font=Font.CreateDynamicFontFromOSFont(new[]{"Microsoft YaHei UI","Microsoft YaHei","SimHei","Arial Unicode MS","Noto Sans CJK SC","Arial"},24);
  hud=new GameObject("Undercurrent • HUD",typeof(RectTransform)).GetComponent<RectTransform>();
  var canvas=hud.gameObject.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=eye;canvas.planeDistance=.12f;canvas.sortingOrder=100;
  var scaler=hud.gameObject.AddComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
  scaler.referenceResolution=new Vector2(1280,720);scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
  readouts=Box("Dive",hud,CC,0,0,0,0);
  readouts.anchorMin=Vector2.zero;readouts.anchorMax=Vector2.one;readouts.sizeDelta=Vector2.zero;
  veil=Fill(readouts,CC,0,0,6000,6000,Color.clear);
  var status=Fill(readouts,TL,30,-28,258,133,Panel).rectTransform;
  Fill(status,TL,0,0,3,35,Mint);
  stageRead=Label(status,TL,16,-7,159,29,17,Foam,true);
  feedRead=Label(status,TR,-15,-8,99,28,13,Mint);
  Fill(status,TL,16,-42,226,4,Rail);evolveGauge=Fill(status,TL,16,-42,226,4,Mint);
  lifeRead=Label(status,TL,16,-53,226,22,14,Foam);
  Fill(status,TL,16,-79,226,5,Rail);lifeGauge=Fill(status,TL,16,-79,226,5,Gold);
  chargeRead=Label(status,TL,16,-90,226,22,14,Foam);
  Fill(status,TL,16,-116,226,4,Rail);dashGauge=Fill(status,TL,16,-116,226,4,new Color(.43f,.8f,1));
  pointsButton=Fill(readouts,TL,30,-165,258,39,Panel);
  pointsRead=Label(pointsButton.rectTransform,TL,16,0,125,39,15,Gold,true);
  skillLabel=Label(pointsButton.rectTransform,TR,-15,0,125,39,15,Mint,true);
  skillLabel.text="加点 [Tab]";
  regionRead=Label(readouts,TC,0,-27,480,30,19,Foam,true);
  objective=Label(readouts,TC,0,-59,530,22,15,Mint);
  notice=Label(readouts,TC,0,-101,645,30,20,Gold,true);
  feast=Label(readouts,CC,0,-78,500,30,19,Gold,true);
  radar=Box("Sonar",readouts,TR,-31,-26,151,151).gameObject.AddComponent<RawImage>();radar.raycastTarget=false;
  compass=new Texture2D(302,302,TextureFormat.RGBA32,false);
  var pixels=new Color32[302*302];
  for(int y=0;y<302;y++)for(int x=0;x<302;x++){
   float dx=x-150.5f,dy=y-150.5f,r=Sqrt(dx*dx+dy*dy);
   Color c=r<148?new Color(.012f,.068f,.098f,.68f):Color.clear;
   if(dy>0&&Abs(dx)<dy*.48f&&r<147)c=new Color(.13f,.33f,.38f,.47f);
   if(r<148&&(Abs(dx)<1||Abs(dy)<1||Abs(r-74)<1))c=new Color(.40f,.83f,.85f,.2f);
   if(Abs(r-148)<1.45f)c=new Color(.57f,.88f,.94f,.58f);
   if(r>136&&r<149&&Abs(Sin(Atan2(dx,dy)*12))<.09f)c=Mint;
   if(dy<14&&dy> -11&&Abs(dx)<(14-dy)*.36f&&dy> -5-Abs(dx)*.7f)c=Foam;
   pixels[x+y*302]=c;
  }
  compass.SetPixels32(pixels);compass.Apply(false,true);radar.texture=compass;
  marks=new Image[packs.Length];for(int j=0;j<marks.Length;j++)marks[j]=Fill(radar.rectTransform,CC,0,0,5,5,Mint);
  wildlife=Label(readouts,TR,-27,-211,320,23,14,Gold);nearby=Label(readouts,TR,-27,-184,300,26,16,Foam,true);
  scoreRead=Label(readouts,BL,30,29,320,32,21,Foam,true);
  watermark=Label(readouts,BR,-30,30,253,26,15,Foam);
  controls=Label(readouts,BC,0,32,716,25,15,Foam);
  modal=Fill(hud,CC,0,0,610,314,new Color(.014f,.065f,.093f,.93f)).rectTransform;
  Fill(modal,TC,0,0,76,3,Mint);
  title=Label(modal,TC,0,-27,580,50,32,Foam,true);
  caption=Label(modal,TC,0,-83,560,29,17,Mint);
  stats=Label(modal,TC,0,-125,580,29,18,Foam);
  help=Label(modal,TC,0,-167,570,57,14,Foam);
  restart=Label(modal,TC,0,-244,560,36,20,Gold,true);
 }
 void Gauge(Image image,float fraction){image.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,226*Clamp01(fraction));}
 void PaintHUD(){
  chartRoot.gameObject.SetActive(InChart);
  overlay.gameObject.SetActive(InSkills);
  readouts.gameObject.SetActive(!InSkills&&!InChart&&!Lost);
  modal.gameObject.SetActive(!InSkills&&!InChart&&(Paused||Lost));
  if(InChart){PaintChart();return;}
  if(InSkills){PaintSkills();return;}
  var p=shark.position;
  int form=Lost?FinalStage:Stage;
  int xp=Lost?FinalXP:XP;
  bool adult=form>=3,full=form==Length.Length-1;
  bool available=Growth.Available>=OceanGrowth.Cost&&!Growth.MaxSkills;
  pointsRead.text="技能点    "+Growth.Available+" SP";
  pointsButton.color=available?new Color(.05f,.24f,.245f,.94f):Panel;
  pointsRead.color=available?Gold:Foam;
  skillLabel.color=available?Mint:HintColor;
  skillLabel.text=Growth.MaxSkills?"已分完   [ Tab ]":"加点   [ Tab ]";
  stageRead.text=Age[form]+"   "+(Body*5).ToString("0.00")+" m";
  feedRead.text=full?"满级":xp+" / "+Threshold[form+1];
  Gauge(evolveGauge,full?1:(xp-Threshold[form])/(float)(Threshold[form+1]-Threshold[form]));
  lifeRead.text="饱食度    "+CeilToInt(Life)+" / "+Growth.Capacity;chargeRead.text="体力       "+CeilToInt(Stamina)+"%"+(winded?"    恢复中":"");
  lifeGauge.color=Life<25?Red:Gold;Gauge(lifeGauge,Life/Growth.Capacity);Gauge(dashGauge,Stamina*.01f);
  regionRead.text=Waters[Zone]+"    /    "+(8-p.y).ToString("0.0")+" m";
  objective.text=Lost?"":Won?(full?"远古巨鲨   ·   自由探索":"继续捕食   ·   成长至 "+Length[form+1].ToString("0.#")+" 米"):adult?"狩猎目标   /   蓝鳍金枪鱼":Stage==2?"反击大梭鱼，继续捕食直到成年":Stage==1?"寻找红鲷   ·   避开大梭鱼":"捕食小鱼，长到 2.55 米";
  bool warning=Danger<Growth.WarningRange;
  notice.text=Lost?"":resetHold>.12f?"长按 R 重新开始…":Clock<edge?"海域边界   ·   转向返回":warning?Prey[warningKind].Name+"在附近    "+Danger.ToString("0.0")+" m":Clock<hintEnd?hint:Life<24?"饥饿   ·   尽快捕食":"";
  notice.color=warning||Life<24||damage>0?Red:Gold;
  feast.text=!Lost&&Clock-stamp<1.24f?popup:"";
  feast.rectTransform.anchoredPosition=new Vector2(0,-80+Min(1.2f,Clock-stamp)*21);
  scoreRead.text=Score.ToString("D6")+"   /   "+Eaten+" 尾";
  controls.text=!Playing||Clock<8?"W 前进    A D 转向    ↑ ↓ 升降    按住空格捕食    Shift 冲刺":"";
  wildlife.text=Lost?"":Activity();watermark.text=(muted?"已静音     ":"")+"P  暂停与操作";
  veil.color=new Color(.7f,.08f,.02f,damage*.26f);
  var inv=Quaternion.Euler(0,-yaw,0);
  for(int j=0;j<marks.Length;j++){
   V local=inv*(centers[j]-p);var xz=new Vector2(local.x,local.z);var mark=marks[j];
   int kind=packs[j].kind;
   bool gold=adult&&kind==5&&!Won;
   mark.enabled=alive[j]!=0&&(xz.sqrMagnitude<=Growth.Range*Growth.Range||gold);
   if(!mark.enabled)continue;
   var z=mark.rectTransform;z.anchoredPosition=Vector2.ClampMagnitude(xz*(67f/Growth.Range),67);
   mark.color=gold?Gold:Threat(kind)&&Stage<Prey[kind].MinStage?Red:Prey[kind].MinStage>Stage?new Color(.49f,.62f,.69f):Mint;
   z.localRotation=Quaternion.Euler(0,0,Threat(kind)||gold?45:0);z.sizeDelta=Vector2.one*(Threat(kind)||gold?7:5);
  }
  if(Target>=0){
   V delta=school[Target].position-Mouth,local=inv*delta;float deg=Atan2(local.x,local.z)*Rad2Deg;
   string steer=Abs(deg)>135?"回转":Abs(deg)>22?(deg>0?"右转":"左转"):"前方";
   nearby.text=Prey[kinds[Target]].Name+"   "+delta.magnitude.ToString("0.0")+" m    "+steer+(Abs(delta.y)>.68f?(delta.y>0?" ↑":" ↓"):"");
  }else nearby.text="声呐   /   "+Growth.Range+" m";

  UpdateGuide();
  if(!Paused&&!Lost)return;
  title.text=Lost?"本次潜游结束":"暂停";
  caption.text=Lost?(Clock-lastHit<.3f?"遭到大梭鱼袭击":"饱食度耗尽")+"    /    "+Age[FinalStage]+"    /    "+FinalXP+" 经验    /    "+FinalSP+" SP":"青色可捕食    /    红色有威胁    /    金色为成年目标";
  stats.text="得分  "+Score+"       捕食  "+Eaten+" 尾       最佳  "+Max(Score,best);
  help.text=Lost?"本局经验、技能点和属性已清零。\n最高分保留，下局从幼鲨开始。":"W S 前后   ·   A D 转向   ·   ↑ ↓ 升降   ·   Shift 冲刺   ·   空格或左键捕食\nG 海图   ·   Tab 加点   ·   右键环视   ·   M 静音   ·   长按 R 重开   ·   Q 退出";
  restart.text=Lost?"按 R 再来一局":resetHold>.12f?"长按 R 重新开始…":"按 P 或 Esc 继续";
 }
}
}

