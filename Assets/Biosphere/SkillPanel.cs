using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static UnityEngine.Mathf;

namespace StillSea {
public partial class PelagicDive {
 static readonly Color HintColor=new Color(.60f,.76f,.79f);
 static readonly Color DeepInk=new Color(.012f,.088f,.122f);
 static readonly Color Disabled=new Color(.22f,.34f,.38f);
 static readonly Color Strip=new Color(.075f,.18f,.21f);
 static readonly Key[] Hotkey={Key.Digit1,Key.Digit2,Key.Digit3,Key.Digit4,Key.Digit5,Key.Digit6};
 static readonly Key[] NumberPad={Key.Numpad1,Key.Numpad2,Key.Numpad3,Key.Numpad4,Key.Numpad5,Key.Numpad6};
 static readonly string[] Perks={"转向速度 +28%","每口多捕 1 尾","进食恢复 +50%","深水额外消耗 −68%","冲刺升降速度 +60%","探测距离 6 → 10 米"};
 static readonly string[] Benefit={
  "巡游和冲刺速度 +3%","咬合范围 +4%","饱食上限 +4，消耗 −2%",
  "受到的伤害 −5%","冲刺消耗 −3%，恢复 +4%","声呐 +2 米，预警 +0.8 米"
 };
 class SkillRow {
  public Image bg,button;
  public Text number,rank,plus,perk;
  public Image[] segments=new Image[OceanGrowth.Limit];
 }
 SkillRow[] rows=new SkillRow[OceanGrowth.Count];
 RectTransform overlay;
 RawImage portrait;
 Image back,xpTrack;
 Text portraitAge,bodySize,experience,nextForm,pointBank,result,summary,amount,backLabel;
 int lastSkill=-1,hover=-1;
 float feedbackUntil;
 string skillMessage="";
 bool suppressClick,overBack;
 static bool Hit(RectTransform r,Mouse mouse,Camera cam){
  return mouse!=null&&RectTransformUtility.RectangleContainsScreenPoint(r,mouse.position.ReadValue(),cam);
 }
 bool SkillInput(Keyboard keyboard,Mouse mouse){
  bool click=mouse!=null&&mouse.leftButton.wasPressedThisFrame;
  if(mouse==null||!mouse.leftButton.isPressed)suppressClick=false;
  bool tab=keyboard!=null&&keyboard.tabKey.wasPressedThisFrame;
  if(!InSkills){
   if(!tab&&(Paused||!click||!Hit(pointsButton.rectTransform,mouse,eye)))return false;
   InSkills=true;overlay.gameObject.SetActive(true);
   suppressClick=click;feedbackUntil=0;hover=-1;overBack=false;lastSkill=-1;
   return true;
  }
  overBack=Hit(back.rectTransform,mouse,eye);
  if(tab||keyboard!=null&&(keyboard.escapeKey.wasPressedThisFrame||keyboard.pKey.wasPressedThisFrame)||click&&overBack){
   InSkills=false;overlay.gameObject.SetActive(false);
   suppressClick=mouse!=null&&mouse.leftButton.isPressed;
   return true;
  }
  hover=-1;
  for(int i=0;i<rows.Length;i++){
   bool inside=Hit(rows[i].button.rectTransform,mouse,eye);
   if(inside)hover=i;
   if((click&&inside)||keyboard!=null&&(keyboard[Hotkey[i]].wasPressedThisFrame||keyboard[NumberPad[i]].wasPressedThisFrame)){
    Buy(i);break;
   }
  }
  return true;
 }
 void Buy(int i){
  feedbackUntil=Time.unscaledTime+1.65f;lastSkill=-1;
  int oldCapacity=Growth.Capacity;
  if(!Growth.Upgrade(i)){
   skillMessage=Growth.MaxSkills?"本局 20 级已分配完毕":Growth.Rank(i)>=OceanGrowth.Limit?"这项能力已满级":"还差 "+(OceanGrowth.Cost-Growth.Available)+" SP，继续捕食";
   return;
  }
  Life=Min(Growth.Capacity,Life+Growth.Capacity-oldCapacity);
  lastSkill=i;
  skillMessage=Growth.Rank(i)==5?"已解锁    "+Perks[i]:OceanGrowth.Traits[i]+" 升至 "+Growth.Rank(i)+" 级     ·     剩余 "+Growth.Available+" SP";
 }
 void BuildSkills(){
  overlay=Box("Skills",hud,CC,0,0,0,0);
  overlay.anchorMin=Vector2.zero;overlay.anchorMax=Vector2.one;overlay.sizeDelta=Vector2.zero;
  Fill(overlay,CC,0,0,6000,6000,new Color(.001f,.022f,.04f,.74f));
  var sheet=Fill(overlay,CC,0,0,1096,604,new Color(.029f,.096f,.122f,.99f)).rectTransform;
  var left=Fill(sheet,TL,0,0,416,604,new Color(.045f,.147f,.175f)).rectTransform;
  portrait=Box("Current body",left,TL,0,0,416,258).gameObject.AddComponent<RawImage>();portrait.raycastTarget=false;
  Label(left,TL,26,-16,348,31,14,Mint,true).text="静 海     /     本局成长";
  Fill(left,TL,0,-257,416,1,new Color(.36f,.91f,.82f,.41f));
  portraitAge=Label(left,TL,28,-278,248,42,28,Foam,true);
  bodySize=Label(left,TR,-30,-282,130,38,22,Mint,true);
  experience=Label(left,TL,30,-336,350,26,16,Foam);
  Fill(left,TL,30,-371,356,5,Rail);xpTrack=Fill(left,TL,30,-371,356,5,Mint);
  nextForm=Label(left,TL,30,-383,360,29,15,HintColor);
  Fill(left,TL,30,-430,356,1,Rail);
  summary=Label(left,TL,30,-442,370,31,14,Foam);
  Label(left,TL,30,-475,364,29,14,HintColor).text="死亡或重开后清空本局成长，只保留最高分。";
  back=Fill(left,TL,30,-528,356,48,Mint);
  back.name="ResumeDiving";
  backLabel=Label(back.rectTransform,CC,0,0,340,48,17,DeepInk,true);
  var right=Box("Traits",sheet,TR,0,0,680,604);
  Label(right,TL,32,-18,225,45,26,Foam,true).text="能力加点";
  pointBank=Label(right,TR,-32,-18,305,45,23,Gold,true);
  Label(right,TL,33,-65,444,24,15,HintColor).text="按 1–6 或点击 ＋   ·   每级 5 SP，单局共 20 级";
  amount=Label(right,TR,-32,-65,150,24,15,Mint);
  for(int i=0;i<rows.Length;i++){
   var row=rows[i]=new SkillRow();
   row.bg=Fill(right,TL,24,-105-i*73,632,68,Strip);
   var t=row.bg.rectTransform;
   row.number=Label(t,TL,12,-6,40,28,14,HintColor,true);row.number.text="0"+(i+1);
   Label(t,TL,48,-5,79,29,18,Foam,true).text=OceanGrowth.Traits[i];
   Label(t,TL,48,-32,245,29,13,HintColor).text=Benefit[i];
   row.rank=Label(t,TL,298,-6,250,28,15,Foam);
   for(int n=0;n<OceanGrowth.Limit;n++)row.segments[n]=Fill(t,TL,298+n*25,-36,20,5,Rail);
   row.perk=Label(t,TL,298,-48,256,18,12,HintColor);
   row.button=Fill(t,TR,-12,-11,48,46,Mint);
   row.button.name="Plus"+i;
   row.plus=Label(row.button.rectTransform,CC,0,1,48,46,25,DeepInk,true);
  }
  result=Label(right,TL,34,-552,610,34,15,HintColor);
  overlay.gameObject.SetActive(false);
 }
 string Stat(int i){
  int rank=Growth.Rank(i);
  switch(i){
   case 0:return "速度 +"+rank*3+"%";
   case 1:return "范围 +"+rank*4+"%";
   case 2:return "上限 "+Growth.Capacity;
   case 3:return "减伤 "+rank*5+"%";
   case 4:return "恢复 +"+rank*4+"%";
   default:return "声呐 "+Growth.Range+" 米";
  }
 }
 void PaintSkills(){
  portrait.texture=portraits[Stage];
  portraitAge.text=Age[Stage];bodySize.text=Length[Stage].ToString("0.00")+" m";
  experience.text="成长经验      "+XP+(Growth.MaxForm?"   ·   满级":" / "+Threshold[Stage+1]);
  float part=Growth.MaxForm?1:(XP-Threshold[Stage])/(float)(Threshold[Stage+1]-Threshold[Stage]);
  xpTrack.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,356*Clamp01(part));
  nextForm.text=Growth.MaxForm?"已长成最大体型":("再获得 "+(Threshold[Stage+1]-XP)+" 经验，长成 "+Length[Stage+1].ToString("0.##")+" 米 "+Age[Stage+1]);
  summary.text="已捕食 "+Eaten+" 尾      获得 "+Growth.Earned+" SP      已用 "+Growth.Spent+" SP";
  pointBank.text="可用  "+Growth.Available+" SP";
  amount.text="已分配  "+Growth.Spent/OceanGrowth.Cost+" / "+OceanGrowth.Budget+" 级";
  back.color=overBack?Foam:Mint;
  backLabel.text=(Paused?"返回暂停菜单":"继续潜游")+"      [ Tab ]";
  bool feedback=Time.unscaledTime<feedbackUntil;
  for(int i=0;i<rows.Length;i++){
   var r=rows[i];int level=Growth.Rank(i);
   bool can=Growth.CanBuy(i),max=level==OceanGrowth.Limit;
   r.bg.color=i==hover||feedback&&i==lastSkill?new Color(.08f,.27f,.29f):Strip;
   r.rank.text=level+" / "+OceanGrowth.Limit+"      "+Stat(i);
   r.perk.text=(level>=5?"已解锁   ":"5 级   ")+Perks[i];
   r.perk.color=level>=5?Gold:HintColor;
   r.rank.color=level>0?Mint:HintColor;
   r.number.color=can?Mint:HintColor;
   for(int n=0;n<OceanGrowth.Limit;n++)r.segments[n].color=n<level?Mint:Rail;
   r.button.color=max?Strip:can?(hover==i?Foam:Mint):Disabled;
   r.plus.text=max?"满级":"+";r.plus.fontSize=max?15:26;r.plus.color=max?Gold:can?DeepInk:HintColor;
  }
  result.color=feedback?(lastSkill<0?Gold:Mint):HintColor;
  result.text=feedback?skillMessage:Growth.MaxSkills?"本局 20 级已全部分配。捕食仍可积累经验和分数。":Growth.Available<OceanGrowth.Cost?"再获得 "+(OceanGrowth.Cost-Growth.Available)+" SP 就能升级。每条小鱼提供 0.25 SP。":"每项达到 5 级可解锁专长。本局分配后无法撤回。";
 }
}
}
