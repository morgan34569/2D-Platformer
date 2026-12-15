// Developed with AI assistance (OpenAI Codex).
using UnityEngine;
public class RuinsKey : MonoBehaviour
{
 [SerializeField] RuinsGate gate;
 bool collected;
 void OnTriggerEnter2D(Collider2D other){if(!collected&&other.GetComponentInParent<PlayerMovement>()!=null){collected=true;gate.Unlock();Destroy(gameObject);}}
}
