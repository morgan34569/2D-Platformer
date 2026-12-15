// Developed with AI assistance (OpenAI Codex).
using UnityEngine;
[RequireComponent(typeof(Rigidbody2D),typeof(CircleCollider2D))]
public class DesertSwingTrap : MonoBehaviour
{
 [SerializeField] float ropeLength=2.7f;
 [SerializeField] float phase;
 Rigidbody2D body;Vector2 anchor;LineRenderer rope;Material material;
 void Awake(){body=GetComponent<Rigidbody2D>();body.bodyType=RigidbodyType2D.Kinematic;body.gravityScale=0;anchor=body.position+Vector2.up*ropeLength;
 rope=gameObject.AddComponent<LineRenderer>();material=new Material(Shader.Find("Sprites/Default"));rope.sharedMaterial=material;rope.positionCount=2;rope.startWidth=rope.endWidth=0.06f;rope.startColor=rope.endColor=new Color(0.25f,0.18f,0.1f);rope.sortingOrder=3;}
 void FixedUpdate(){float angle=Mathf.Sin(Time.time*1.45f+phase)*0.95f;Vector2 next=anchor+new Vector2(Mathf.Sin(angle),-Mathf.Cos(angle))*ropeLength;body.MovePosition(next);rope.SetPosition(0,anchor);rope.SetPosition(1,next);}
 void OnDestroy(){if(material!=null)Destroy(material);}
}
