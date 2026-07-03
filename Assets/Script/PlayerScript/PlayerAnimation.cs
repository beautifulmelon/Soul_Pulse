using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private Animator animator;
    private PlayerController playerController;
    private PlayerAction playerAction;
    private CharacterController characterController;

    // 애니메이션 파라미터의 해시 값을 미리 계산하여 성능 향상
    private readonly int hashMoveSpeed = Animator.StringToHash("MoveSpeed");
    private readonly int hashIsGrounded = Animator.StringToHash("IsGrounded");
    private readonly int hashJump = Animator.StringToHash("Jump");
    private readonly int hashAttack = Animator.StringToHash("Attack");
    private readonly int hashIsGuarding = Animator.StringToHash("IsGuarding");
    private readonly int hashGuardStart = Animator.StringToHash("Guard");
    private readonly int hashHit = Animator.StringToHash("Hit");
    private readonly int hashParrySuccess = Animator.StringToHash("ParrySuccess");
    private readonly int hashPerfectParrySuccess = Animator.StringToHash("PerfectParrySuccess");
    
    private readonly int hashDie = Animator.StringToHash("Die");


    private bool wasAttacking = false; // 이전 프레임의 공격 상태를 저장
    private bool isGuarding = false; // 현재 방어 상태를 저장

    void Start()
    {
        // 필요한 컴포넌트들을 가져옴
        animator = GetComponent<Animator>();
        playerController = GetComponentInParent<PlayerController>();
        playerAction = GetComponentInParent<PlayerAction>();
        characterController = GetComponentInParent<CharacterController>();
    }

    void Update()
    {
        if (animator == null || playerController == null || playerAction == null || characterController == null)
        {
            Debug.LogError("필요한 컴포넌트가 없습니다. Player, Animator, PlayerController, PlayerAction, CharacterController를 확인해주세요.");
            return;
        }

        // 1. 이동 애니메이션 (MoveSpeed)
        // CharacterController의 속도를 기반으로 이동 속도를 계산 (수평 속도만)
        Vector3 horizontalVelocity = new Vector3(characterController.velocity.x, 0, characterController.velocity.z);
        float moveSpeed = horizontalVelocity.magnitude;
        animator.SetFloat(hashMoveSpeed, moveSpeed);

        // 2. 점프 및 착지 애니메이션 (IsGrounded, Jump)
        bool isGrounded = characterController.isGrounded;
        animator.SetBool(hashIsGrounded, isGrounded);

        // 점프 입력을 감지하고, 땅에 있을 때만 Jump 트리거 발동
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            animator.SetTrigger(hashJump);
        }

        // 3. 공격 애니메이션 (Attack)
        // isAttacking 상태가 false에서 true로 바뀌는 순간에만 Attack 트리거 발동
        if (!wasAttacking && playerAction.isAttacking)
        {
            animator.SetTrigger(hashAttack);
        }
        wasAttacking = playerAction.isAttacking; // 현재 공격 상태를 다음 프레임을 위해 저장

        // 4. 방어 애니메이션 (IsGuarding)
        // isGuarding 상태를 그대로 애니메이터에 전달
        if(playerAction.isGuarding && !isGuarding)
        {
            animator.SetTrigger(hashGuardStart);
            isGuarding = true;
        }
        else if(!playerAction.isGuarding && isGuarding)
        {
            isGuarding = false;
        }
        animator.SetBool(hashIsGuarding, playerAction.isGuarding);
    }

    public void TriggerHit()
    {
        animator.SetTrigger(hashHit);
    }

    public void TriggerParrySuccess()
    {
        animator.SetTrigger(hashParrySuccess);
    }

    public void TriggerPerfectParrySuccess()
    {
        animator.SetTrigger(hashPerfectParrySuccess);
    }
    public void TriggerDie()
    {
        animator.SetTrigger(hashDie);
    }
}