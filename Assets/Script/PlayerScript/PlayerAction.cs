using UnityEngine;
using System.Collections;

public class PlayerAction : MonoBehaviour
{
    [Header("참조")]
    public GameObject attackPoint;
    public GameObject defensePoint;
    public Transform mainCamera;
    public ParticleSystem parryEffect; // 패링 파티클 효과
    public AudioSource parryAudioSource; // 패링 오디오 소스
    public AudioClip parrySound; // 패링 소리
    private PlayerAnimation playerAnimation;
    private PlayerController playerController; // PlayerController 참조 추가

    [Header("공격 설정")]
    public float attackDelay = 0.1f;
    public float attackDuration = 0.3f;
    public float attackCooldown = 1.0f;

    [Header("대쉬(회피) 설정")]
    public float dashSpeed = 20.0f;
    public float dashDuration = 0.2f;

    [Header("방어 설정")]
    public float guardReleaseDelay = 0.1f; // [추가] 방어 해제 후 유지 시간

    // --- 내부 상태 변수 ---
    public bool isAttacking = false;
    private float attackCooldownTimer = 0.0f;
    private Coroutine guardReleaseCoroutine; // [추가] 방어 해제 코루틴 저장용

    // --- 록온 참조 ---
    private ThirdPersonCamera mainCameraScript; // [추가] 카메라 스크립트 참조

    // --- 공개 상태 변수 (다른 스크립트가 참조) ---
    [HideInInspector]
    public bool IsDashing { get; private set; } = false;
    [HideInInspector]
    public Vector3 DashVelocity { get; private set; } = Vector3.zero;

    [HideInInspector]
    public bool isGuarding { get; private set; } = false; // [수정] public get, private set
    [HideInInspector]
    public float guardTimer { get; private set; } = 0.0f; // [추가] 현재 방어 타이머


    void Start()
    {
        if (mainCamera == null) mainCamera = Camera.main.transform;
        if (attackPoint) attackPoint.SetActive(false);
        if (defensePoint) defensePoint.SetActive(false);
        if (mainCamera != null)
        {
            mainCameraScript = mainCamera.GetComponent<ThirdPersonCamera>();
        }
        playerAnimation = GetComponentInChildren<PlayerAnimation>();
        playerController = GetComponent<PlayerController>(); // PlayerController 컴포넌트 가져오기

        // 오디오 소스가 할당되지 않았다면, 이 게임오브젝트에서 찾아보거나 추가합니다.
        if (parryAudioSource == null)
        {
            parryAudioSource = GetComponent<AudioSource>();
            if (parryAudioSource == null)
            {
                parryAudioSource = gameObject.AddComponent<AudioSource>();
            }
        }
    }

    void Update()
    {
        if (attackCooldownTimer > 0)
        {
            attackCooldownTimer -= Time.deltaTime;
        }

        // [추가] 방어 중일 때 타이머 증가
        if (isGuarding)
        {
            guardTimer += Time.deltaTime;
            if (mainCameraScript != null && mainCameraScript.IsLockedOn)
            {
                TurnPlayerToTarget(mainCameraScript.LockedTarget);
            }
        }

        if (IsDashing) return;

        // 방어 처리
        HandleGuard();
        if (isGuarding) return;

        // 공격/대쉬 처리
        HandleAttack();
        HandleDash();
    }

    // [수정] 새로운 방어 로직
    private void HandleGuard()
    {
        // 우클릭을 누르는 순간 (공격 중이 아닐 때)
        if (Input.GetMouseButtonDown(1) && !isAttacking)
        {
            // 만약 '방어 해제' 코루틴이 실행 중이었다면 중지 (즉시 다시 방어)
            if (mainCameraScript != null && mainCameraScript.IsLockedOn)
            {
                TurnPlayerToTarget(mainCameraScript.LockedTarget);
            }
            if (guardReleaseCoroutine != null)
            {
                StopCoroutine(guardReleaseCoroutine);
                guardReleaseCoroutine = null;
            }

            isGuarding = true;
            if (defensePoint) defensePoint.SetActive(true);
            guardTimer = 0.0f; // 타이머 시작
            // Debug.Log("방어 시작, 타이머 0.0");
        }

        // 우클릭을 떼는 순간
        if (Input.GetMouseButtonUp(1) && isGuarding)
        {
            // 즉시 방어를 해제하는 대신, 0.1초 뒤에 해제하는 코루틴 시작
            if (guardReleaseCoroutine == null)
            {
                guardReleaseCoroutine = StartCoroutine(GuardReleaseRoutine());
            }
        }
    }

    // [추가] 방어 해제 딜레이 코루틴
    IEnumerator GuardReleaseRoutine()
    {
        // Debug.Log("방어 버튼 해제됨. 0.1초 후 방어 종료.");
        yield return new WaitForSeconds(guardReleaseDelay); // (0.1초)

        isGuarding = false;
        if (defensePoint) defensePoint.SetActive(false);
        // guardTimer = 0.0f; // 타이머는 다음 방어 시작 시 초기화
        // Debug.Log($"방어 최종 종료. 총 방어 시간: {guardTimer}");

        guardReleaseCoroutine = null;
    }


    private void HandleAttack()
    {
        if (Input.GetMouseButtonDown(0) && attackCooldownTimer <= 0 && !isAttacking)
        {
            if (mainCameraScript != null && mainCameraScript.IsLockedOn)
            {
                TurnPlayerToTarget(mainCameraScript.LockedTarget);
            }
            StartCoroutine(AttackRoutine());
        }
    }

    private void HandleDash()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift) && !isAttacking)
        {
            StartCoroutine(DashRoutine());
        }
    }

    private void TurnPlayerToTarget(Transform targetToFace)
    {
        if (targetToFace == null) return;

        // 1. 타겟을 향하는 방향 벡터 계산 (수평으로만)
        Vector3 direction = (targetToFace.position - transform.position).normalized;
        direction.y = 0; // Y축(높이)은 무시

        // 2. 해당 방향을 바라보는 회전값(Quaternion) 계산
        Quaternion lookRotation = Quaternion.LookRotation(direction);

        // 3. 플레이어의 회전값을 즉시 변경
        transform.rotation = lookRotation;
    }

    IEnumerator AttackRoutine()
    {
        isAttacking = true;
        playerController.BlockMovementForAttack(0.7f); // 공격 시 이동 차단
        attackCooldownTimer = attackCooldown;
        yield return new WaitForSeconds(attackDelay);
        if (!IsDashing)
        {
            if (attackPoint) attackPoint.SetActive(true);
        }
        yield return new WaitForSeconds(attackDuration);
        if (attackPoint) attackPoint.SetActive(false);
        isAttacking = false;
    }

    IEnumerator DashRoutine()
    {
        IsDashing = true;
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        Vector3 inputDirection = new Vector3(horizontal, 0f, vertical).normalized;
        Vector3 dashDirection;
        if (inputDirection.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(inputDirection.x, inputDirection.z) * Mathf.Rad2Deg + mainCamera.eulerAngles.y;
            dashDirection = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
        }
        else
        {
            dashDirection = -mainCamera.forward;
            dashDirection.y = 0;
            dashDirection.Normalize();
        }
        DashVelocity = dashDirection.normalized * dashSpeed;
        yield return new WaitForSeconds(dashDuration);
        IsDashing = false;
        DashVelocity = Vector3.zero;
    }

    public void OnGuard()
    {

        playerAnimation.TriggerParrySuccess();
    }

    public void OnParrySuccess()
    {
        parryEffect.Play(); // 패링 파티클 효과 재생
        if (parryAudioSource != null && parrySound != null)
        {
            parryAudioSource.PlayOneShot(parrySound);
        }
        if (playerAnimation != null)
        {
            playerAnimation.TriggerPerfectParrySuccess();
        }
        Debug.Log("패링 성공!");
    }

    public void OnPerfectParrySuccess()
    {
        parryEffect.Play(); // 패링 파티클 효과 재생
        if (parryAudioSource != null && parrySound != null)
        {
            parryAudioSource.PlayOneShot(parrySound);
        }
        if (playerAnimation != null)
        {
            playerAnimation.TriggerPerfectParrySuccess();
        }
        Debug.Log("퍼펙트 패링 성공!");
    }
}