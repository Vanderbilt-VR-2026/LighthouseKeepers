using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.XR;
using LighthouseKeepers.Core;
using LighthouseKeepers.Gameplay.Interaction;
namespace LighthouseKeepers.WatchDemo
{
 public sealed class ObjectiveHud:MonoBehaviour
 {
  WatchDemoController watch;Transform head,wrist;CharacterController playerBody;HarborRadio radio;CanvasGroup group,objectiveGroup;RectTransform root,line,strike,tick,danger;TMP_Text dangerText;
  TMP_Text task,label,floor,subtitle,partner,speakerTag,recallTip;float tipUntil;RawImage subtitleBacking;Image dangerBacking;ObjectiveLineIcon icon;AudioSource cueSound;string caption="";float captionAt;int lastFloor=-99,lastTarget=-99,lastLocationStep=-99,lastLocationDetail=-99,typed=-1;Material material,fontMaterial;Texture2D backing,subtitleTexture;float built;bool wakePending,nagging;string note="";float noteUntil;
  ObjectiveInputIcon inputIcon;TMP_Text inputLabel;DirectorPresentation guidance;
  readonly ObjectiveRecallState recall=new();
  readonly ObjectiveTypewriter typewriter=new(),hintTypewriter=new();string typedHint;AudioSource typeSound;AudioClip typeClick;float nextTypeClick,priorityHintUntil;bool typingWasBlocked;
  int recallHints,kitReminders;float nextRecallHint,nextKitReminder;int index=int.MinValue,day,cue;float changed,until,completeUntil;bool buttons,glance,nearWalkie;string full="",pending;int nextIndex;

  public static string WatchGateCaption=>string.Format(PlayerStrings.Get("integrated.watchGate"),Mathf.CeilToInt(MasterPassTuning.Current?MasterPassTuning.Current.watchStartGraceSeconds:45));
  public static string WrenchDownCaption=>PlayerStrings.Get("integrated.wrenchDown");
  public static string NextJobCaption(string task,string floor)=>string.Format(PlayerStrings.Get("integrated.next"),task,floor);
  public static string TonightCaption(string task,string floor)=>string.Format(PlayerStrings.Get("integrated.tonight"),task,floor);
  public static bool PromptWrenchDown(bool repaired,bool held)=>repaired&&held;
  public static int StationFloor(string station)=>station==WatchState.PipeStation?1:station==WatchState.GeneratorStation?2:station=="BED"?3:4;
  public static int FloorAt(float y)=>y<3.4f?1:y<6.7f?2:y<10?3:4;
  public static int KeeperFloor(Vector3 feet)=>feet.z< -4.4f&&feet.y<3.3f?0:FloorAt(feet.y+1.3f);
  // Use the player's feet rather than their eye height so the instruction changes
  // near the landing, including for seated and differently sized players.
  public static int NavigationFloor(Vector3 feet)=>feet.z< -4.4f&&feet.y<2.9f?0:Mathf.Clamp(Mathf.FloorToInt((feet.y+.3f)/3.3f)+1,1,4);
  int HereFloor(){if(!playerBody&&head)playerBody=head.GetComponentInParent<CharacterController>();var feet=head.position-Vector3.up*1.5f;if(playerBody&&playerBody.enabled&&playerBody.gameObject.activeInHierarchy)feet.y=playerBody.bounds.min.y;return NavigationFloor(feet);}
  public static string SurvivalTravel(KeeperStep step,int target,int here)
  {
   if(target<0||target>4||target==here||step==KeeperStep.None||step==KeeperStep.Lost||step==KeeperStep.Complete||step==KeeperStep.ReadyShip)return "";
   string job=ObjectiveDirector.Job(step),key=step==KeeperStep.GrabWrench?"wrench":step==KeeperStep.ReadCode?"telegram":step==KeeperStep.GrabWalkie?"walkie":step==KeeperStep.HelpPartner?"partner":job==WatchState.PipeStation?"pipe":job==WatchState.GeneratorStation?"generator":job=="BREAKER"?"panel":job==WatchState.RadioStation?"radio":job==WatchState.BeaconStation||job=="SHIP"?"beacon":job=="BED"?"bed":"";
   if(key.Length==0)return "";string place=KeeperStrings.Get("survival.nav."+key);
   if(target==0)return string.Format(KeeperStrings.Get("survival.nav.house"),place);
   return string.Format(KeeperStrings.Get(here==0&&target==1?"survival.nav.level":target>here?"survival.nav.up":"survival.nav.down"),target,place);
  }
  public static string FloorDirection(int target,int here,string gap=" ")=>target==0?KeeperStrings.Get("floor.house"):string.Format(PlayerStrings.Get(target>here?"integrated.floorUp":target<here?"integrated.floorDown":"integrated.floorHere"),target);
  public static bool WalkieWithinReach(bool wasNear,float horizontalDistance)=>wasNear?horizontalDistance<=1.25f:horizontalDistance<.95f;
  public static string LocationLine(string where,int target,int here)=>string.IsNullOrEmpty(where)?"":target<0?where:where+" · "+FloorDirection(target,here);
  string FloorCaption(int value){int target=watch.State.Director!=null?watch.InstructionFloor((KeeperStep)value):StationFloor(value>=0?watch.State.Definition.tasks[value].stationId:"BED");return target<0?ObjectiveDirector.Location((KeeperStep)value):FloorDirection(target,watch.State.Survival?HereFloor():FloorAt(head.position.y));}
  void Place(){var q=ObjectiveHudSettings.Facing(head.rotation);root.SetPositionAndRotation(head.position+q*Vector3.forward*ObjectiveHudSettings.Distance,q);}
  void LateUpdate(){if(!root||!head||group.alpha<=0)return;var q=ObjectiveHudSettings.Facing(head.rotation);float blend=1-Mathf.Exp(-Time.unscaledDeltaTime*5);root.SetPositionAndRotation(Vector3.Lerp(root.position,head.position+q*Vector3.forward*ObjectiveHudSettings.Distance,blend),Quaternion.Slerp(root.rotation,q,blend));}
  void Reveal(float seconds,bool place=false){bool hidden=until<=Time.unscaledTime;until=Mathf.Max(until,Time.unscaledTime+seconds);if(hidden||place)Place();}
  void ShowNote(string text,float seconds,bool place=false){note=text;noteUntil=Time.unscaledTime+seconds;Reveal(seconds,place);}
  public static ObjectiveHud Create(WatchDemoController w,Transform head)
  {var s=AudioPassSettings.Current;if(!s||!s.objectiveHud)return null;var h=w.gameObject.AddComponent<ObjectiveHud>();h.watch=w;h.head=head;h.Build();return h;}
  static RectTransform Rect(Transform parent,string name,Vector2 p,Vector2 size)
  {var r=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();r.SetParent(parent,false);r.anchoredPosition=p;r.sizeDelta=size;return r;}
  TMP_Text Text(string name,Vector2 p,Vector2 size,int pixels,Color c)
  {var t=Rect(root,name,p,size).gameObject.AddComponent<TextMeshProUGUI>();t.font=Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");t.fontSharedMaterial=fontMaterial;t.fontSize=pixels;t.color=c;t.alignment=TextAlignmentOptions.MidlineLeft;t.raycastTarget=false;t.enableAutoSizing=false;t.textWrappingMode=TextWrappingModes.Normal;t.extraPadding=true;return t;}
  RectTransform Rule(string name,Vector2 p,Vector2 size)
  {var r=Rect(root,name,p,size);var image=r.gameObject.AddComponent<Image>();image.color=new Color(.74f,.58f,.3f,.8f);image.material=material;image.raycastTarget=false;return r;}
  void Build()
  {
   var go=new GameObject("Transient objective tracker",typeof(RectTransform),typeof(Canvas),typeof(CanvasGroup));root=go.GetComponent<RectTransform>();root.SetParent(transform,false);root.localScale=Vector3.one*.001f;root.sizeDelta=new Vector2(600,210);
   var canvas=go.GetComponent<Canvas>();canvas.renderMode=RenderMode.WorldSpace;canvas.worldCamera=head.GetComponent<Camera>();canvas.sortingOrder=1000;group=go.GetComponent<CanvasGroup>();group.blocksRaycasts=false;group.interactable=false;
   material=new Material(Resources.Load<Shader>("ObjectiveOverlay"));fontMaterial=new Material(Resources.Load<Material>("HarborSubtitleSdf"));
   backing=new Texture2D(64,32,TextureFormat.RGBA32,true);var data=new Color[64*32];var random=new System.Random(41);
   for(int y=0;y<32;y++)for(int x=0;x<64;x++){float edge=Mathf.Sin((y+.5f)/32*Mathf.PI)*Mathf.Sin((x+.5f)/64*Mathf.PI);data[y*64+x]=new Color(.012f,.018f,.023f,.82f*edge);}
   backing.SetPixels(data);backing.Apply();var bg=Rect(root,"Subtle gradient backing",Vector2.zero,root.sizeDelta).gameObject.AddComponent<RawImage>();bg.texture=backing;bg.material=material;bg.raycastTarget=false;
   line=Rule("Brass accent",new Vector2(-265,76),new Vector2(480,1.4f));line.pivot=new Vector2(0,.5f);
   label=Text(LighthouseKeepers.Core.PlayerStrings.Get("legacy.ObjectiveHud.1"),new Vector2(-5,53),new Vector2(510,25),20,new Color(.9f,.78f,.55f,.95f));label.text=KeeperStrings.Get("hud.recallHeader");
   icon=Rect(root,"Objective line icon",new Vector2(-240,10),new Vector2(40,42)).gameObject.AddComponent<ObjectiveLineIcon>();icon.color=new Color(.76f,.62f,.36f);icon.material=material;icon.raycastTarget=false;
   cueSound=new GameObject("Soft objective completion").AddComponent<AudioSource>();cueSound.transform.SetParent(transform,false);cueSound.playOnAwake=false;cueSound.volume=.08f;cueSound.clip=Resources.Load<AudioClip>("Hands/clunk");
   typeSound=new GameObject("Objective typewriter").AddComponent<AudioSource>();typeSound.transform.SetParent(transform,false);typeSound.playOnAwake=false;typeSound.spatialBlend=0;typeSound.volume=.16f;typeClick=MakeTypeClick();KeeperAudioMix.Route(typeSound,"SFX_World");
   task=Text("Objective task",new Vector2(-15,8),new Vector2(450,64),26,new Color(.93f,.91f,.83f));task.transform.localScale=new Vector3(.90f,1,1);task.overflowMode=TextOverflowModes.Ellipsis;task.maxVisibleLines=2;
   inputIcon=Rect(root,"Nearby controller button",new Vector2(274,8),new Vector2(34,42)).gameObject.AddComponent<ObjectiveInputIcon>();inputIcon.material=material;inputIcon.raycastTarget=false;
   inputLabel=Text("Exact input button",new Vector2(274,-23),new Vector2(68,18),14,new Color(.94f,.79f,.47f));inputLabel.alignment=TextAlignmentOptions.Center;
   floor=Text("Relative floor",new Vector2(10,-37),new Vector2(470,20),16,new Color(.76f,.7f,.56f));
   recallTip=Text("Recall tutorial",new Vector2(0,-60),new Vector2(560,26),20,new Color(.93f,.86f,.65f));
   partner=Text("Partner job",new Vector2(10,-60),new Vector2(470,20),14,new Color(.76f,.7f,.56f));
   subtitleBacking=Rect(root,"Subtitle soft backing",new Vector2(0,-126),new Vector2(850,145)).gameObject.AddComponent<RawImage>();subtitleBacking.color=new Color(.012f,.018f,.023f,.8f);subtitleBacking.material=material;subtitleBacking.raycastTarget=false;
   subtitleTexture=new Texture2D(64,32,TextureFormat.RGBA32,true);var shade=new Color[64*32];
   for(int y=0;y<32;y++)for(int x=0;x<64;x++){float edge=Mathf.Min(Mathf.Min(x,63-x)/5f,Mathf.Min(y,31-y)/4f);shade[y*64+x]=new Color(1,1,1,Mathf.SmoothStep(0,1,Mathf.Clamp01(edge)));}
   subtitleTexture.SetPixels(shade);subtitleTexture.Apply();subtitleBacking.texture=subtitleTexture;
   speakerTag=Text("Subtitle speaker",new Vector2(0,-78),new Vector2(800,25),16,new Color(.84f,.73f,.51f));
   subtitle=Text("Harbor subtitle",new Vector2(0,-137),new Vector2(800,84),24,Color.white);subtitle.overflowMode=TextOverflowModes.Page;subtitle.margin=new Vector4(0,0,0,0);subtitle.fontSharedMaterial=fontMaterial;speakerTag.fontSharedMaterial=fontMaterial;
   strike=Rule("Completed objective strike",new Vector2(15,10),new Vector2(460,1));tick=Rule("Completion tick stem",new Vector2(240,13),new Vector2(12,2));tick.localRotation=Quaternion.Euler(0,0,45);var up=Rule("Completion tick sweep",new Vector2(253,18),new Vector2(24,2));up.SetParent(tick,false);up.anchoredPosition=new Vector2(11,4);up.localRotation=Quaternion.Euler(0,0,90);
   foreach(var h in FindObjectsByType<HandRig>(FindObjectsInactive.Include,FindObjectsSortMode.None))if(h.Node==XRNode.LeftHand)wrist=h.transform.parent;
   dangerBacking=Rect(root,"Danger backing",new Vector2(0,-230),new Vector2(490,68)).gameObject.AddComponent<Image>();dangerBacking.color=new Color(.012f,.018f,.023f,.88f);dangerBacking.material=material;dangerBacking.raycastTarget=false;
   danger=Rule("Danger fill",new Vector2(-220,-216),new Vector2(440,8));danger.pivot=new Vector2(0,.5f);dangerText=Text("Danger cause",new Vector2(0,-242),new Vector2(440,32),22,new Color(.95f,.72f,.37f));
   var layer=Rect(root,"Objective content",Vector2.zero,root.sizeDelta);objectiveGroup=layer.gameObject.AddComponent<CanvasGroup>();
   foreach(var item in new Transform[]{bg.transform,line,label.transform,icon.transform,task.transform,floor.transform,inputIcon.transform,inputLabel.transform,partner.transform,recallTip.transform,strike,tick})item.SetParent(layer,false);
   built=Time.unscaledTime;Reveal(ObjectiveHudSettings.Duration,true);
  }
  public void Reveal()=>Reveal(ObjectiveHudSettings.Duration,true);
  public void RevealFor(float seconds)=>Reveal(seconds,true);
  public void ShowHint(string text,float seconds)=>ShowNote(text,seconds,true);
  public void ShowEquipmentHint(string text,float seconds){ShowNote(text,seconds,true);priorityHintUntil=noteUntil;}
  void ConfigureSubtitle(bool remembered)
  {
   int size=HarborSubtitleSettings.Large?34:28;
   subtitle.enableAutoSizing=remembered;subtitle.fontSizeMin=22;subtitle.fontSizeMax=size;
   subtitle.overflowMode=remembered?TextOverflowModes.Ellipsis:TextOverflowModes.Page;subtitle.maxVisibleLines=remembered?2:99999;
   subtitle.rectTransform.sizeDelta=new Vector2(800,size*2.6f);
  }
  public void RecallNow()
  {
   int current=watch.State.Director!=null?(int)watch.CurrentInstruction:watch.State.ObjectiveIndex;
   Reveal();changed=Time.unscaledTime-1;completeUntil=0;index=current;full=Title(current);typed=full.Length;task.text=full;line.localScale=Vector3.one;
   if(watch.State.Survival){typewriter.Begin(full);typewriter.RevealImmediately();task.maxVisibleCharacters=int.MaxValue;}
   objectiveGroup.alpha=1;group.alpha=watch.ObjectivePresentationBlocked?0:1;
   if(radio&&!string.IsNullOrEmpty(radio.LastCaption)){ConfigureSubtitle(true);subtitle.text=radio.LastCaption;subtitle.pageToDisplay=1;subtitle.maxVisibleCharacters=int.MaxValue;subtitle.ForceMeshUpdate();speakerTag.text=radio.LastSpeaker;subtitle.alpha=speakerTag.alpha=1;subtitleBacking.gameObject.SetActive(true);}
  }
  public void PreviewCompletion(){pending=full;nextIndex=index;completeUntil=Time.unscaledTime+1.2f;Reveal();}
  public static bool RecallTeachingDue(int night,int previous,int current)=>night>=1&&previous!=current&&PlayerPrefs.GetInt("LK.Objective.BUsed.v2",0)==0;
  public static bool IdleRecallReminderDue(float now,float next,float changed,bool blocked)=>!blocked&&float.IsFinite(now)&&float.IsFinite(next)&&float.IsFinite(changed)&&now>=next&&now-changed>=30;
  public static void AcknowledgeRecallButton(){if(PlayerPrefs.GetInt("LK.Objective.BUsed.v2",0)!=0)return;PlayerPrefs.SetInt("LK.Objective.BUsed.v2",1);PlayerPrefs.Save();}
  void Set(int value,string text){if(recallHints==0&&RecallTeachingDue(watch.State.Day,index,value)){recallHints++;tipUntil=Time.unscaledTime+5;}if(value==(int)KeeperStep.GrabWalkie&&index!=value){kitReminders=0;nextKitReminder=Time.unscaledTime+14;}nextRecallHint=Time.unscaledTime+60;index=value;full=text;changed=Time.unscaledTime;typed=-1;completeUntil=0;if(watch.State.Survival){typewriter.Begin(full);task.text=full;task.maxVisibleCharacters=typewriter.Visible;}else task.maxVisibleCharacters=int.MaxValue;Reveal();}
  static AudioClip MakeTypeClick()
  {
   const int rate=24000,count=1440;var samples=new float[count];var random=new System.Random(481);
   for(int i=0;i<count;i++){float t=(float)i/rate;float key=Mathf.Exp(-t*85);float release=t>.024f?Mathf.Exp(-(t-.024f)*120):0;float metal=Mathf.Sin(2*Mathf.PI*1850*t)*Mathf.Exp(-t*105);samples[i]=((float)(random.NextDouble()*2-1)*(.5f*key+.14f*release)+.22f*metal)*.7f;}
   var clip=AudioClip.Create("Soft mechanical typewriter key",count,1,rate,false);clip.SetData(samples,0);return clip;
  }
  void TypeClick(int before,int after)
  {if(after>before&&Time.unscaledTime>=nextTypeClick&&typeSound&&typeClick){typeSound.pitch=.96f+(after%5)*.02f;typeSound.PlayOneShot(typeClick);nextTypeClick=Time.unscaledTime+.065f;}}
  string ActionTitle(int value)=>value==(int)KeeperStep.CheckFuel&&watch.State.NeedsGeneratorIntroduction?KeeperStrings.Get("survival.guide.generator"):value==(int)KeeperStep.RadioCode&&watch.State.ScriptedPartner&&GetComponent<CrewCompanion>() is CrewCompanion helper&&!helper.CodeDelivered?KeeperStrings.Get("radio.askOwen"):watch.State.Director!=null?watch.State.Director.Instruction((KeeperStep)value):value== -2?KeeperStrings.Get("hud.complete"):value<0?KeeperStrings.Get("hud.rest"):watch.State.Definition.tasks[value].taskText;
  string Title(int value){
   if(watch.State.Scare.Active&&GetComponent<NightmareScene>() is NightmareScene scene)return scene.Instruction;
   var step=(KeeperStep)value;
   if(watch.State.Survival){
    if(step==KeeperStep.GrabWalkie&&HereFloor()==0&&GetComponent<ArrivalEquipment>() is ArrivalEquipment kit&&kit.Target){var delta=kit.Target.position-head.position;delta.y=0;nearWalkie=WalkieWithinReach(nearWalkie,delta.magnitude);return KeeperStrings.Get(nearWalkie?"survival.kit.grip":"survival.kit.walk");}
    var partnerStep=watch.PartnerInstruction;var travelStep=step==KeeperStep.HelpPartner&&partnerStep!=KeeperStep.None?partnerStep:step;
    int target=watch.InstructionFloor(travelStep);string travel=SurvivalTravel(travelStep,target,HereFloor());if(travel.Length>0)return travel;
    if(step==KeeperStep.CheckFuel&&watch.State.NeedsGeneratorIntroduction){if(!watch.NearGeneratorLesson(head.position))return KeeperStrings.Get("survival.guide.visitGenerator");return KeeperStrings.Get(watch.State.HumanKeeperCount>1?"survival.guide.generatorCrew":"survival.guide.generator");}
    if(step==KeeperStep.HelpPartner){string job=ObjectiveDirector.Job(partnerStep),key=job==WatchState.GeneratorStation?"generator":job==WatchState.PipeStation?"pipe":job==WatchState.RadioStation?"radio":job==WatchState.BeaconStation||job=="SHIP"?"beacon":"";if(key.Length>0)return KeeperStrings.Get("survival.partner."+key);}
   }
   if(!watch.State.Survival&&ObjectiveDirector.Job(step)==WatchState.RadioStation&&step!=KeeperStep.ReadCode&&ObjectiveHud.FloorAt(head.position.y)!=4)return KeeperStrings.Get("radio.goF4");return ActionTitle(value);
  }
  void Update()
  {
   var s=watch.State;if(s==null)return;if(!radio)radio=FindAnyObjectByType<HarborRadio>();
   int current=s.Director!=null?(int)watch.CurrentInstruction:s.ObjectiveIndex;
   bool learningWalkie=s.Survival&&(KeeperStep)current==KeeperStep.GrabWalkie;
   partner.text=!learningWalkie&&s.Director!=null&&watch.PartnerInstruction!=KeeperStep.None?string.Format(KeeperStrings.Get("partner"),KeeperStrings.Get("job."+ObjectiveDirector.Job(watch.PartnerInstruction))):"";
   if(day!=s.Day){wakePending=day!=0;day=s.Day;Set(current,Title(current));}
   else if(current!=index&&completeUntil<=0)
   {
    if(s.Director!=null&&ObjectiveDirector.Job((KeeperStep)index)==ObjectiveDirector.Job((KeeperStep)current)||s.Director==null&&index>=0&&index<s.Definition.tasks.Length&&s.IsDone(s.Definition.tasks[index].stationId)){pending=Title(current);nextIndex=current;completeUntil=Time.unscaledTime+1.2f;if(cueSound.clip)cueSound.Play();Reveal();}
    else Set(current,Title(current));
   }
   if(s.Director!=null&&current==index&&Title(current)!=full&&completeUntil<=0)Set(current,Title(current));
   if(completeUntil>0&&Time.unscaledTime>=completeUntil)Set(nextIndex,pending??Title(current));
   if(s.Survival&&(KeeperStep)current==KeeperStep.GrabWalkie&&kitReminders<2&&!watch.ObjectivePresentationBlocked&&Time.unscaledTime>=nextKitReminder){kitReminders++;nextKitReminder=Time.unscaledTime+14;RevealFor(5);}
   bool nag=!s.Failed&&PromptWrenchDown(s.Repaired,watch.LocalWrenchHeld);
   if(nag&&!nagging&&!radio)ShowNote(WrenchDownCaption,7);nagging=nag;
   if(wakePending&&!watch.Sleeping&&!watch.ObjectivePresentationBlocked){wakePending=false;if(!radio||HarborRadio.TonightCue(s)==0)ShowNote(TonightCaption(Title(current),FloorCaption(current)),5,true);else Reveal(5,true);}
   if(Time.unscaledTime-built<.5f)Place();
   InputDevices.GetDeviceAtXRNode(XRNode.RightHand).TryGetFeatureValue(CommonUsages.secondaryButton,out bool b);
   int recallPress=recall.Input(b,Time.unscaledTime);
   if(recallPress>0){AcknowledgeRecallButton();tipUntil=0;nextRecallHint=Time.unscaledTime+90;RecallNow();if(recallPress==2&&radio)radio.ReplayLastLocally();}
   bool recalling=recall.Visible(Time.unscaledTime);
   if(recalling){until=Mathf.Max(until,recall.Until);changed=Time.unscaledTime-1;}
   if(IdleRecallReminderDue(Time.unscaledTime,nextRecallHint,changed,watch.Sleeping||s.Failed||watch.ObjectivePresentationBlocked)){tipUntil=Time.unscaledTime+5;nextRecallHint=Time.unscaledTime+90;RevealFor(5);}
   recallTip.text=Time.unscaledTime<tipUntil?KeeperStrings.Get("hud.recallTeach"):"";partner.gameObject.SetActive(Time.unscaledTime>=tipUntil);
   bool done=completeUntil>0;strike.gameObject.SetActive(done);tick.gameObject.SetActive(done);
   if(done){task.text=full;task.maxVisibleCharacters=int.MaxValue;task.color=new Color(.9f,.75f,.4f);}
   else if(s.Survival){
    bool blocked=watch.ObjectivePresentationBlocked;
    if(typingWasBlocked&&!blocked&&typewriter.Revealing)Reveal(ObjectiveHudSettings.Duration,true);
    typingWasBlocked=blocked;int before=typewriter.Visible;
    int n=typewriter.Advance(Time.unscaledDeltaTime,!blocked&&Time.unscaledTime<until);
    if(typed!=n){typed=n;task.text=full;task.maxVisibleCharacters=n;}
    TypeClick(before,n);
    task.color=new Color(.93f,.91f,.83f);
   }else{task.maxVisibleCharacters=int.MaxValue;int n=Mathf.Min(full.Length,Mathf.CeilToInt(full.Length*Mathf.Clamp01((Time.unscaledTime-changed)/.4f)));if(typed!=n){typed=n;task.text=full.Substring(0,n);}task.color=new Color(.93f,.91f,.83f);}
   line.localScale=new Vector3(Mathf.Clamp01((Time.unscaledTime-changed)/.4f),1,1);
   string station=s.Director!=null?ObjectiveDirector.Job((KeeperStep)index):index>=0&&index<s.Definition.tasks.Length?s.Definition.tasks[index].stationId:"BED";
   var locationStep=s.Survival&&(KeeperStep)index==KeeperStep.HelpPartner&&watch.PartnerInstruction!=KeeperStep.None?watch.PartnerInstruction:(KeeperStep)index;
   int target=s.Director!=null?watch.InstructionFloor(locationStep):station==WatchState.PipeStation?1:station==WatchState.GeneratorStation?2:station=="BED"?3:4;
   int here=s.Survival?HereFloor():FloorAt(head.position.y);
   if(lastFloor!=here||lastTarget!=target||lastLocationStep!=index||lastLocationDetail!=(int)locationStep){
    lastFloor=here;lastTarget=target;lastLocationStep=index;lastLocationDetail=(int)locationStep;
    if(s.Director!=null){var where=ObjectiveDirector.Location(locationStep);floor.text=LocationLine(where,target,here);}
    else floor.text=FloorDirection(target,here);
   }
   if(!guidance)guidance=GetComponent<DirectorPresentation>();
   string button=s.Director!=null?ObjectiveDirector.Button((KeeperStep)index):"";
   bool near=guidance&&!string.IsNullOrEmpty(button)&&Vector3.Distance(head.position,guidance.HintPosition((KeeperStep)index))<2.2f;
   inputIcon.gameObject.SetActive(near);inputLabel.gameObject.SetActive(near);
   if(near){inputIcon.Set(button=="TRIGGER");inputLabel.text=KeeperStrings.Get("input."+button);}

   if(s.Scare.Active&&GetComponent<NightmareScene>() is NightmareScene sceneInfo){floor.text=sceneInfo.Location;partner.text="";inputIcon.gameObject.SetActive(false);inputLabel.gameObject.SetActive(false);}
   label.text=string.Format(KeeperStrings.Get("hud.dutyRecall"),KeeperStrings.Get("duty."+watch.CurrentDuty));
   icon.Set(station);
   var nightmare=GetComponent<NightmareScene>();bool nightmareLine=s.Scare.Active&&nightmare;
   var lesson=watch.GetComponent<PossessionLesson>();bool sceneLine=s.Recovery.LessonActive&&lesson;
   var auth=watch.GetComponent<RadioAuthentication>();bool authLine=!sceneLine&&auth&&auth.Visible;
   var helper=watch.GetComponent<CrewCompanion>();bool helperLine=!sceneLine&&helper&&helper.Active&&helper.ReportActive&&(!s.Survival||(KeeperStep)current!=KeeperStep.GrabWalkie);
   bool showVoice=!nightmareLine&&!helperLine&&!sceneLine&&!authLine&&radio&&(HarborSubtitleSettings.Enabled||radio.CaptionsOnly)&&radio.SubtitleAlpha>0;
   bool remembered=recalling&&radio&&!string.IsNullOrEmpty(radio.LastCaption);
   string words=remembered?radio.LastCaption:showVoice?radio.Subtitle:"";
   bool helperCode=helperLine&&helper.CodeDelivered&&!string.IsNullOrEmpty(helper.LearnedCode)&&helper.ReportLine.Contains(helper.LearnedCode);
   bool equipmentHint=s.Survival&&!helperCode&&!authLine&&Time.unscaledTime<priorityHintUntil&&Time.unscaledTime<noteUntil;
   string display=nightmareLine?nightmare.Caption:s.BriefingHeld?KeeperStrings.Get("briefing.waiting"):sceneLine?lesson.Caption:equipmentHint?note:helperLine?helper.ReportLine:authLine?auth.Caption:remembered||showVoice?words:Time.unscaledTime<noteUntil?note:s.WatchStartHeld&&!radio?WatchGateCaption:"";
   int size=HarborSubtitleSettings.Large?34:28;
   bool codeCard=helper&&helper.CodeDelivered&&!string.IsNullOrEmpty(helper.LearnedCode)&&display.Contains(helper.LearnedCode);
   ConfigureSubtitle(remembered||codeCard);
   if(codeCard){subtitle.enableAutoSizing=true;subtitle.fontSizeMin=22;subtitle.fontSizeMax=size;subtitle.overflowMode=TextOverflowModes.Overflow;subtitle.maxVisibleLines=2;}
   if(subtitle.text!=display||(!remembered&&subtitle.fontSize!=size)){subtitle.text=display;subtitle.fontSize=size;subtitle.rectTransform.sizeDelta=new Vector2(800,size*2.6f);subtitle.maxVisibleCharacters=int.MaxValue;subtitle.ForceMeshUpdate();}
   int visible=nightmareLine||sceneLine||helperLine||authLine?display.Length:remembered?display.Length:showVoice?radio.SubtitleCharacters:display.Length;
   // Short unvoiced hints also type once. Partner codes, spoken subtitles and
   // danger/recall text remain immediately readable and retain their timing.
   bool typeHint=s.Survival&&!remembered&&!showVoice&&!codeCard&&!s.BriefingHeld&&display.Length>0&&(helperLine||!nightmareLine&&!sceneLine&&!authLine&&Time.unscaledTime<noteUntil);
   if(typeHint){if(typedHint!=display){typedHint=display;hintTypewriter.Begin(display);}int before=hintTypewriter.Visible;visible=hintTypewriter.Advance(Time.unscaledDeltaTime,!watch.ObjectivePresentationBlocked);TypeClick(before,visible);}
   else typedHint=null;
   int page=1;
   // Paginate long recordings into two readable lines rather than shrinking or clipping text.
   var info=subtitle.textInfo;
   for(int i=0;i<info.characterCount&&info.characterInfo[i].index<visible;i++)page=info.characterInfo[i].pageNumber+1;
   if(showVoice&&radio.CaptionsOnly&&!remembered)page=radio.SubtitlePage(info.pageCount);
   if(authLine&&!helperLine)page=Mathf.Clamp(1+Mathf.FloorToInt(s.Authenticity.Age/6),1,Mathf.Max(1,info.pageCount));
   subtitle.pageToDisplay=remembered||codeCard?1:page;subtitle.maxVisibleCharacters=visible;
   float alpha=remembered?Mathf.Clamp01((recall.Until-Time.unscaledTime)/.8f):showVoice?radio.SubtitleAlpha:1;
   bool urgent=showVoice&&radio.DangerSubtitle;
   subtitle.color=urgent?new Color(1,.78f,.42f,alpha):new Color(.98f,.98f,.94f,alpha);
   speakerTag.text=nightmareLine?nightmare.Speaker:sceneLine?lesson.Speaker:equipmentHint?"":helperLine?KeeperStrings.Get(s.Survival?"companion.partnerLabel":"companion.name"):authLine?auth.Speaker:remembered?radio.LastSpeaker:showVoice?KeeperStrings.Get(urgent?"subtitle.dangerSpeaker":"subtitle.speaker"):"";speakerTag.alpha=alpha;
   subtitleBacking.gameObject.SetActive(display.Length>0);subtitleBacking.color=new Color(.012f,.018f,.023f,.8f*alpha);

   float dangerLevel=s.Survival?s.WaterDanger:s.Danger;
   bool unsafeNow=s.PressureEnabled&&!s.Failed&&(s.Survival||!s.Complete)&&dangerLevel>=.5f;
   dangerBacking.gameObject.SetActive(unsafeNow);danger.gameObject.SetActive(unsafeNow);dangerText.gameObject.SetActive(unsafeNow);if(unsafeNow){danger.localScale=new Vector3(dangerLevel,1,1);dangerText.text=KeeperStrings.Get(s.Survival?"danger.water":s.DangerKey);}
   objectiveGroup.alpha=Mathf.Clamp01((until-Time.unscaledTime)/.8f);group.alpha=watch.ObjectivePresentationBlocked?0:Mathf.Max(Mathf.Max(objectiveGroup.alpha,display.Length>0?alpha:0),unsafeNow?1:0);
   var device=InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);device.TryGetFeatureValue(CommonUsages.primaryButton,out bool x);device.TryGetFeatureValue(CommonUsages.secondaryButton,out bool y);bool pressed=y;if(pressed&&!buttons){Reveal();if(s.PressureEnabled&&radio)radio.RequestReplay();}buttons=pressed;
   bool looking=wrist&&Vector3.Distance(head.position,wrist.position)<1.1f&&Vector3.Dot(head.forward,(wrist.position-head.position).normalized)>.94f;if(looking&&!glance)Reveal();glance=looking;
   // Presentation follows lazily; gameplay and tracked transforms remain untouched.
  }
  void OnDestroy(){if(material)Destroy(material);if(fontMaterial)Destroy(fontMaterial);if(backing)Destroy(backing);if(subtitleTexture)Destroy(subtitleTexture);if(typeClick)Destroy(typeClick);}
 }
}
