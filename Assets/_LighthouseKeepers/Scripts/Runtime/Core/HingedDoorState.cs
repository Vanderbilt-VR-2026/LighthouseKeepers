using UnityEngine;
namespace LighthouseKeepers.Core
{
    /// <summary>One host-owned swing and one expiring hand lease. Angles come from hand geometry, not client values.</summary>
    public sealed class HingedDoorState
    {
        public float Angle{get;private set;}public int Holder{get;private set;}
        float offset;double seen,last;readonly float limit,handSpeed,pushSpeed;
        public HingedDoorState(float initial=0,float maximum=100,float handDegreesPerSecond=240,float pushDegreesPerSecond=75){Angle=initial;limit=maximum;handSpeed=handDegreesPerSecond;pushSpeed=pushDegreesPerSecond;}
        public void Release(int actor){if(Holder==actor)Holder=0;}
        public void Expire(double now){if(Holder!=0&&now-seen>.6)Holder=0;}
        public bool Grip(int actor,Vector3 handInHinge,bool held,double now,float width)
        {
            Expire(now);if(!held){if(Holder!=actor)return false;Holder=0;return true;}
            float radius=new Vector2(handInHinge.x,handInHinge.z).magnitude;
            if(actor<=0||!float.IsFinite(radius)||radius<width*.45f||radius>width+.45f||handInHinge.y<.65f||handInHinge.y>1.6f||Holder!=0&&Holder!=actor)return false;
            float handAngle=Mathf.Atan2(-handInHinge.z,handInHinge.x)*Mathf.Rad2Deg;
            if(Holder==0){Holder=actor;offset=Mathf.DeltaAngle(handAngle,Angle);last=now;}
            float desired=Mathf.DeltaAngle(0,handAngle+offset);
            Angle=Mathf.MoveTowardsAngle(Angle,Mathf.Clamp(desired,-limit,limit),handSpeed*(float)Mathf.Clamp((float)(now-last),0,.1f));
            seen=last=now;return true;
        }
        public bool Push(float side,float seconds,double now)
        {
            Expire(now);if(Holder!=0||!float.IsFinite(side)||Mathf.Abs(side)<.002f||seconds<=0)return false;
            float before=Angle;Angle=Mathf.Clamp(Angle+Mathf.Sign(side)*pushSpeed*Mathf.Min(seconds,.05f),-limit,limit);return Mathf.Abs(Angle-before)>.001f;
        }
        public void Apply(float angle){if(float.IsFinite(angle)&&Mathf.Abs(angle)<=100)Angle=angle;}
    }
}
