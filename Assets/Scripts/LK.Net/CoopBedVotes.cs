using System.Collections.Generic;
namespace LighthouseKeepers.Net
{
    // Host-owned quorum. Only authenticated, connected actors near the bed may vote.
    public sealed class CoopBedVotes
    {
        readonly HashSet<int> votes=new();
        readonly int[] berths=new int[2];
        public int Count=>votes.Count;
        public bool Contains(int actor)=>votes.Contains(actor);
        public bool Add(int actor,bool eligible){return actor>0&&eligible&&votes.Add(actor);}
        public int ActorAt(int berth)=>berth>=0&&berth<2?berths[berth]:0;
        public bool Occupy(int actor,int berth,bool eligible)
        {
            if(actor<=0||!eligible||berth<0||berth>1||berths[berth]!=0&&berths[berth]!=actor)return false;
            Remove(actor);berths[berth]=actor;votes.Add(actor);return true;
        }
        public void Remove(int actor){votes.Remove(actor);for(int i=0;i<2;i++)if(berths[i]==actor)berths[i]=0;}
        public void Clear(){votes.Clear();berths[0]=berths[1]=0;}
        public bool AllReady(IEnumerable<int> connected)
        {
            bool any=false;
            foreach(int actor in connected){any=true;if(!votes.Contains(actor))return false;}
            return any;
        }
    }
}
