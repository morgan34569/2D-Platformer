using TMPro;
// Developed with AI assistance (OpenAI Codex).
using UnityEngine;
using UnityEngine.UI;
public class StageHud : MonoBehaviour
{
 [SerializeField] private TMP_Text stageText;
 [SerializeField] private TMP_Text keyCountText;
 [SerializeField] private RuinsGate gate;
 [SerializeField] private int stageNumber=1;
 private void Start()
 {
  if(stageText!=null)stageText.text=gameObject.scene.name=="BossStage"?"STAGE BOSS":"STAGE "+stageNumber;
  if(gate!=null)gate.KeysChanged+=RefreshKeys;
  RefreshKeys();
 }
 private void OnDestroy(){if(gate!=null)gate.KeysChanged-=RefreshKeys;}
 private void RefreshKeys(){if(keyCountText!=null)keyCountText.text=gate!=null?$"× {gate.CollectedKeys} / {gate.RequiredKeys}":"× 0";}
}
