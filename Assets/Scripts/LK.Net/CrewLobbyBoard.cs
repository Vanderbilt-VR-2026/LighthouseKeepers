using System.Linq;
using LighthouseKeepers.Lobby;
using LighthouseKeepers.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace LighthouseKeepers.Net
{
    // One entry flow around the existing transport, offline launch, alphanumeric keypad and rejoin.
    public sealed class CrewLobbyBoard : MonoBehaviour
    {
        [SerializeField] CrewLobbyTransport transport;
        LobbyScreen screen;LobbyManager manager;
        enum Page {Main,Choice,Host,Join,Settings}
        Page page;GameObject[] pages=new GameObject[5];GameObject keypad;TMP_InputField codeInput;
        TMP_Text codeLabel,roster,joinStatus,hostStatus,modeLabel;Button start,join;float nextRefresh;
        GameObject joinDuties;
        sealed class DutyCard { public Button button; public CrewDuty duty; public TMP_Text owner; public Image stripe, badge; }
        readonly System.Collections.Generic.List<DutyCard> dutyButtons=new();
        static readonly Color Ink=new(.065f,.115f,.14f), Foam=new(.93f,.91f,.82f), Brass=new(.86f,.66f,.35f), Mist=new(.66f,.76f,.77f);
        static string S(string key)=>PlayerStrings.Get("lobby."+key);
        void Start()
        {
            screen=GetComponent<LobbyScreen>();manager=GetComponent<LobbyManager>();
            if(!screen||!screen.BoardCanvas||!transport){enabled=false;return;}
            var root=screen.BoardCanvas.transform;screen.ExternalFlow=true;
            foreach(Transform child in root)child.gameObject.SetActive(false);
            Label(root,"Station identity",new Vector2(0,415),new Vector2(1150,35),19).text="KETTLE ROCK LIGHT  /  CREW STATION";
            var title=Label(root,"CrewFlowTitle",new Vector2(0,345),new Vector2(1150,88),60);title.text="LIGHTHOUSE KEEPERS";title.fontStyle=FontStyles.Bold;title.characterSpacing=1.5f;
            Rule(root,"Header rule",new Vector2(0,279),new Vector2(1090,2),Brass);
            Rule(root,"Footer rule",new Vector2(0,-412),new Vector2(1090,1),new Color(.30f,.38f,.38f));
            Label(root,"NetworkVersion",new Vector2(0,-443),new Vector2(1150,35),17).text="CREW BUILD  /  "+CrewNetworkVersion.Matchmaking;
            for(int i=0;i<pages.Length;i++)pages[i]=Rect("Flow"+(Page)i,root,Vector2.zero,new Vector2(1160,650)).gameObject;
            var chart=Rect("Station chart engraving",pages[0].transform,new Vector2(-345,30),new Vector2(330,370)).gameObject.AddComponent<CrewLobbyArt>();chart.Drawing=CrewLobbyArt.Symbol.Chart;chart.color=Brass;chart.raycastTarget=false;
            var intro=Label(pages[0].transform,"Survival introduction",new Vector2(195,149),new Vector2(590,130),44);
            intro.alignment=TextAlignmentOptions.MidlineLeft;intro.fontStyle=FontStyles.Bold;intro.text="Keep the light.\nBring them home.";
            var pitch=Label(pages[0].transform,"Watch invitation",new Vector2(195,29),new Vector2(590,80),25);pitch.alignment=TextAlignmentOptions.MidlineLeft;pitch.color=Mist;pitch.text="A rising sea. A working lighthouse.\nOne watch, shared together.";
            Key(pages[0].transform,"Play",new Vector2(195,-81),new Vector2(590,86),()=>{WatchModeSelection.Selected=KeeperGameMode.Survival;Show(Page.Choice);});Text("Play","PLAY");
            Label(pages[0].transform,"Crew options hint",new Vector2(195,-151),new Vector2(610,36),20).text="Online with a friend · or solo with Owen";
            Key(pages[0].transform,"Settings",new Vector2(-165,-258),new Vector2(300,64),()=>Show(Page.Settings));Text("Settings",S("settings"));
            Key(pages[0].transform,"Quit",new Vector2(165,-258),new Vector2(300,64),Application.Quit);Text("Quit",S("quit"));
            Label(pages[0].transform,"Shared watch promise",new Vector2(0,-355),new Vector2(1080,40),21).text="REPAIR TOGETHER     /     RELAY THE CODE     /     GUIDE THE SHIPS";
            modeLabel=Label(pages[1].transform,"Selected mode",new Vector2(0,215),new Vector2(1000,50),28);
            Key(pages[1].transform,"HostPlay",new Vector2(0,90),new Vector2(650,100),()=>{Show(Page.Host);manager.Host();Refresh();});Text("HostPlay",S("host"));
            Label(pages[1].transform,"Host explanation",new Vector2(0,9),new Vector2(1000,35),21).text="Invite your friend with a crew code, or bring Owen.";
            Key(pages[1].transform,"JoinChoice",new Vector2(0,-116),new Vector2(650,90),()=>Show(Page.Join));Text("JoinChoice",S("join"));
            Label(pages[1].transform,"Join explanation",new Vector2(0,-190),new Vector2(1000,35),21).text="Have a code? Take the other post in your friend’s crew.";
            codeLabel=Label(pages[2].transform,"CrewCode",new Vector2(0,231),new Vector2(1100,48),30);
            roster=Label(pages[2].transform,"JoinedKeepers",new Vector2(0,185),new Vector2(1000,32),20);roster.textWrappingMode=TextWrappingModes.Normal;
            hostStatus=Label(pages[2].transform,"HostStatus",new Vector2(0,-193),new Vector2(1090,52),21);hostStatus.textWrappingMode=TextWrappingModes.Normal;
            Key(pages[2].transform,"StartCrew",new Vector2(0,-265),new Vector2(580,72),()=>transport.StartOrOffline());start=Find("StartCrew");Text("StartCrew",S("start"));
            BuildDuties(pages[2].transform,"HostDuty");
            codeInput=CreateInput(pages[3].transform);
            joinStatus=Label(pages[3].transform,"JoinStatus",new Vector2(0,232),new Vector2(1100,55),23);joinStatus.textWrappingMode=TextWrappingModes.Normal;
            BuildKeypad(pages[3].transform);
            joinDuties=BuildDuties(pages[3].transform,"GuestDuty");
            Key(pages[3].transform,"JoinCrewCode",new Vector2(0,-265),new Vector2(580,64),()=>{manager.Join(codeInput.text);Refresh();});join=Find("JoinCrewCode");Text("JoinCrewCode",S("join"));
            Label(pages[4].transform,"Settings heading",new Vector2(0,211),new Vector2(1000,50),32).text="STATION SETTINGS";
            Label(pages[4].transform,"Settings explanation",new Vector2(0,141),new Vector2(1000,45),23).text="Set the board at a comfortable reading height.";
            Key(pages[4].transform,"LowerBoard",new Vector2(0,20),new Vector2(650,85),()=>screen.SetLowered(!screen.IsLowered));Text("LowerBoard",S("height"));
            Key(pages[4].transform,"WartimePreview",new Vector2(0,-80),new Vector2(850,65),()=>{WartimeTuning.TogglePreview();Text("WartimePreview",WartimeTuning.Current.Selected?"WARTIME OPENING: ON":"WARTIME OPENING: OFF");});Text("WartimePreview",WartimeTuning.Current.Selected?"WARTIME OPENING: ON":"WARTIME OPENING: OFF");
            Key(pages[4].transform,"CampaignWip",new Vector2(0,-170),new Vector2(850,75),()=>{WatchModeSelection.Selected=KeeperGameMode.Campaign;Show(Page.Choice);});Text("CampaignWip",S("Campaign"));
            Key(root,"FlowBack",new Vector2(0,-377),new Vector2(300,48),()=>{if(page==Page.Host||page==Page.Join)transport.LeaveGame();Show(page==Page.Main||page==Page.Choice||page==Page.Settings?Page.Main:Page.Choice);});Text("FlowBack",S("back"));
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            for(int day=2;day<=3;day++){int selected=day;Key(pages[4].transform,"DevStartDay"+day,new Vector2(day==2?-200:200,-259),new Vector2(375,40),()=>{LighthouseKeepers.StormWatch.WatchDayLaunch.RequestedDay=selected;});Text("DevStartDay"+day,"DEV: SELECT NIGHT "+day);}
#endif
            Show(Page.Main);
        }
        TMP_InputField CreateInput(Transform parent)
        {
            var r=Rect("CrewCodeInput",parent,new Vector2(0,170),new Vector2(600,66));r.gameObject.AddComponent<Image>().color=new Color(.11f,.19f,.19f);
            var t=Label(r,"CodeText",Vector2.zero,new Vector2(560,66),34);var hint=Label(r,"CodeHint",Vector2.zero,new Vector2(560,66),25);hint.text=S("codeHint");
            var input=r.gameObject.AddComponent<TMP_InputField>();input.textViewport=r;input.textComponent=t;input.placeholder=hint;input.characterLimit=6;input.contentType=TMP_InputField.ContentType.Alphanumeric;input.shouldHideSoftKeyboard=true;input.shouldHideMobileInput=true;
            input.onSelect.AddListener(_=>{if(keypad&&!transport.IsOnline)keypad.SetActive(true);});input.onValueChanged.AddListener(_=>Refresh());return input;
        }
        Button Find(string name)=>screen.BoardCanvas.GetComponentsInChildren<Button>(true).First(b=>b.name==name);
        void Text(string name,string value){var b=Find(name);var text=b.GetComponentInChildren<TMP_Text>();text.text=value;text.fontSize=name.StartsWith("Dev")?18:name=="Play"?40:name=="CampaignWip"?24:30;if(name=="Play"||name=="StartCrew"){b.GetComponent<Image>().color=new Color(.82f,.62f,.32f);text.color=new Color(.06f,.07f,.07f);}}
        void Show(Page value){page=value;for(int i=0;i<pages.Length;i++)pages[i].SetActive(i==(int)page);Find("FlowBack").gameObject.SetActive(page!=Page.Main);if(keypad)keypad.SetActive(page==Page.Join&&!transport.IsOnline);Refresh();}
        void Update(){if(transport.IsOnline&&(page==Page.Main||page==Page.Choice))Show(transport.IsHost?Page.Host:Page.Join);if(Time.unscaledTime>=nextRefresh){nextRefresh=Time.unscaledTime+.15f;Refresh();}}
        void Refresh()
        {
            if(!codeLabel)return;modeLabel.text=S(WatchModeSelection.Selected.ToString());
            codeLabel.text=transport.IsOnline?S("code")+"  "+transport.SessionName:transport.IsBusy?S("connecting"):S("offline");
            roster.text=transport.Players.Count>1?"TWO KEEPERS CONNECTED  ·  Choose your posts below":"YOUR WATCH  ·  Invite a friend, or Owen takes the other post";hostStatus.text=transport.IsOnline?S("startHint"):transport.IsBusy?S("cancelHint"):S("offline");
            var local=transport.Players.FirstOrDefault(p=>p.Id==transport.LocalPlayerId);
            if(transport.IsOnline)hostStatus.text=local!=null&&local.RequestedDuty!=CrewDuty.None?S("dutyPending"):S("dutyHint");
            foreach(var card in dutyButtons){
                var owner=transport.Players.FirstOrDefault(p=>p.Duty==card.duty);
                bool offered=local!=null&&transport.Players.Any(p=>p.Id!=local.Id&&p.RequestedDuty==local.Duty)&&card.duty!=local.Duty;
                bool selected=transport.LocalDuty==card.duty;
                string status=offered?"ACCEPT PARTNER’S SWAP":selected?"YOUR POST  ·  SELECTED":owner!=null?"PARTNER’S POST  ·  REQUEST SWAP":"CHOOSE THIS POST";
                if(local!=null&&local.RequestedDuty==card.duty)status="SWAP REQUESTED  ·  WAITING";
                card.owner.text=status;card.owner.color=selected?Ink:Foam;
                card.badge.color=selected?Brass:new Color(.12f,.21f,.24f);
                card.stripe.color=selected?Brass:new Color(.24f,.34f,.37f);
                card.button.GetComponent<Image>().color=selected?new Color(.15f,.22f,.25f):Ink;
                card.button.interactable=!transport.IsBusy&&!transport.IsStarting;
            }
            start.interactable=!transport.IsStarting;start.GetComponentInChildren<TMP_Text>().text=transport.IsStarting?S("entering"):transport.IsBusy?S("startOffline"):S("start");
            bool connected=transport.IsOnline;if(joinDuties)joinDuties.SetActive(connected);codeInput.gameObject.SetActive(!connected);if(keypad&&(connected||transport.IsBusy))keypad.SetActive(false);
            join.gameObject.SetActive(!connected);join.interactable=!transport.IsBusy&&CrewConnectionPolicy.TryCode(codeInput.text,out _);
            joinStatus.text=connected?"CREW "+transport.SessionName+"  ·  "+S("waitHost"):transport.IsBusy?S("connecting"):string.IsNullOrEmpty(transport.LastError)?S("enterCode"):transport.LastError;
        }
        GameObject BuildDuties(Transform parent,string prefix)
        {
            var root=Rect(prefix,parent,Vector2.zero,new Vector2(1100,320));
            Label(root,"Duty heading",new Vector2(0,133),new Vector2(1000,32),21).text="CHOOSE YOUR POST  /  BOTH KEEPERS WORK TOGETHER";
            foreach(var duty in new[]{CrewDuty.Lightkeeper,CrewDuty.Machinist}){
                string name=prefix+duty;
                Key(root,name,new Vector2(duty==CrewDuty.Lightkeeper?-275:275,-26),new Vector2(520,256),()=>{transport.SetLocalDuty(duty);Refresh();});
                var button=Find(name);var face=button.transform;var title=button.GetComponentInChildren<TMP_Text>();
                title.rectTransform.anchoredPosition=new Vector2(33,83);title.rectTransform.sizeDelta=new Vector2(400,43);title.alignment=TextAlignmentOptions.MidlineLeft;title.fontSize=31;title.fontStyle=FontStyles.Bold;title.text=S(duty.ToString());
                button.GetComponent<LobbyButtonFeedback>().Initialize(button,title.rectTransform);
                var emblem=Rect("Duty emblem",face,new Vector2(-212,83),new Vector2(45,50)).gameObject.AddComponent<CrewLobbyArt>();emblem.Drawing=duty==CrewDuty.Lightkeeper?CrewLobbyArt.Symbol.Beacon:CrewLobbyArt.Symbol.Machinery;emblem.color=Brass;emblem.raycastTarget=false;
                Rule(face,"Card divider",new Vector2(0,49),new Vector2(470,1),new Color(.28f,.39f,.41f));
                string[] duties=duty==CrewDuty.Lightkeeper?new[]{"Transmit your partner’s code","Aim the beacon at each ship","Lend a hand with repairs"}:new[]{"Relay the private telegram","Keep the engine and pumps running","Brace the pipe for your partner"};
                for(int i=0;i<duties.Length;i++){var line=Label(face,"Duty line "+i,new Vector2(0,23-i*34),new Vector2(470,31),22);line.alignment=TextAlignmentOptions.MidlineLeft;line.color=Mist;line.text=duties[i];}
                var badge=Rule(face,"Selection badge",new Vector2(0,-96),new Vector2(470,36),Ink);
                var owner=Label(face,"Duty ownership",new Vector2(0,-96),new Vector2(456,34),19);owner.fontStyle=FontStyles.Bold;
                var stripe=Rule(face,"Selected post edge",new Vector2(-257,0),new Vector2(5,256),Brass);
                dutyButtons.Add(new DutyCard{button=button,duty=duty,owner=owner,stripe=stripe,badge=badge});
            }
            return root.gameObject;
        }
        void BuildKeypad(Transform root)
        {
            var panel=Rect("Join code keypad",root,new Vector2(0,-37),new Vector2(520,318));
            keypad=panel.gameObject;panel.gameObject.AddComponent<Image>().color=new Color(.055f,.10f,.11f);
            for(int i=0;i<CrewConnectionPolicy.Alphabet.Length;i++)
            {
                string letter=CrewConnectionPolicy.Alphabet[i].ToString();
                Key(panel,letter,new Vector2((i%8-3.5f)*64,115-(i/8)*58),new Vector2(58,52),()=>
                { if(codeInput.text.Length<6)codeInput.text += letter; });
            }
            Key(panel,"BACKSPACE",new Vector2(-128,-126),new Vector2(246,52),()=>
            { if(codeInput.text.Length>0)codeInput.text = codeInput.text.Substring(0,codeInput.text.Length-1); });
            Key(panel,"CLOSE KEYPAD",new Vector2(128,-126),new Vector2(246,52),()=>keypad.SetActive(false));
            keypad.SetActive(false);
        }
        void Key(Transform panel,string value,Vector2 position,Vector2 size,UnityEngine.Events.UnityAction action)
        {
            var face=Rect(value,panel,position,size);var image=face.gameObject.AddComponent<Image>();image.color=Ink;
            Rule(face,"Button top edge",new Vector2(0,size.y*.5f-1),new Vector2(size.x,2),new Color(.34f,.43f,.43f));
            Rule(face,"Button bottom edge",new Vector2(0,-size.y*.5f+1),new Vector2(size.x,2),new Color(.20f,.29f,.31f));
            var button=face.gameObject.AddComponent<Button>();button.targetGraphic=image;var colors=button.colors;colors.highlightedColor=new Color(1.35f,1.35f,1.25f);colors.pressedColor=new Color(.72f,.78f,.75f);colors.selectedColor=Color.white;colors.fadeDuration=.10f;button.colors=colors;
            var label=Label(face,"Label",Vector2.zero,size,value.Length==1?26:20);label.text=value;
            face.gameObject.AddComponent<LobbyButtonFeedback>().Initialize(button,label.rectTransform);
            button.onClick.AddListener(action);button.onClick.AddListener(screen.PlaySelectionSound);
        }
        static Image Rule(Transform parent,string name,Vector2 position,Vector2 size,Color color)
        {var image=Rect(name,parent,position,size).gameObject.AddComponent<Image>();image.color=color;image.raycastTarget=false;return image;}
        static RectTransform Rect(string name, Transform parent, Vector2 position, Vector2 size)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false); rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
            rect.anchoredPosition = position; rect.sizeDelta = size; return rect;
        }
        static TMP_Text Label(Transform parent, string name, Vector2 position, Vector2 size, float fontSize)
        {
            var text = Rect(name, parent, position, size).gameObject.AddComponent<TextMeshProUGUI>();
            text.font = TMP_Settings.defaultFontAsset; text.fontSize = fontSize;
            text.color = new Color(.93f, .88f, .74f); text.richText = false; text.raycastTarget = false;
            text.alignment = TextAlignmentOptions.Center; text.textWrappingMode = TextWrappingModes.NoWrap;
            return text;
        }
    }
}
