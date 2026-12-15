// Developed with AI assistance (OpenAI Codex).
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class LevelResultView : MonoBehaviour
{
    [SerializeField] private TMP_Text heading, stageLabel, stageScoreLabel, totalScoreLabel, detailLabel, buttonLabel;
    [SerializeField] private ResultStar[] stars;
    [SerializeField] private RectTransform card;
    [SerializeField] private CanvasGroup group;
    [SerializeField] private Button actionButton;
    public int DisplayedStars { get; private set; }
    public Button ActionButton => actionButton;
    public void Show(bool cleared,bool finalStage,int earnedStars,int stageScore,int totalScore,int threeStarTarget)
    {
        StopAllCoroutines(); gameObject.SetActive(true);
        DisplayedStars=Mathf.Clamp(earnedStars,0,3);
        string scene=SceneManager.GetActiveScene().name;
        stageLabel.text=scene=="BossStage"?"BOSS STAGE":scene=="Stage2"?"STAGE 2":"STAGE 1";
        heading.text=cleared?(finalStage?"ALL STAGES CLEAR!":"STAGE CLEAR!"):"GAME OVER";
        stageScoreLabel.text=stageScore.ToString("N0");
        totalScoreLabel.text=$"TOTAL SCORE   {totalScore:N0}";
        detailLabel.text=cleared?$"3 STARS  /  {threeStarTarget:N0} POINTS":"Start again from Stage 1";
        buttonLabel.text=cleared?(finalStage?"PLAY AGAIN":"NEXT STAGE"):"RETRY";
        if(stars!=null)foreach(var star in stars)star.color=new Color(.23f,.3f,.4f,1);
        actionButton.interactable=true;
        StartCoroutine(Reveal(cleared));
    }
    private IEnumerator Reveal(bool cleared)
    {
        float elapsed=0;
        while(elapsed<.25f)
        {
            elapsed+=Time.unscaledDeltaTime;float t=Mathf.Clamp01(elapsed/.25f);
            group.alpha=t;card.localScale=Vector3.one*Mathf.Lerp(.94f,1,1-Mathf.Pow(1-t,3));
            yield return null;
        }
        group.alpha=1;card.localScale=Vector3.one;
        if(!cleared||stars==null)yield break;
        for(int i=0;i<DisplayedStars&&i<stars.Length;i++)
        {
            stars[i].color=new Color(1,.76f,.19f,1);
            elapsed=0;
            while(elapsed<.18f)
            {
                elapsed+=Time.unscaledDeltaTime;float t=Mathf.Clamp01(elapsed/.18f);
                stars[i].rectTransform.localScale=Vector3.one*(1+Mathf.Sin(t*Mathf.PI)*.22f);yield return null;
            }
            stars[i].rectTransform.localScale=Vector3.one;
        }
    }
}
