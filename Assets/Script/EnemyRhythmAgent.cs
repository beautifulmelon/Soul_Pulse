using UnityEngine;

public class EnemyRhythmAgent : MonoBehaviour
{
    private EnemyAttack enemyAttack; // 적 공격 스크립트 참조

    [Header("리듬 설정")]
    public int attackOnEveryNBeats = 4; // 몇 번째 비트마다 공격할 것인가?
    private int currentBeatCount = 0;   // 현재 비트 카운터

    void Start()
    {
        // 내 공격 스크립트 찾아오기
        enemyAttack = GetComponent<EnemyAttack>();
    }

    // [중요] 스크립트가 활성화될 때 BeatManager의 이벤트를 구독
    void OnEnable()
    {
        Debug.Log("비트 매니저 구독 시작");
        BeatManager.OnBeat += HandleBeat;
    }

    // [중요] 스크립트가 비활성화될 때 구독 해제 (메모리 누수 방지)
    void OnDisable()
    {
        Debug.Log("비트 매니저 구독 해제");
        BeatManager.OnBeat -= HandleBeat;
    }

    // BeatManager가 OnBeat.Invoke()를 호출할 때마다 이 함수가 실행됨
    private void HandleBeat()
    {
        currentBeatCount++;
        // Debug.Log($"Beat! {currentBeatCount}"); // 비트마다 로그 출력 (테스트용)

        // 4. 만약 설정한 비트(예: 4박자)가 되었다면
        if (currentBeatCount >= attackOnEveryNBeats)
        {
            // 5. 카운터 리셋
            currentBeatCount = 0; 
            
            // 6. 공격 명령!
            // (이제 E키 대신 비트가 공격을 트리거합니다)
            Debug.Log("<color=red>적: 비트에 맞춰 공격!</color>");
            enemyAttack.PerformAttack(); 
        }
        else
        {
            // (선택사항) 4박자가 아닐 때 다른 행동
            // 예: 박자에 맞춰 좌우로 흔들리기
            // Debug.Log($"적: {currentBeatCount}박자째... 준비 중...");
        }
    }
}