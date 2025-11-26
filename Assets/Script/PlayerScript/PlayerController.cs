using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("플레이어 설정")]
    public float moveSpeed = 6.0f;     // 이동 속도
    public float jumpHeight = 1.5f;    // [추가] 점프 높이
    public float rotationSmoothTime = 0.1f; // 회전 부드러움 정도
    private float rotationSmoothVelocity; // 내부 계산용 변
    private float attackMovementBlockTimer = 0f; // 공격 후 이동 불가 타이머

    [Header("중력 설정")]
    public float gravity = -9.81f;     // 중력값
    private Vector3 verticalVelocity;     // 수직 속도 (중력 적용용)

    [Header("참조")]
    public Transform mainCamera; // 카메라의 Transform (시점의 기준)
    private CharacterController controller;
    private PlayerAction playerAction;

    void Start()
    {
        // CharacterController 컴포넌트를 가져옴
        controller = GetComponent<CharacterController>();
        playerAction = GetComponent<PlayerAction>();

        // 카메라 태그로 자동 검색 (인스펙터에서 할당 안 했을 경우)
        if (mainCamera == null)
        {
            mainCamera = Camera.main.transform;
        }
        if (playerAction.mainCamera == null)
        {
            playerAction.mainCamera = this.mainCamera;
        }
    }

    void Update()
    {
        // 공격 후 이동 불가 타이머 감소
        if (attackMovementBlockTimer > 0)
        {
            attackMovementBlockTimer -= Time.deltaTime;
        }

        // 1. 중력 및 땅 감지 처리
        HandleGravityAndGroundCheck();

        // 2. 점프 처리
        if (!playerAction.IsDashing)
        {
            HandleJump();
        }

        // 3. 입력 받기
        float horizontal = Input.GetAxisRaw("Horizontal"); // A, D
        float vertical = Input.GetAxisRaw("Vertical");     // W, S
        Vector3 inputDirection = new Vector3(horizontal, 0f, vertical).normalized;

        // 4. 이동 및 회전 처리
        Vector3 move = Vector3.zero; // [수정] 이동 벡터 초기화

        if (playerAction.IsDashing)
        {
            // 대쉬 중일 때는 PlayerAction이 제공하는 속도로 이동
            move = playerAction.DashVelocity;

            // (선택사항) 대쉬 방향으로 캐릭터 즉시 회전
            /*if (move.magnitude > 0.1f)
            {
                // Y축(수직)은 바라보지 않도록 방향을 수평으로 고정
                Vector3 lookDir = new Vector3(move.x, 0, move.z);
                transform.rotation = Quaternion.LookRotation(lookDir.normalized);
            }
            */
        }
        
        else if (inputDirection.magnitude >= 0.1f && !playerAction.isAttacking && attackMovementBlockTimer <= 0)
        {
            // (기존 WASD 이동 로직)
            float targetAngle = Mathf.Atan2(inputDirection.x, inputDirection.z) * Mathf.Rad2Deg + mainCamera.eulerAngles.y;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref rotationSmoothVelocity, rotationSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);
            Vector3 moveDirection = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            move = moveDirection.normalized * moveSpeed;
        }

        // 5. 최종 이동 적용 (수평 이동 + 수직 이동)
        move.y = verticalVelocity.y; // 중력/점프 속도 적용
        controller.Move(move * Time.deltaTime);
    }

    // [수정] 함수 이름 변경 및 로직 수정
    void HandleGravityAndGroundCheck()
    {
        // CharacterController가 땅에 닿아있는지 확인
        if (controller.isGrounded && verticalVelocity.y < 0)
        {
            // 땅에 붙어있을 때 (경사로 등에서 뜨는 것을 방지)
            // 중력이 계속 누적되는 것을 막고, 점프 준비 상태로 만듦
            verticalVelocity.y = -2f;
        }

        // 중력 가속도 적용 (땅에 있든 공중에 있든 항상 적용)
        verticalVelocity.y += gravity * Time.deltaTime;
    }

    // [추가] 점프를 처리하는 함수
    void HandleJump()
    {
        // "Jump" 입력 (기본값: Spacebar)을 감지하고, 땅에 있을 때만 실행
        if (Input.GetButtonDown("Jump") && controller.isGrounded)
        {
            // 점프 실행: v = sqrt(h * -2 * g) 공식 사용
            // (물리 공식에 따라 필요한 수직 속도를 계산)
            verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }

    public void BlockMovementForAttack(float duration)
    {
        attackMovementBlockTimer = duration;
    }
}