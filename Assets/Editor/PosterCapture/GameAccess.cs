using System;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace PosterCapture
{
    // The WatchDemo scripts use Assembly-CSharp. An asmdef cannot reference that assembly;
    // this small Editor-only adapter reuses its real hooks without moving runtime scripts.
    internal static class GameAccess
    {
        const BindingFlags Flags=BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
        public static Type Type(string name)=>AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType(name)).FirstOrDefault(t=>t!=null)??throw new Exception("Missing type "+name);
        public static Component Find(string name)=>UnityEngine.Object.FindObjectsByType(Type("LighthouseKeepers.WatchDemo."+name),FindObjectsInactive.Include,FindObjectsSortMode.None).OfType<Component>().FirstOrDefault();
        public static object Get(object o,string name)=>o.GetType().GetProperty(name,Flags)?.GetValue(o)??o.GetType().GetField(name,Flags)?.GetValue(o);
        public static void Set(object o,string name,object value)
        {var p=o.GetType().GetProperty(name,Flags);if(p!=null){p.SetValue(o,value);return;}var f=o.GetType().GetField(name,Flags)??o.GetType().GetField("<"+name+">k__BackingField",Flags);if(f==null)throw new Exception(o.GetType().Name+" missing "+name);f.SetValue(o,value);}
        public static object Call(object o,string name,params object[] args)
        {var type=o as Type??o.GetType();var m=type.GetMethods(Flags).FirstOrDefault(x=>x.Name==name&&x.GetParameters().Length==args.Length)??throw new Exception(type.Name+" missing "+name+"/"+args.Length);return m.Invoke(o is Type?null:o,args);}
        public static object State=>Get(Find("WatchDemoController"),"State");
        public sealed class StateScope:IDisposable
        {
            readonly Component controller;readonly object state,flood;readonly string snapshot,description;readonly bool replica,paused;
            readonly float height,rise,surge;readonly Array days;readonly object[] originalDays;bool disposed;
            public StateScope()
            {
                controller=Find("WatchDemoController");state=Get(controller,"State");
                if(!(bool)Get(state,"Survival"))throw new InvalidOperationException("Poster recipes target the offline Survival build. Start the capture sandbox from Edit Mode.");
                snapshot=(string)Call(controller,"CaptureState");description=(string)Call(controller,"DescribeState");replica=(bool)Get(state,"RemoteReplica");
                days=(Array)Get(state,"days");originalDays=days.Cast<object>().ToArray();
                flood=Get(controller,"flood");height=(float)Get(flood,"Height");paused=(bool)Get(flood,"Paused");rise=(float)Get(flood,"RiseSpeed");surge=(float)Get(flood,"SurgePerMetre");
            }
            public void Dispose()
            {
                if(disposed||!controller)return;disposed=true;
                var staged=days.Cast<object>().Except(originalDays).OfType<UnityEngine.Object>().ToArray();
                try
                {
                    for(int i=0;i<originalDays.Length;i++)days.SetValue(originalDays[i],i);
                    Call(state,"SetRemoteReplica",true);
                    if(!(bool)Call(controller,"ApplyState",snapshot))throw new InvalidOperationException("Original watch snapshot could not be restored; exit the capture Play session.");
                }
                finally
                {
                    Call(state,"SetRemoteReplica",replica);Call(flood,"SetHeight",height);Set(flood,"Paused",paused);Set(flood,"RiseSpeed",rise);Set(flood,"SurgePerMetre",surge);
                    foreach(var day in staged)if(day)UnityEngine.Object.DestroyImmediate(day);
                }
                string restored=(string)Call(controller,"DescribeState");
                if(restored!=description)throw new InvalidOperationException("Capture state restoration mismatch: "+description+" -> "+restored);
                Debug.Log("POSTER_STATE_RESTORED "+restored);
            }
        }
        public static void Prepare(PosterShot shot)
        {
            var s=State;if(s==null)throw new InvalidOperationException("Start the offline Survival watch before capturing.");
            if((int)Get(s,"Day")!=shot.night)
            {
                var tuningType=Type("LighthouseKeepers.WatchDemo.SurvivalTuning");var tuning=tuningType.GetProperty("Current",Flags).GetValue(null);
                var days=(Array)Get(s,"days");days.SetValue(Call(tuning,"Day",shot.night),0);Call(s,"Reset");
            }
            var engine=Get(s,"Engine");Call(engine,"Reset",shot.powerState?1f:0f,0f,shot.powerState);
            var storm=Get(s,"Storm");Set(storm,"Stage",shot.stormStage);
            // No scene asset or game tuning is altered. Snapshot state only, in this Play session.
            var flood=Get(Find("WatchDemoController"),"flood");if(flood!=null)Call(flood,"SetHeight",shot.floodLevel);
            var briefing=Find("InWorldBriefing");if(briefing)Call(Get(briefing,"Folder"),"Skip");
        }
    }
}
