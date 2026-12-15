// Developed with AI assistance (OpenAI Codex).
using UnityEngine;
using UnityEngine.UI;
// A crisp UI mesh avoids dependence on a font containing the star glyph.
public class ResultStar : MaskableGraphic
{
    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear(); Rect r=rectTransform.rect; Vector2 center=r.center;
        float radius=Mathf.Min(r.width,r.height)*.48f;
        mesh.AddVert(center,color,Vector2.zero);
        for(int i=0;i<10;i++)
        {
            float angle=(90-i*36)*Mathf.Deg2Rad;
            float length=radius*(i%2==0?1:.46f);
            mesh.AddVert(center+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*length,color,Vector2.zero);
        }
        for(int i=0;i<10;i++)mesh.AddTriangle(0,i+1,(i+1)%10+1);
    }
}
