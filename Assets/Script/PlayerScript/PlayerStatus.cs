using UnityEngine;

public class PlayerStatus : MonoBehaviour
{
    [Header("체력 설정")]
    public int maxHealth = 100;
    public int currentHealth;

    private PlayerAnimation playerAnimation;

    void Start()
    {
        currentHealth = maxHealth;
        playerAnimation = GetComponentInChildren<PlayerAnimation>();
    }

    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0) return;

        currentHealth -= damage;
        Debug.Log($"플레이어 체력: {currentHealth}/{maxHealth}");
        GameManager.Instance.SetHPBar((float)currentHealth / maxHealth);

        if (playerAnimation != null)
        {
            playerAnimation.TriggerHit();
        }

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
    }

    void Die()
    {
        Debug.Log("플레이어가 사망했습니다.");
        // 여기에 사망 관련 로직 추가 (예: 게임 오버, 리스타트 등)
        // 이 예제에서는 플레이어 컨트롤을 비활성화
        GetComponent<PlayerController>().enabled = false;
        GetComponent<PlayerAction>().enabled = false;
        if (playerAnimation != null)
        {
            playerAnimation.TriggerDie();
        }
        GameManager.Instance.GameOver();
    }
}
