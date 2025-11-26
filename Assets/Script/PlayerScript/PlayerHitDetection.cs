using UnityEngine;

public class PlayerHitDetection : MonoBehaviour
{
    private PlayerAction playerAction;
    private PlayerStatus playerStatus;

    void Start()
    {
        playerAction = GetComponent<PlayerAction>();
        if (playerAction == null)
        {
            Debug.LogError("PlayerHitDetection: PlayerAction을 찾을 수 없습니다!");
        }
        playerStatus = GetComponent<PlayerStatus>();
        if (playerStatus == null)
        {
            Debug.LogError("PlayerHitDetection: PlayerStatus를 찾을 수 없습니다!");
        }
    }

    // 이 스크립트가 붙은 오브젝트(Player의 CharacterController)의 트리거에
    // 다른 콜라이더가 들어왔을 때 호출됨
    // (참고: CharacterController는 OnControllerColliderHit와 OnTriggerEnter 둘 다 발생시킬 수 있음)
    private void OnTriggerEnter(Collider other)
    {
        // 1. 들어온 것이 'EnemyAttack' 태그가 맞는지 확인
        if (other.CompareTag("EnemyAttack"))
        {
            // 2. 현재 방어(isGuarding) 상태가 *아닐* 때만 피격 처리
            if (!playerAction.isGuarding)
            {
                Debug.Log($"<color=red>!!!! 피격 (Hit) !!!!</color>");
                playerStatus.TakeDamage(10);

                // [중요] 공격 판정 비활성화
                other.gameObject.SetActive(false);
            }
            // (방어 중일 때는 PlayerDefense.cs가 처리했으므로 여기선 무시)
        }
    }
}