using UnityEngine;

// AI 도움을 받은 코드 초안이며, 내용을 이해하고 직접 수정함.
public enum PickupType
{
    Mushroom,
    FireFlower,
    Coin,
    Heart,
    IceFlower
}

public class PickupItem : MonoBehaviour
{
    [SerializeField] private PickupType itemType;
    [SerializeField] private int scoreValue = 100;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (itemType == PickupType.Coin || itemType == PickupType.Heart)
        {
            PlayerMovement player = other.GetComponentInParent<PlayerMovement>();
            if (player == null)
            {
                return;
            }

            GameFlowManager gameFlow = FindAnyObjectByType<GameFlowManager>();
            if (gameFlow != null)
            {
                if (itemType == PickupType.Coin) gameFlow.CollectCoin(scoreValue);
                else gameFlow.AddLife(1);
            }

            Destroy(gameObject);
            return;
        }

        PlayerPowerUp powerUp = other.GetComponentInParent<PlayerPowerUp>();
        if (powerUp == null)
        {
            return;
        }

        switch (itemType)
        {
            case PickupType.Mushroom:
                powerUp.CollectMushroom();
                break;

            case PickupType.FireFlower:
                powerUp.CollectFireFlower();
                break;

            case PickupType.IceFlower:
                powerUp.CollectIceFlower();
                break;
        }

        Destroy(gameObject);
    }
}

