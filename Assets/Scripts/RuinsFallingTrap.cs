// Developed with AI assistance (OpenAI Codex).
using System.Collections;
using UnityEngine;
[RequireComponent(typeof(BoxCollider2D),typeof(Rigidbody2D))]
public class RuinsFallingTrap : MonoBehaviour
{
    [SerializeField] private float landingHeight = 0.85f;
    Vector2 home;
    Rigidbody2D body;
    PlayerMovement player;
    PlayerRespawn respawn;
    bool busy;
    void Awake(){body=GetComponent<Rigidbody2D>();body.bodyType=RigidbodyType2D.Kinematic;body.gravityScale=0;home=body.position;}
    void Start(){player=FindAnyObjectByType<PlayerMovement>();if(player!=null){respawn=player.GetComponent<PlayerRespawn>();respawn.Respawned+=ResetTrap;}}
    void FixedUpdate(){if(!busy&&player!=null&&Mathf.Abs(player.transform.position.x-home.x)<1.5f&&player.transform.position.y<home.y-1.2f)StartCoroutine(Slam());}
    IEnumerator Slam(){busy=true;var sr=GetComponent<SpriteRenderer>();sr.color=new Color(1f,0.55f,0.35f);yield return new WaitForSeconds(0.65f);sr.color=Color.white;
      while(body.position.y>landingHeight){body.MovePosition(Vector2.MoveTowards(body.position,new Vector2(home.x,landingHeight),11f*Time.fixedDeltaTime));yield return new WaitForFixedUpdate();}
      yield return new WaitForSeconds(0.65f);
      while(body.position.y<home.y-0.02f){body.MovePosition(Vector2.MoveTowards(body.position,home,3.5f*Time.fixedDeltaTime));yield return new WaitForFixedUpdate();}
      yield return new WaitForSeconds(0.7f);busy=false;
    }
    void ResetTrap(){StopAllCoroutines();body.position=home;body.linearVelocity=Vector2.zero;GetComponent<SpriteRenderer>().color=Color.white;busy=false;}
    void OnDestroy(){if(respawn!=null)respawn.Respawned-=ResetTrap;}
}

