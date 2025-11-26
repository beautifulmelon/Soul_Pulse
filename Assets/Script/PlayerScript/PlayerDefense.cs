using UnityEngine;

public class PlayerDefense : MonoBehaviour
{
    private PlayerAction playerAction;

    void Start()
    {
        // 부모 오브젝트(Player)에서 PlayerAction 스크립트를 찾아옴
        playerAction = GetComponentInParent<PlayerAction>();
        
        if (playerAction == null)
        {
            Debug.LogError("PlayerDefense: 부모에게서 PlayerAction을 찾을 수 없습니다!");
        }
    }

    // 이 스크립트가 붙은 오브젝트(DefensePoint)의 트리거에
    // 다른 콜라이더가 들어왔을 때 호출됨
    private void OnTriggerEnter(Collider other)
    {
        // 1. 들어온 것이 'EnemyAttack' 태그가 맞는지 확인
        if (other.CompareTag("EnemyAttack"))
        {
            // 2. 부모(PlayerAction)로부터 현재 방어 타이머(guardTimer)를 가져옴
            float currentGuardTime = playerAction.guardTimer;

            // 3. 타이밍에 따라 판정
            if (currentGuardTime <= 0.05f)
            {
                Debug.Log($"<color=cyan>!!! 퍼팩트 패링 (Perfect Parry) !!! (시간: {currentGuardTime})</color>");
                playerAction.OnPerfectParrySuccess();
            }
            else if (currentGuardTime <= 0.1f)
            {
                Debug.Log($"<color=green>-- 패링 (Parry) -- (시간: {currentGuardTime})</color>");
                playerAction.OnParrySuccess();
            }
            else
            {
                Debug.Log($"<color=yellow>방어 (Guard) (시간: {currentGuardTime})</color>");
                playerAction.OnGuard();
            }

            // [중요] 적의 공격 판정을 즉시 비활성화하여 관통 방지
            other.gameObject.SetActive(false);
        }
    }
}
