using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
namespace StillSea {
public partial class PelagicDive {
 public static readonly V[] Sites={new V(-78,-2,29),new V(-89,-8,81),new V(-39,-6,129),new V(-76,-27,180)};
 public static readonly string[] Landmarks={"绯红珊瑚礁","沉船湾","外海鱼阵","星火裂谷"};
 static readonly string[] Notes={"神仙鱼群附近有黑鳍礁鲨巡游。","信标在货轮南侧，避开虎鲨。","大白鲨猎场，留意虎鲸鸣声。","跟随灯笼鱼下潜，注意水压。"};
 public bool InChart{get;private set;}
 public int destination=-1;
 int logbook;
 public int Visited{get;private set;}
 public float Pressure=>SmoothStep(0,1,(-shark.position.y-14)/10)*2.1f;
 RectTransform chartRoot,cross,plot;
 Text guide,course,chartCaption,chartTitle,alarm;
 Image[] routes=new Image[4],pins=new Image[4];
 Text[] distances=new Text[4];
 Image close,chartKey,waypoint;
 Texture2D chartTexture;
 bool Logged(int i)=>(logbook&(1<<i))!=0;
 void ResetVoyage(){InChart=false;destination=-1;logbook=Visited=0;}
 void NextSite(){
  float distance=float.MaxValue;destination=-1;
  for(int i=0;i<Sites.Length;i++)if(!Logged(i)){
   float d=(Sites[i]-shark.position).sqrMagnitude;
   if(d<distance){distance=d;destination=i;}
  }
 }
 void Survey(){
  for(int i=0;i<Sites.Length;i++){
   if(V.Distance(Sites[i],shark.position)>Growth.ScanRadius)continue;
   if(Logged(i)){if(destination==i)NextSite();continue;}
   logbook|=1<<i;Visited++;Score+=Visited==4?3000:750;
   if(destination==i||destination<0)NextSite();
   Hint(Visited==4?"四座信标已全部发现    +3000":Landmarks[i]+"    已发现信标    +750",3.5f);
   SaveScore();
  }
 }
 Vector2 MapPoint(V p)=>new Vector2((p.x-West)*2.5f,(p.z-South)*2.5f);
 Texture2D Sounding(){
  int w=544,h=880;var tex=new Texture2D(w,h,TextureFormat.RGBA32,false);
  var pixels=new Color32[w*h];
  for(int y=0;y<h;y++)for(int x=0;x<w;x++){
   V p=new V(West+x*.25f,0,South+y*.25f);
   float height=FloorAt(p),slope=FloorAt(p+new V(.45f,0,.5f))-height;
   float v=Clamp01((height+35)/36);
   Color c=Color.Lerp(new Color(.026f,.037f,.12f),new Color(.04f,.26f,.37f),v);
   c=Color.Lerp(c,new Color(.15f,.54f,.55f),SmoothStep(0,1,(height+12)/12));
   c*=1+Clamp(-.44f*slope,-.6f,.6f);c.a=1;
   if(FloorToInt(height/4)!=FloorToInt((height+slope)/4))c=Color.Lerp(c,Mint,.22f);
   if(y%80==0||x%80==0)c=Color.Lerp(c,Foam,.14f);
   pixels[x+y*w]=c;
  }
  tex.SetPixels32(pixels);tex.Apply(false,true);return tex;
 }
 void BuildChart(){
  chartKey=Fill(readouts,TL,30,-208,258,39,Panel);
  guide=Label(chartKey.rectTransform,TL,16,0,226,39,15,Foam,true);
  course=Label(readouts,TL,33,-254,400,25,15,Gold,true);
  alarm=Label(readouts,TC,0,-139,470,24,15,Red,true);
  waypoint=Fill(radar.rectTransform,CC,0,0,11,11,Gold);waypoint.rectTransform.localRotation=Quaternion.Euler(0,0,45);
  Fill(waypoint.rectTransform,CC,0,0,6,6,DeepInk);
  chartRoot=Box("Sea chart",hud,CC,0,0,0,0);
  Fill(chartRoot,CC,0,0,6000,6000,new Color(0,.018f,.042f,.78f));
  var frame=Fill(chartRoot,CC,0,0,958,612,new Color(.022f,.088f,.119f,.99f)).rectTransform;
  plot=Box("Bathymetry",frame,TL,30,-30,340,550);
  var img=plot.gameObject.AddComponent<RawImage>();img.texture=chartTexture=Sounding();img.raycastTarget=false;
  Label(plot,TR,-9,-5,47,24,16,Foam,true).text="北 ↑";
  Label(plot,BL,10,11,100,22,13,Foam).text="20 m";
  Fill(plot,BL,10,8,50,2,Foam);
  void Place(string name,float x,float z){
   Vector2 t=MapPoint(new V(x,0,z));
   Label(plot,BL,t.x,t.y,130,24,14,Foam,true).text=name;
  }
  Place("白沙湾",-25,9);Place("海藻林",-32,45);Place("玄武深沟",-36,82);
  Place("绯红珊瑚礁",-102,36);Place("沉船湾",-96,90);Place("外海",-45,137);Place("星火裂谷",-87,187);
  Label(frame,TL,407,-26,400,42,28,Foam,true).text="探索海图";
  chartTitle=Label(frame,TR,-34,-33,250,33,17,Mint,true);
  chartCaption=Label(frame,TL,409,-78,513,28,15,HintColor);
  for(int i=0;i<4;i++){
   var pin=pins[i]=Fill(plot,CC,0,0,24,24,Gold);
   pin.rectTransform.anchoredPosition=MapPoint(Sites[i])-new Vector2(170,275);
   Label(pin.rectTransform,CC,0,0,24,24,14,DeepInk,true).text=(i+1).ToString();
   var r=routes[i]=Fill(frame,TL,406,-126-i*87,518,78,Strip);
   r.name="Beacon "+(i+1);
   Label(r.rectTransform,TL,14,-20,45,36,19,Mint,true).text="0"+(i+1);
   Label(r.rectTransform,TL,65,-8,192,32,18,Foam,true).text=Landmarks[i];
   Label(r.rectTransform,TL,65,-40,382,28,14,HintColor).text=Notes[i];
   distances[i]=Label(r.rectTransform,TR,-17,-9,240,28,15,Gold);
  }
  cross=Box("Player",plot,CC,0,0,0,0);
  for(int i=-1;i<=1;i+=2)Fill(cross,CC,4*i,0,4,18,Foam).rectTransform.localRotation=Quaternion.Euler(0,0,i*26);
  Label(frame,TL,407,-485,520,28,14,HintColor).text="按 1–4 或点击信标导航。靠近信标可得分，经验和技能点不变。";
  close=Fill(frame,TL,407,-532,516,48,Mint);
  Label(close.rectTransform,CC,0,0,500,44,17,DeepInk,true).text="返回    [ G ]";
  chartRoot.gameObject.SetActive(false);
 }
 bool ChartInput(Keyboard k,Mouse m){
  if(InSkills)return false;
  bool click=m!=null&&m.leftButton.wasPressedThisFrame;
  bool key=k!=null&&k.gKey.wasPressedThisFrame;
  if(!InChart){
   if(!key&&!(click&&!Paused&&Hit(chartKey.rectTransform,m,eye)))return false;
   InChart=true;suppressClick=click;return true;
  }
  if(key||k!=null&&(k.escapeKey.wasPressedThisFrame||k.pKey.wasPressedThisFrame)||click&&Hit(close.rectTransform,m,eye)){
   InChart=false;suppressClick=click;return true;
  }
  for(int i=0;i<4;i++){
   bool hover=Hit(routes[i].rectTransform,m,eye)||Hit(pins[i].rectTransform,m,eye);
   routes[i].color=hover?new Color(.12f,.29f,.33f):Strip;
   if(k!=null&&(k[Hotkey[i]].wasPressedThisFrame||k[NumberPad[i]].wasPressedThisFrame)||click&&hover){
    destination=destination==i?-1:i;InChart=false;suppressClick=click;break;
   }
  }
  return true;
 }
 void PaintChart(){
  chartTitle.text="已发现   "+Visited+" / 4   座信标";
  chartCaption.text=Waters[Zone]+"   /   水深 "+(8-shark.position.y).ToString("0.0")+" 米     ·     "+Growth.ScanRadius+" 米内自动探测";
  cross.anchoredPosition=MapPoint(shark.position)-new Vector2(170,275);
  cross.localRotation=Quaternion.Euler(0,0,-yaw);
  for(int i=0;i<4;i++){
   distances[i].text=(destination==i?"取消导航   ":Logged(i)?"已发现   ":"")+RoundToInt(V.Distance(shark.position,Sites[i]))+" m   /   水深 "+(8-Sites[i].y)+" m";
   distances[i].color=pins[i].color=Logged(i)?Mint:destination==i?Foam:Gold;
  }
 }
 void UpdateGuide(){
  guide.text="海图   [G]          信标   "+Visited+" / 4";
  if(Clock<hintEnd&&hint.Contains("信标")){notice.text=hint;notice.color=Gold;}
  waypoint.enabled=destination>=0;waypoint.gameObject.SetActive(destination>=0);
  alarm.text=Pressure>.05f?(Growth.Special(3)?"深水区   ·   抗压专长生效":"深水区   ·   饱食消耗加快"):"";
  course.text="";
  if(destination<0)return;
  V q=Sites[destination]-shark.position,local=Quaternion.Euler(0,-yaw,0)*q;
  var plane=new Vector2(local.x,local.z);
  waypoint.rectTransform.anchoredPosition=Vector2.ClampMagnitude(plane*67/Growth.Range,66);
  float angle=Atan2(local.x,local.z)*Rad2Deg;
  string direction=plane.magnitude<3?"附近":Abs(angle)>150?"回转":Abs(angle)>10?(angle>0?"右转":"左转"):"直行";
  course.text=Landmarks[destination]+"   "+CeilToInt(q.magnitude)+" m   "+direction+(Abs(q.y)>3?(q.y>0?"   ↑ 上浮":"   ↓ 下潜"):"");
 }
}
}

