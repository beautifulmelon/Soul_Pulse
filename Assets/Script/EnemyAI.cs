using UnityEngine;
using System.Collections;

public class EnemyAI : MonoBehaviour
{
    public enum EnemyState
    {
        Idle,
        Roaming,
        Chasing,
        Fleeing,
        Attacking
    }
    public TMPro.TextMeshPro enemyhpText;

    [Header("AI 설정")]
    public EnemyState currentState = EnemyState.Idle;
    public float playerDetectionRadius = 10f;
    public float attackRange = 2f;
    public float moveSpeed = 3f;
    public float roamRadius = 10f;
    public float gravity = -9.81f;

    [Header("능력치")]
    public float health = 100f;

    [Header("타이머 설정")]
    public float idleTime = 2f;
    private float idleTimer = 0f;

    [Header("비트 기반 AI")]
    private int beatCount = -1; // -1로 시작하여 첫 비트에 0이 되게 함
    private readonly int beatCycle = 7; // 4박 쉬고, 1박 준비, 1박 공격1, 1박 공격2 (총 7박)
    private bool isDead = false; // 사망 상태 플래그

    private Transform player;
    private Vector3 startingPosition;
    private Vector3 roamPosition;
    private Vector3 moveDirection;

    private EnemyAttack enemyAttack;
    private CharacterController characterController;
    private Animator animator;

    void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }
        startingPosition = transform.position;
        enemyAttack = GetComponent<EnemyAttack>();
        characterController = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        enemyhpText.text = $"HP: {health}";
    }
    
    void OnEnable()
    {
        BeatManager.OnBeat += HandleBeat;
    }

    void OnDisable()
    {
        BeatManager.OnBeat -= HandleBeat;
    }

    void Update()
    {
        if (isDead) return; // 사망 시 아무것도 하지 않음

        // 중력 적용 (비트 기반 AI를 사용할 때도 중력은 계속 필요함)
        if (!characterController.isGrounded)
        {
             characterController.Move(new Vector3(0, gravity, 0) * Time.deltaTime);
        }
        moveDirection = Vector3.zero;
        if (IsPlayerFound() && player != null)
        {
            LookAtPlayer();
        }
        
        Move(moveDirection);

        UpdateAnimation();
    }
    
    // --- 비트 기반 행동 로직 ---

    void HandleBeat()
    {
        if (isDead) return;

        // 플레이어가 감지 범위 안에 있을 때만 비트 기반 AI 작동
        if (!IsPlayerFound())
        {
            if (animator != null) animator.SetFloat("moveSpeed", 0);
            beatCount = -1; // 플레이어가 나가면 사이클 리셋
            return;
        }

        beatCount = (beatCount + 1) % beatCycle;

        switch (beatCount)
        {
            case 0:
            case 1:
            case 2:
            case 3:
                Rest();
                break;
            case 4:
                PrepareAttack();
                break;
            case 5:
                BeatAttack(1);
                break;
            case 6:
                BeatAttack(2);
                break;
            case 7:
                Rest();
                break;
        }
    }

    // --- 체력 및 피격 처리 ---

    public void TakeDamage(float damage)
    {
        if (isDead) return;

        health -= damage;
        Debug.Log($"적 체력: {health}");
        enemyhpText.text = $"HP: {health}";

        if (health <= 0)
        {
            Die();
        }
        else
        {
            // 'hit' 트리거를 Animator에 추가해야 합니다.
            if (animator != null)
            {
                animator.SetTrigger("hit");
            }
        }
    }

    private void Die()
    {
        isDead = true;
        Debug.Log("적이 사망했습니다.");

        // 'die' 트리거를 Animator에 추가해야 합니다.
        if (animator != null)
        {
            animator.SetTrigger("die");
        }

        // 다른 컴포넌트 비활성화
        this.enabled = false;
        GetComponent<Collider>().enabled = false;
        
        // 애니메이션 재생 후 3초 뒤에 오브젝트 파괴
        Destroy(gameObject, 3f);
    }

    // 플레이어의 공격에 맞았을 때 호출되는 콜백
    // 이 함수가 작동하려면 CharacterController 컴포넌트가 필요합니다.
    void OnTriggerEnter(Collider other)
    {
        // "PlayerAttack" 태그를 가진 오브젝트와 부딪혔는지 확인
        // 플레이어의 attackPoint 오브젝트에 "PlayerAttack" 태그를 설정해야 합니다.
        Debug.Log($"충돌한 오브젝트 태그: {other.tag}");
        if (other.CompareTag("PlayerAttack"))
        {
            // TODO: 공격력을 받아오도록 수정 (현재는 10으로 고정)
            TakeDamage(10f);

            // 한 번의 공격에 여러 번 피격되는 것을 방지하기 위해
            // 공격 판정 오브젝트를 비활성화합니다.
            other.gameObject.SetActive(false);
        }
    }


    private void Rest()
    {
        // 쉬는 동안 특정 애니메이션을 재생하고 싶다면 여기에 추가
        // 예: animator.SetTrigger("isResting");
    }

    private void PrepareAttack()
    {
        if (player != null)
        {
            LookAtPlayer();
        }
        // 'PrepareAttack' 트리거를 Animator에 추가해야 합니다.
        if (animator != null)
        {
            animator.SetTrigger("prepareAttack");
        }
    }

    private void BeatAttack(int attackNumber)
    {
        if (player != null)
        {
            LookAtPlayer();
        }
        
        // 'attack1', 'attack2' 같은 트리거를 Animator에 추가하면 더 좋습니다.
        if (animator != null)
        {
            animator.SetTrigger("attack"); 
        }
        
        if (enemyAttack != null)
        {
            enemyAttack.PerformAttack();
        }
    }
    
    // --- 기존 상태 머신 함수들 ---

    private void UpdateAnimation()
    {
        if (animator == null) return;

        // 이동 방향과 현재 전방 방향을 내적하여 전진/후진 판단
        Vector3 localMove = transform.InverseTransformDirection(moveDirection);
        float forwardSpeed = localMove.z;
        
        // 유휴 상태일 때 moveDirection이 0이므로 forwardSpeed도 0이 됨
        animator.SetFloat("moveSpeed", forwardSpeed);
    }


    private void Move(Vector3 direction)
    {
        direction.y = 0; // 수평 이동만 고려
        Vector3 motion = direction.normalized * moveSpeed;
        
        motion.y += gravity * Time.deltaTime;
        characterController.Move(motion * Time.deltaTime);
    }

    private void LookAtPlayer()
    {
        if (player == null) return;
        Quaternion targetRotation = Quaternion.LookRotation(player.position - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10f * Time.deltaTime);
        Vector3 eulerAngles = transform.rotation.eulerAngles;
        eulerAngles.x = 0;
        eulerAngles.z = 0;
        transform.rotation = Quaternion.Euler(eulerAngles);
    }

    private void GoToNextState()
    {
        if (IsPlayerFound())
        {
            int randAction = Random.Range(0, 4);
            switch (randAction)
            {
                case 0:
                    currentState = EnemyState.Idle;
                    idleTimer = Time.time + idleTime;
                    break;
                case 1:
                    currentState = EnemyState.Chasing;
                    break;
                case 2:
                    currentState = EnemyState.Fleeing;
                    break;
                case 3:
                    currentState = EnemyState.Attacking;
                    break;
            }
        }
        else
        {
            int randAction = Random.Range(0, 2);
            if (randAction == 0)
            {
                currentState = EnemyState.Idle;
                idleTimer = Time.time + idleTime;
            }
            else
            {
                currentState = EnemyState.Roaming;
                roamPosition = GetRoamingPosition();
            }
        }
    }

    private void Idle()
    {
        if (Time.time > idleTimer)
        {
            GoToNextState();
        }
    }

    private void Roaming()
    {
        moveDirection = (roamPosition - transform.position).normalized;

        if (Vector3.Distance(transform.position, roamPosition) < 1.0f)
        {
            GoToNextState();
        }
    }

    private void Chasing()
    {
        if (player != null)
        {
            if (Vector3.Distance(transform.position, player.position) > attackRange)
            {
                moveDirection = (player.position - transform.position).normalized;
            }
            else
            {
                currentState = EnemyState.Attacking;
            }

            if (Vector3.Distance(transform.position, player.position) > playerDetectionRadius)
            {
                GoToNextState();
            }
        }
        else
        {
            GoToNextState();
        }
    }

    private void Fleeing()
    {
        if (player != null)
        {
            moveDirection = (transform.position - player.position).normalized;

            if (Vector3.Distance(transform.position, player.position) > playerDetectionRadius)
            {
                GoToNextState();
            }
        }
        else
        {
            GoToNextState();
        }
    }

    private void Attacking()
    {
        if (animator != null)
        {
            animator.SetTrigger("attack");
        }
        
        if (enemyAttack != null)
        {
            enemyAttack.PerformAttack();
        }

        currentState = EnemyState.Idle;
        idleTimer = Time.time + idleTime;
    }

    private bool IsPlayerFound()
    {
        if (player == null) return false;
        return Vector3.Distance(transform.position, player.position) <= playerDetectionRadius;
    }

    private Vector3 GetRoamingPosition()
    {
        return startingPosition + new Vector3(Random.Range(-1f, 1f), 0, Random.Range(-1f, 1f)).normalized * Random.Range(0, roamRadius);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, playerDetectionRadius);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(startingPosition, roamRadius);
    }
}
