using UnityEngine;
using UnityEngine.UI;

namespace LighthouseKeepers.Net
{
    // A small, static chart engraving. One UI mesh; no texture, camera or extra light.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class CrewLobbyArt : MaskableGraphic
    {
        public enum Symbol { Chart, Beacon, Machinery }
        public Symbol Drawing;
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            float scale = Mathf.Min(rectTransform.rect.width, rectTransform.rect.height) / 300f;
            void Line(Vector2 a, Vector2 b, float width, Color tint)
            {
                a *= scale; b *= scale;
                Vector2 normal = new Vector2(-(b-a).y, (b-a).x).normalized * width * scale * .5f;
                int i = mesh.currentVertCount;
                mesh.AddVert(a-normal,tint,Vector2.zero);mesh.AddVert(a+normal,tint,Vector2.zero);
                mesh.AddVert(b+normal,tint,Vector2.zero);mesh.AddVert(b-normal,tint,Vector2.zero);
                mesh.AddTriangle(i,i+1,i+2);mesh.AddTriangle(i,i+2,i+3);
            }
            void Ring(float radius, int n, Color tint, float width=1)
            {
                for(int i=0;i<n;i++){
                    float a=i*Mathf.PI*2/n,b=(i+1)*Mathf.PI*2/n;
                    Line(new Vector2(Mathf.Sin(a),Mathf.Cos(a))*radius,new Vector2(Mathf.Sin(b),Mathf.Cos(b))*radius,width,tint);
                }
            }
            var brass = color;var subdued = new Color(color.r,color.g,color.b,color.a*.27f);
            if(Drawing==Symbol.Machinery){
                Ring(76,32,brass,8);Ring(24,20,brass,8);
                for(int i=0;i<8;i++){float a=i*Mathf.PI/4;var d=new Vector2(Mathf.Sin(a),Mathf.Cos(a));Line(d*76,d*103,12,brass);}
                Line(new(-85,-110),new(85,-110),7,brass);return;
            }
            if(Drawing==Symbol.Chart){
                Ring(138,80,subdued);Ring(128,80,subdued);
                for(int i=0;i<24;i++){float a=i*Mathf.PI/12;var d=new Vector2(Mathf.Sin(a),Mathf.Cos(a));Line(d*129,d*(i%3==0?141:135),1.2f,brass);}
                Line(new(-145,0),new(-100,0),1,subdued);Line(new(100,0),new(145,0),1,subdued);
                Line(new(0,145),new(0,115),1,brass);
            }
            Line(new(-43,-69),new(-24,57),5,brass);Line(new(43,-69),new(24,57),5,brass);
            Line(new(-55,-71),new(55,-71),5,brass);Line(new(-34,58),new(34,58),5,brass);
            Line(new(-29,67),new(-29,92),4,brass);Line(new(29,67),new(29,92),4,brass);
            Line(new(-36,97),new(0,115),4,brass);Line(new(0,115),new(36,97),4,brass);
            Line(new(-9,-68),new(-9,-40),4,brass);Line(new(-9,-40),new(9,-40),4,brass);Line(new(9,-40),new(9,-68),4,brass);
            Line(new(-29,16),new(29,26),3,brass);Line(new(-34,-16),new(34,-5),3,brass);
            Line(new(37,85),new(112,102),2,brass);Line(new(37,77),new(116,66),2,brass);
            if(Drawing==Symbol.Chart)for(int j=0;j<3;j++)for(int i=0;i<12;i++){
                float x=-90+i*15,y=-89-j*11;Line(new(x,y+Mathf.Sin(i*.8f+j)*3),new(x+15,y+Mathf.Sin((i+1)*.8f+j)*3),1.5f,subdued);
            }
        }
    }
}
