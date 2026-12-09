using System.Text;
using UnityEngine;
using TMPro;
using LighthouseKeepers.Lobby;
namespace LighthouseKeepers.WatchDemo
{
    // Local presentation of an already replicated night's code. Only the assigned
    // Machinist can reveal the paper; this is never a public job-board answer.
    public sealed class CodeSource : MonoBehaviour
    {
        [SerializeField] RadioProgram program;
        [SerializeField] TextMesh readout;
        WatchDemoController watch;
        TextMeshPro message, night;
        TelegramEnterKey enter;
        int stamp=-1;
        double elapsed;
        bool placed, allowed, revealed;
        public static CodeSource Active {get;private set;}
        public RadioProgram Program=>program;
        public string PrintedText=>message?message.text:"";
        public bool InHouse=>true;
        public bool Revealed=>revealed&&allowed;
        public bool NeedsRead=>allowed&&!revealed&&watch&&watch.CurrentInstruction==KeeperStep.ReadCode;
        public Vector3 ReaderPosition=>new Vector3(transform.position.x+.78f,.04f,transform.position.z);
        public Vector3 EnterPosition=>enter?enter.Contact.position:transform.position;
        void Awake()
        {
            Active=this;
            if(readout){readout.text="";readout.gameObject.SetActive(false);}
        }
        public static string CodeText(RadioState radio)
        {
            var text=new StringBuilder();
            for(int i=0;i<radio.CodeLength;i++) {
                if(i>0)text.Append("  >  ");
                int symbol=radio.CodeSymbol(i);
                text.Append(string.Format(KeeperStrings.Get("code.symbol"),symbol+1,KeeperStrings.Get("colour."+symbol)));
            }
            return text.ToString();
        }
        // The console no longer moves the telegram upstairs. Keep the API for its existing setup.
        public void RelocateLocal(Vector3 position) { }
        public static bool MayRead(CrewDuty duty,bool pairedRelay)=>!pairedRelay||duty==CrewDuty.Machinist;
        void Build()
        {
            foreach(var child in GetComponentsInChildren<Renderer>(true))child.gameObject.SetActive(false);
            var desk=GameObject.Find("Wrench table top");
            var bounds=desk?desk.GetComponent<Renderer>().bounds:new Bounds(new Vector3(-3.02f,.82f,-8.4f),new Vector3(.7f,.12f,1.62f));
            transform.SetPositionAndRotation(new Vector3(bounds.center.x,bounds.max.y+.006f,bounds.max.z-.30f),Quaternion.Euler(0,-90,0));
            transform.localScale=Vector3.one;
            var source=Resources.Load<GameObject>("FinalTouches/SaltwaterTelegram");
            if(!source)throw new System.InvalidOperationException("Saltwater telegram asset missing");
            var model=Instantiate(source,transform);model.name="Saltwater Harbor receiving tray";
            Transform key=null;
            foreach(var r in model.GetComponentsInChildren<MeshRenderer>()) {
                string resource=r.name=="TelegramPaper"?"TelegramPaperMat":r.name=="TelegramEnterKey"?"PumpRubberMat":"TelegramTrayMat";
                var original=r.sharedMaterials;
                for(int i=0;i<original.Length;i++)original[i]=Resources.Load<Material>("FinalTouches/"+(original[i]&&original[i].name.Contains("brass")?"PumpBrassMat":resource));
                r.sharedMaterials=original;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                if(r.name=="TelegramEnterKey")key=r.transform;
            }
            var face=new GameObject("Telegram printed message surface").transform;face.SetParent(transform,false);
            face.localPosition=new Vector3(0,.0595f,0);face.localRotation=Quaternion.Euler(80,0,0);
            message=Ink("Private telegram code",face,new Vector3(0,-.043f,0),new Vector2(.48f,.10f),.34f);
            night=Ink("Night number on telegram",face,new Vector3(.127f,.047f,0),new Vector2(.18f,.023f),.25f);
            var contact=new GameObject("Telegram ENTER contact").transform;contact.SetParent(transform,false);contact.localPosition=new Vector3(0,.058f,-.205f);
            var label=Ink("ENTER key label",contact,Vector3.up*.002f,new Vector2(.11f,.045f),.25f);
            label.transform.localRotation=Quaternion.Euler(90,0,0);label.color=new Color(.98f,.90f,.70f);
            label.text="ENTER";
            enter=gameObject.AddComponent<TelegramEnterKey>();enter.Initialize(this,contact,key,label.transform);
            placed=true;
        }
        static TextMeshPro Ink(string name,Transform parent,Vector3 position,Vector2 size,float font)
        {
            var text=new GameObject(name).AddComponent<TextMeshPro>();text.transform.SetParent(parent,false);text.transform.localPosition=position;
            text.rectTransform.sizeDelta=size;text.fontSize=font;text.color=new Color(.14f,.17f,.15f);
            text.alignment=TextAlignmentOptions.Center;text.textWrappingMode=TextWrappingModes.Normal;
            text.overflowMode=TextOverflowModes.Overflow;return text;
        }
        public bool TryRead()
        {
            Refresh();if(!placed||!allowed||watch.State.Failed)return false;
            revealed=true;UpdateInk();return true;
        }
        public void CompanionReceipt(){if(enter)enter.Depress();}
        public void Refresh()
        {
            if(!watch)watch=FindAnyObjectByType<WatchDemoController>();
            if(!watch||watch.State==null)return;
            if(!placed)Build();
            var state=watch.State;
            bool permission=MayRead(watch.CurrentDuty,state.PairedCrew);
            bool reset=stamp!=state.Day||state.Elapsed+1<elapsed||allowed!=permission;
            elapsed=state.Elapsed;
            if(!reset)return;
            stamp=state.Day;allowed=permission;revealed=false;UpdateInk();
        }
        void UpdateInk()
        {
            night.text="NIGHT "+watch.State.Day.ToString("00");
            message.text=Revealed?CodeText(watch.State.Radio):allowed?"MACHINIST\nTOUCH PAPER OR ENTER":"MACHINIST'S COPY\nAsk your partner over the walkie.";
            message.fontSize=Revealed?.22f:.32f;
            message.textWrappingMode=Revealed?TextWrappingModes.NoWrap:TextWrappingModes.Normal;
        }
        void Start()=>Refresh();
        void Update()=>Refresh();
        void OnDestroy(){if(Active==this)Active=null;}
    }
}
