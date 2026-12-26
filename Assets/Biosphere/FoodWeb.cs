using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
namespace StillSea {
public partial class PelagicDive {
 public static bool IsShark(int k)=>k>=9&&k<=11;
 public static bool Threat(int k)=>k==6||IsShark(k);
 static bool Hunts(int k)=>Threat(k)||k==5;
 public static bool Diet(int hunter,int food){
  bool tiny=food==0||food==1||food==2||food==7||food==8||food==12;
  if(hunter==5)return food==2||food==8;
  if(hunter==6)return tiny;
  if(hunter==9)return tiny||food==3||food==4;
  if(hunter==10)return food==4||food==6||food==9||tiny;
  if(hunter==11)return food==5||food==6||food==9||food==4||food==10||food==2;
  return false;
 }
 class Hunter {
  public int id,kind,pack,prey=-1;
  public float digest,review,leash,range;
  public bool player;
  public bool Busy=>player||prey>=0;
  public void Stop(){player=false;prey=-1;}
 }
 Hunter[] brains;
 V[] repel;
 int[] claim;
 public int[] Meals=new int[13];
 public int Decisions,Evading;
 int warningKind;
 public int WarningKind=>warningKind;
 float census,remoteTick;
 public int OffshoreMeals{get;private set;}
 string sighting="";
 float sightingEnd;
 string Activity(){
  if(Clock<sightingEnd)return sighting;
  Hunter focus=null;
  float r=Min(24,Growth.Range*.62f);float best=r*r;
  foreach(var h in brains){
   if(h==null||!Threat(h.kind)||!InWater(h.id))continue;
   float d=(school[h.id].position-shark.position).sqrMagnitude;
   if(d<best){best=d;focus=h;}
  }
  if(focus==null)return "";
  string animal=Prey[focus.kind].Name;
  if(Clock<retreat[focus.id])return animal+"   ·   退避";
  if(Clock<focus.digest)return animal+"   ·   巡游";
  if(focus.player)return animal+"   ·   正在追你";
  if(focus.prey>=0)return animal+"   →   "+Prey[kinds[focus.prey]].Name;
  return animal+"   ·   觅食";
 }
 // Off-screen groups use their patrol routes and a sparse encounter check.
 void DistantSchools(){
  if(Clock<remoteTick)return;
  remoteTick=Clock+2;
  foreach(var pack in packs){
   if((pack.home-shark.position).sqrMagnitude<52*52)continue;
   for(int n=pack.first;n<pack.first+pack.n;n++)
    if(respawn[n]>0&&respawn[n]<=Clock)respawn[n]=0;
  }
  foreach(var h in brains){
   if(h==null||Clock<h.digest||!Active(h.id))continue;
   var g=packs[h.pack];
   if((g.home-shark.position).sqrMagnitude<60*60)continue;
   V p=g.Path(Clock)+origin[h.id];float best=h.range*h.range*.63f;int pick=-1;
   foreach(var prey in packs){
    if(!Diet(h.kind,prey.kind)||(prey.home-p).sqrMagnitude>400)continue;
    float sq=(prey.Path(Clock)-p).sqrMagnitude;
    if(sq>best||(prey.home-shark.position).sqrMagnitude<48*48)continue;
    int count=0,candidate=-1;
    for(int n=prey.first;n<prey.first+prey.n;n++)if(Active(n)){candidate=n;count++;}
    if(count<=prey.n/2)continue;
    pick=candidate;best=sq;
   }
   if(pick<0)continue;
   respawn[pick]=Clock+19;
   fins[pick].enabled=false;h.digest=Clock+18+Noise(h.id)*7;OffshoreMeals++;
  }
 }
 void SetupWeb(){
  brains=new Hunter[school.Length];repel=new V[school.Length];claim=new int[school.Length];
  for(int j=0;j<packs.Length;j++){
   var g=packs[j];int k=g.kind;
   if(!Hunts(k))continue;
   for(int i=g.first;i<g.first+g.n;i++)
    brains[i]=new Hunter{id=i,kind=k,pack=j,leash=k==9?10:k==10?17:k==11?24:13,range=k==9?8:k==10?13:k==11?16:10.5f};
  }
 }
 void ResetWeb(){
  System.Array.Clear(Meals,0,Meals.Length);Decisions=Evading=0;census=0;remoteTick=6;OffshoreMeals=0;sightingEnd=0;warningKind=6;
  System.Array.Clear(repel,0,repel.Length);
  foreach(var h in brains)if(h!=null){
   h.Stop();h.digest=1.7f+Noise(h.id)*3.4f;h.review=0;
  }
 }
 bool InWater(int i)=>Active(i)&&fins[i].enabled;
 void Think(){
  if(!Playing||Clock<census)return;
  census=Clock+.16f;DistantSchools();
  System.Array.Clear(repel,0,repel.Length);
  System.Array.Clear(claim,0,claim.Length);
  Evading=0;
  foreach(var h in brains){
   if(h==null)continue;
   int i=h.id,k=h.kind;
   V p=school[i].position,home=packs[h.pack].home;
   if(!InWater(i)||(p-shark.position).sqrMagnitude>36*36){h.Stop();continue;}
   if(EncounterTime>=0&&(p-orca.position).sqrMagnitude<16*16)retreat[i]=Clock+2.2f;
   bool chase=Clock>=h.digest&&Clock>=retreat[i]&&(p-home).sqrMagnitude<h.leash*h.leash;
   if(!chase)h.Stop();
   bool choose=chase&&Clock>=h.review;
   float best=h.range*h.range;
   int pick=-1;
   if(choose){
    h.review=Clock+.25f+.18f*Noise(i);
    // Reef sharks defend a small core. Other hunters prefer an easier meal.
    float d=(p-shark.position).sqrMagnitude;
    bool intruder=k==9&&(shark.position-home).sqrMagnitude<36;
    float bias=intruder?.07f:k==6?.59f:1.2f;
    if(Threat(k)&&Stage<Prey[k].MinStage&&d<best&&d*bias<best&&(shark.position-home).sqrMagnitude<h.leash*h.leash){
     best=d*bias;pick=-2;
    }
   }
   for(int j=0;j<packs.Length;j++){
    Pack g=packs[j];if(g.asleep||!Diet(k,g.kind)||(p-g.home).sqrMagnitude>900)continue;
    for(int n=g.first;n<g.first+g.n;n++){
     if(!InWater(n))continue;
     V q=school[n].position,delta=q-p;float sq=delta.sqrMagnitude;
     if(sq>h.range*h.range)continue;
     float radius=(h.prey==n?2.7f:1.5f)+school[i].localScale.x*.67f;
     if(sq<radius*radius){
      float escape=Clamp01((radius-Sqrt(sq))*1.15f);
      V side=V.Cross(V.up,delta).normalized*Sign(Sin(phase[n]));
      repel[n]+=(delta.normalized+side*.58f+V.up*.27f*Sin(2*phase[n]))*escape;
      Evading++;
     }
     if(!choose||(q-home).sqrMagnitude>h.leash*h.leash)continue;
     float cost=sq*(1+claim[n]*2.8f)*(h.prey==n?.44f:1);
     if(k==11&&g.kind==5||k==10&&g.kind==6)cost*=.31f;
     if(cost<best){best=cost;pick=n;}
    }
   }
   if(choose){
    h.player=pick==-2;h.prey=pick<0?-1:pick;
    if(h.Busy)Decisions++;
   }
   if(h.prey>=0)claim[h.prey]++;
  }
 }
 void React(int i,V p,V drift,ref V velocity){
  Hunter h=brains[i];
  if(h!=null){
   int k=h.kind;V home=packs[h.pack].home;
   bool danger=Threat(k)&&Stage<Prey[k].MinStage;
   float gap=V.Distance(p,shark.position);
   if(!danger)h.player=false;
   if(danger&&Playing&&gap<Growth.WarningRange&&Clock>=retreat[i]&&gap<Danger){
    warningKind=k;Danger=gap;
   }
   if(h.prey>=0&&!InWater(h.prey))h.Stop();
   if(!Playing||Clock<retreat[i]||Clock<h.digest)h.Stop();
   if(h.Busy){
    V q=h.player?shark.position:school[h.prey].position;
    V delta=q-p;
    if((q-home).sqrMagnitude>h.leash*h.leash||delta.sqrMagnitude>h.range*h.range*1.4f)h.Stop();
    else{
     float length=school[i].localScale.x;
     float reach=.43f*length+(h.player?.34f+.52f*Body:.26f+.23f*school[h.prey].localScale.x);
     velocity=delta.normalized*(k==11?7.35f:k==10?6.48f:k==9?5.73f:k==5?5.2f:4.67f);
     if(delta.sqrMagnitude<reach*reach&&FloorAt((q+p)*.5f)<(q.y+p.y)*.5f&&V.Dot(school[i].forward,delta.normalized)>.36f&&repel[i].sqrMagnitude<.65f){
      if(h.player){
       Hurt(k);retreat[i]=Clock+4.1f;
      }else{
       int prey=h.prey;
       respawn[prey]=Clock+16+Noise(prey)*10;fins[prey].enabled=false;
       Meals[k]++;
       if(gap<18&&Clock>sightingEnd){
        sighting=Prey[k].Name+" 捕获了"+Prey[kinds[prey]].Name;
        sightingEnd=Clock+2.25f;
       }
      }
      h.digest=Clock+(k==5?14:k==6?8:11)+Noise(i)*4;
      h.Stop();
     }
    }
   }
   if(!h.Busy&&danger)velocity=Clock<retreat[i]?(p-shark.position).normalized*3.6f:drift;
  }
  if(repel[i].sqrMagnitude>.002f){
   float speed=IsShark(kinds[i])?5.42f:kinds[i]==5?5.85f:3.21f;
   velocity=V.Lerp(velocity,repel[i].normalized*speed,Clamp01(repel[i].magnitude));
  }
 }
}
}
