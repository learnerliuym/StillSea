using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
namespace StillSea{
public partial class PelagicDive{
 public Transform orca;
 public AudioClip calls,surge;
 public AudioSource callVoice,passVoice,schoolVoice;
 public float EncounterTime{get;private set;}=-1;
 public int Scared{get;private set;}
 public int Taken{get;private set;}
 public float WhaleGap{get;private set;}
 public float passAt=-1,scatterAt=-1;
 float again,pressure,arrival;
 bool frozen;
 V inlet,approach,crossing,quarry;
 AudioSource Sound(AudioClip clip){
  var src=orca.gameObject.AddComponent<AudioSource>();
  src.playOnAwake=false;src.clip=clip;src.volume=0;src.spatialBlend=0;return src;
 }
 void InitEcho(){
  callVoice=Sound(calls);passVoice=Sound(surge);schoolVoice=Sound(shoal.clip);
  schoolVoice.pitch=.77f;
 }
 void ResetEcho(){
  callVoice.Stop();passVoice.Stop();schoolVoice.Stop();orca.gameObject.SetActive(false);
  WhaleGap=200;again=pressure=0;EncounterTime=passAt=scatterAt=-1;Taken=Scared=0;frozen=false;
 }
 void EchoMenu(bool freeze){
  callVoice.mute=passVoice.mute=schoolVoice.mute=muted;
  if(frozen==freeze)return;
  frozen=freeze;
  void Hold(AudioSource src){if(freeze)src.Pause();else src.UnPause();}
  Hold(callVoice);Hold(passVoice);Hold(schoolVoice);
 }
 void BeginEcho(V player){
  EncounterTime=0;passAt=scatterAt=-1;Taken=0;
  orca.gameObject.SetActive(true);
  V target=new V(-40,-6,128);
  approach=Vector3.ProjectOnPlane(target-player,V.up).normalized;
  if(approach.sqrMagnitude<.1f)approach=Quaternion.Euler(0,yaw,0)*V.forward;
  crossing=V.Cross(V.up,approach);
  if(V.Dot(crossing,V.right)<0)crossing=-crossing;
  if(target.x+crossing.x*35>0)crossing=-crossing;
  quarry=target+V.up*.56f-approach*1.26f;
  inlet=quarry+crossing*32+approach*13+V.up*1.7f;
  arrival=Clamp(V.Distance(player,target)/Max(3.5f,speed),4.65f,7.4f);
  callVoice.pitch=.82f+.045f*Sin(Clock*.9f);
  callVoice.Play();
 }
 void EchoStep(float dt){
  V player=shark.position;
  float gap=V.Distance(player,Sites[2]);
  if(EncounterTime<0&&Playing&&Clock>=again&&gap<31)BeginEcho(player);
  Scared=0;
  if(EncounterTime<0){pressure=MoveTowards(pressure,0,dt*.42f);return;}
  EncounterTime+=dt;
  float t=EncounterTime;
  // Track the feeding ground, then commit to a single pass. No homing on the player.
  if(passAt<0&&t<arrival-1){
   float closing=Max(0,V.Dot(shark.forward,approach)*speed);
   float eta=gap/Max(3.65f,closing);
   arrival=MoveTowards(arrival,Clamp(t+eta-.25f,4.2f,8.2f),dt*.7f);
  }
  float u=t/arrival;
  float k=(t-arrival)*6.7f;
  V pos=quarry+crossing*(-k)+approach*(-.21f*k+.022f*k*k);
  if(u<1)pos=V.Lerp(inlet,quarry,u)+approach*(2.3f*Sin(u*PI));
  pos.y+=.24f*Cos(t*2.05f)+.12f*Max(0,k);
  V heading=u<1?(quarry-inlet+approach*(7.22f*Cos(u*PI))).normalized:(-crossing+approach*(-.21f+.044f*k)).normalized;
  pos.y=Clamp(Max(pos.y,Max(FloorAt(pos),FloorAt(pos+heading*3.5f))+1.38f),-30,3.6f);
  // Keep a little vertical clearance over the player at the crossing.
  float clearance=1-SmoothStep(0,1,(Vector3.ProjectOnPlane(pos-player,V.up).magnitude-1.3f)/4.1f);
  pos.y=Lerp(pos.y,Max(pos.y,Min(3.6f,player.y+2.25f)),clearance*(1-SmoothStep(0,1,(player.y-pos.y)/3)));
  var rot=Quaternion.LookRotation(heading)*Quaternion.Euler(3*Sin(t*2),0,-14*Exp(-.16f*k*k)*Sign(V.Dot(crossing,V.right))+3*Cos(t*1.6f));
  orca.SetPositionAndRotation(pos,rot);
  WhaleGap=V.Distance(pos,player);
  float near=1-SmoothStep(0,1,(WhaleGap-4)/30);
  float pan=Clamp(V.Dot(eye.transform.right,(pos-eye.transform.position).normalized),-.94f,.94f);
  pressure=MoveTowards(pressure,Max(near,.6f*SmoothStep(0,1,t)*(1-SmoothStep(0,1,k/15))),dt*1.5f);
  callVoice.panStereo=pan*.84f;callVoice.volume=volume*(.34f+.26f*near);
  if(passAt<0&&t>=arrival-3.5f){passVoice.Play();passAt=t;}
  passVoice.panStereo=pan*.8f;passVoice.volume=volume*(.085f+.82f*near);
  schoolVoice.panStereo=Clamp(V.Dot(eye.transform.right,(quarry-eye.transform.position).normalized),-.86f,.86f);
  schoolVoice.volume=volume*(.15f+.51f*(1-SmoothStep(0,1,gap/25)));
  if(t>arrival+7.8f){
   ResetEcho();again=Clock+37;
  }
 }

 bool OrcaFeeds(int i,V position){
  if(EncounterTime<0||Taken>=3||Threat(kinds[i])||kinds[i]==5)return false;
  V mouth=orca.position+orca.forward*3.06f;
  if((mouth-position).sqrMagnitude>1.4f)return false;
  Taken++;respawn[i]=Clock+18;fins[i].enabled=false;
  return true;
 }
 void FleeOrca(int i,V q,ref V want){
  if(EncounterTime<0)return;
  V mouth=orca.position+orca.forward*2.72f;
  V diff=q-mouth;
  float d=diff.magnitude;
  if(d>10.5f)return;
  float a=phase[i];
  float flight=1-SmoothStep(0,1,(d-2.2f)/(6.6f+1.45f*Sin(a)));
  if(i%5==1)flight*=.16f;
  if(flight<.015f)return;
  Scared++;
  if(scatterAt<0&&Scared>4&&V.Distance(q,quarry)<8){
   schoolVoice.Play();scatterAt=EncounterTime;
  }
  V lateral=orca.right*Sign(V.Dot(diff,orca.right)+1.6f*Sin(a*2));
  V direction=diff.normalized*.76f+lateral*.94f+V.up*(.73f*Cos(3*a));
  want=V.Lerp(want,direction.normalized*(4.63f+Sin(a)),flight);
  if(Threat(kinds[i]))retreat[i]=Clock+1.6f;
 }
}
}
