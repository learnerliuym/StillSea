using UnityEngine;
using UnityEngine.UI;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

namespace StillSea {
public partial class FathomDive {
 static readonly Color Foam=new Color(.88f,.97f,1), Mint=new Color(.36f,.96f,.84f),Gold=new Color(1,.82f,.47f),Red=new Color(1,.43f,.35f);
 static readonly Color Panel=new Color(.011f,.064f,.103f,.67f), Rail=new Color(.58f,.76f,.82f,.23f);
 static readonly Vector2 TL=new Vector2(0,1), TR=Vector2.one, TC=new Vector2(.5f,1),BC=new Vector2(.5f,0),BL=Vector2.zero,BR=Vector2.right,CC=new Vector2(.5f,.5f);
 Font font;
 RectTransform hud;
 Image lifeGauge,dashGauge,evolveGauge,veil;
 RawImage radar;
 Texture2D compass;
 Image[] marks;
 Text stageRead,scoreRead,regionRead,lifeRead,chargeRead,feedRead,objective,nearby,notice,feast,watermark,controls,title,caption,stats,help,restart;
 RectTransform modal;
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
  hud=new GameObject("Fathom • HUD",typeof(RectTransform)).GetComponent<RectTransform>();
  var canvas=hud.gameObject.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=eye;canvas.planeDistance=.12f;canvas.sortingOrder=100;
  var scaler=hud.gameObject.AddComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
  scaler.referenceResolution=new Vector2(1280,720);scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
  veil=Fill(hud,CC,0,0,6000,6000,Color.clear);
  var status=Fill(hud,TL,30,-28,258,133,Panel).rectTransform;
  Fill(status,TL,0,0,3,35,Mint);
  stageRead=Label(status,TL,16,-7,159,29,19,Foam,true);
  feedRead=Label(status,TR,-15,-8,99,28,14,Mint);
  Fill(status,TL,16,-42,226,4,Rail);evolveGauge=Fill(status,TL,16,-42,226,4,Mint);
  lifeRead=Label(status,TL,16,-53,226,22,14,Foam);
  Fill(status,TL,16,-79,226,5,Rail);lifeGauge=Fill(status,TL,16,-79,226,5,Gold);
  chargeRead=Label(status,TL,16,-90,226,22,14,Foam);
  Fill(status,TL,16,-116,226,4,Rail);dashGauge=Fill(status,TL,16,-116,226,4,new Color(.43f,.8f,1));
  regionRead=Label(hud,TC,0,-27,480,30,19,Foam,true);
  objective=Label(hud,TC,0,-59,530,22,15,Mint);
  notice=Label(hud,TC,0,-101,645,30,20,Gold,true);
  feast=Label(hud,CC,0,-78,500,30,19,Gold,true);
  radar=Box("Sonar",hud,TR,-31,-26,151,151).gameObject.AddComponent<RawImage>();radar.raycastTarget=false;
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
  nearby=Label(hud,TR,-27,-184,300,26,16,Foam,true);
  scoreRead=Label(hud,BL,30,29,320,32,21,Foam,true);
  watermark=Label(hud,BR,-30,30,253,26,15,Foam);
  controls=Label(hud,BC,0,32,716,25,15,Foam);
  modal=Fill(hud,CC,0,0,610,314,new Color(.014f,.065f,.093f,.93f)).rectTransform;
  Fill(modal,TC,0,0,76,3,Mint);
  title=Label(modal,TC,0,-27,580,50,32,Foam,true);
  caption=Label(modal,TC,0,-83,560,29,17,Mint);
  stats=Label(modal,TC,0,-125,580,29,18,Foam);
  help=Label(modal,TC,0,-167,570,57,15,Foam);
  restart=Label(modal,TC,0,-244,560,36,20,Gold,true);
 }
 void Gauge(Image image,float fraction){image.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,226*Clamp01(fraction));}
 void PaintHUD(){
  var p=shark.position;
  bool adult=Stage==3;
  stageRead.text=Age[Stage]+"   "+(Body*5).ToString("0.00")+" m";
  feedRead.text=adult?"":XP+" / "+Threshold[Stage+1];
  Gauge(evolveGauge,adult?1:(XP-Threshold[Stage])/(float)(Threshold[Stage+1]-Threshold[Stage]));
  lifeRead.text="饱食度    "+CeilToInt(Life)+"%";chargeRead.text="体力       "+CeilToInt(Stamina)+"%"+(winded?"    恢复中":"");
  lifeGauge.color=Life<25?Red:Gold;Gauge(lifeGauge,Life*.01f);Gauge(dashGauge,Stamina*.01f);
  regionRead.text=Waters[Zone]+"    /    "+(8-p.y).ToString("0.0")+" m";
  objective.text=Won?"狩猎完成   ·   自由探索":adult?"深沟目标   /   蓝鳍金枪鱼":Stage==2?"反击大梭鱼，继续捕食直到成年":Stage==1?"寻找红鲷   ·   避开大梭鱼":"捕食小鱼，长到 2.55 米";
  bool warning=Danger<10;
  notice.text=resetHold>.12f?"长按 R 重新开始…":Clock<edge?"海域边界   ·   转向返回":warning?"大梭鱼逼近    "+Danger.ToString("0.0")+" m":Clock<hintEnd?hint:Life<24?"饥饿   ·   尽快捕食":"";
  notice.color=warning||Life<24||damage>0?Red:Gold;
  feast.text=Clock-stamp<1.24f?popup:"";
  feast.rectTransform.anchoredPosition=new Vector2(0,-80+Min(1.2f,Clock-stamp)*21);
  scoreRead.text=Score.ToString("D6")+"   /   "+Eaten+" 尾";
  controls.text=!Playing||Clock<8?"W 前进    A D 转向    ↑ ↓ 升降    按住空格捕食    Shift 冲刺":"";
  watermark.text=(muted?"已静音     ":"")+"P  暂停与操作";
  veil.color=new Color(.7f,.08f,.02f,damage*.26f);
  var inv=Quaternion.Euler(0,-yaw,0);
  for(int j=0;j<marks.Length;j++){
   V local=inv*(centers[j]-p);var xz=new Vector2(local.x,local.z);var mark=marks[j];
   int kind=packs[j].kind;
   bool gold=adult&&kind==5;
   mark.enabled=alive[j]!=0&&(xz.sqrMagnitude<32*32||gold);
   if(!mark.enabled)continue;
   var z=mark.rectTransform;z.anchoredPosition=Vector2.ClampMagnitude(xz*2.12f,67);
   mark.color=gold?Gold:kind==6&&Stage<2?Red:Required[kind]>Stage?new Color(.49f,.62f,.69f):Mint;
   z.localRotation=Quaternion.Euler(0,0,kind==6||gold?45:0);z.sizeDelta=Vector2.one*(kind==6||gold?7:5);
  }
  if(Target>=0){
   V delta=school[Target].position-Mouth,local=inv*delta;float deg=Atan2(local.x,local.z)*Rad2Deg;
   string steer=Abs(deg)>135?"回转":Abs(deg)>22?(deg>0?"右转":"左转"):"前方";
   nearby.text=Species[kinds[Target]]+"   "+delta.magnitude.ToString("0.0")+" m    "+steer+(Abs(delta.y)>.68f?(delta.y>0?" ↑":" ↓"):"");
  }else nearby.text="声呐   /   32 m";
  modal.gameObject.SetActive(Paused||Lost);
  if(!Paused&&!Lost)return;
  title.text=Lost?(Won?"狩猎完成":"本次潜游结束"):"暂停";
  caption.text=Lost?(Clock-lastHit<.3f?"遭到大梭鱼袭击":"饱食度耗尽"):"青色可捕食    /    红色有威胁    /    金色为成年目标";
  stats.text="得分  "+Score+"       捕食  "+Eaten+" 尾       最佳  "+Max(Score,best);
  help.text=Lost?"靠近鱼群时按住空格，冲刺穿过鱼群。":"W S 前后   ·   A D 转向   ·   ↑ ↓ 升降   ·   Shift 冲刺   ·   空格或左键捕食\n右键环视   ·   滚轮调距离   ·   M 静音   ·   长按 R 重开   ·   Q 退出";
  restart.text=Lost?"按 R 再来一局":"按 P 或 Esc 继续";
 }
}
}
