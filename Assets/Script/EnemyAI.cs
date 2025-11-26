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

    [Header("AI 설정")]
    public EnemyState currentState = EnemyState.Idle;
    public float playerDetectionRadius = 10f;
    public float attackRange = 2f;
    public float moveSpeed = 3f;
    public float roamRadius = 10f;
    public float gravity = -9.81f;

    [Header("타이머 설정")]
    public float idleTime = 2f;
    private float idleTimer = 0f;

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
        GoToNextState();
    }

    void Update()
    {
        moveDirection = Vector3.zero;

        switch (currentState)
        {
            case EnemyState.Idle:
                Idle();
                break;
            case EnemyState.Roaming:
                Roaming();
                break;
            case EnemyState.Chasing:
                Chasing();
                break;
                /*
            case EnemyState.Fleeing:
                Fleeing();
                break;
                */
            case EnemyState.Attacking:
                Attacking();
                break;
        }

        if (IsPlayerFound() && player != null)
        {
            LookAtPlayer();
        }
        
        Move(moveDirection);

        UpdateAnimation();
    }
    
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
