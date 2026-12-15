using UnityEngine;

// AI 도움을 받은 코드 초안이며, 내용을 이해하고 직접 수정함.
[RequireComponent(typeof(Collider2D))]
public class LevelGoal : MonoBehaviour
{
    [SerializeField] private GameFlowManager gameFlowManager;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (gameFlowManager == null || other.GetComponentInParent<PlayerMovement>() == null)
        {
            return;
        }

        gameFlowManager.CompleteLevel();
    }
}
