using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("타겟")]
    public Transform target; // 플레이어
    public Vector3 targetOffset = new Vector3(0, 2, 0); // 타겟 오프셋

    [Header("궤도(Orbit) 설정")]
    public float distance = 5.0f;
    public float xSpeed = 120.0f;
    public float ySpeed = 120.0f;
    public float yMinLimit = -20f;
    public float yMaxLimit = 80f;
    public float rotationSmoothTime = 0.1f;

    [Header("록온(Lock-On) 설정")]
    public LayerMask enemyLayer; // "Enemy" 레이어를 지정해야 합니다.
    public float lockOnRange = 15f; // 록온 시도 최대 거리
    public float lockOnSphereRadius = 2f; // 록온 판정 범위 (반경)
    public float lockOnBreakDistance = 20f; // 록온이 풀리는 최대 거리
    public float lockOnSlerpSpeed = 5.0f; // 록온 시 카메라 회전 속도

    // --- 내부 변수 ---
    private float x = 0.0f;
    private float y = 0.0f;
    private Vector3 rotationVelocity;
    private Vector3 currentRotation;

    // --- 록온 상태 변수 ---
    private bool isLockedOn = false;
    private Transform lockedTarget = null;

    // --- 다른 스크립트가 참조할 공개 프로퍼티 ---
    public bool IsLockedOn => isLockedOn;
    public Transform LockedTarget => lockedTarget;


    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Vector3 angles = transform.eulerAngles;
        x = angles.y;
        y = angles.x;
    }

    void Update()
    {
        // 마우스 가운데 버튼 (휠 클릭) 처리
        HandleLockOnInput();
        // 마우스 휠을 통한 줌 인/아웃 처리
        HandleZoomInput();
    }

    void LateUpdate()
    {
        if (!target) return; // 플레이어 타겟이 없으면 중단

        if (isLockedOn && lockedTarget)
        {
            // 1. 록온 상태일 때의 카메라 처리
            HandleLockOnCamera();
        }
        else
        {
            // 2. 평소 (궤도) 카메라 처리
            HandleOrbitCamera();
        }
    }

    // --- 입력 처리 ---

    private void HandleLockOnInput()
    {
        // 마우스 휠 클릭
        if (Input.GetMouseButtonDown(2)) 
        {
            if (isLockedOn)
            {
                // 1. 록온 상태 -> 록온 해제
                ClearLockOn();
            }
            else
            {
                // 2. 일반 상태 -> 록온 시도
                AttemptLockOn();
            }
        }
    }

    // --- 카메라 로직 ---

    // 록온 상태일 때의 카메라 로직
    private void HandleLockOnCamera()
    {
        // 록온 대상이 사라졌거나(예: 죽음) 너무 멀어지면 록온 해제
        if (lockedTarget == null || Vector3.Distance(target.position, lockedTarget.position) > lockOnBreakDistance)
        {
            ClearLockOn();
            return;
        }

        // 유저 요청: 록온 대상과의 거리에 따라 바라보는 지점의 Y 오프셋 조절
        float currentDistance = Vector3.Distance(target.position, lockedTarget.transform.position);
        float lookAtOffsetY;
        const float maxLookAtOffsetY = -3f;  // 기본 Y 오프셋 (멀리 있을 때)
        const float minLookAtOffsetY = 2.5f;   // 최소 Y 오프셋 (가까이 있을 때)
        const float distanceThreshold = 10f;  // Y 조절이 시작되는 거리

        if (currentDistance > distanceThreshold)
        {
            lookAtOffsetY = maxLookAtOffsetY;
        }
        else
        {
            // 거리가 0~3f 사이일 때, minLookAtOffsetY~maxLookAtOffsetY 사이로 보간
            lookAtOffsetY = Mathf.Lerp(minLookAtOffsetY, maxLookAtOffsetY, currentDistance / distanceThreshold);
        }

        // 1. 카메라 회전: 동적으로 계산된 Y 오프셋을 사용하여 록온 타겟을 부드럽게 바라보도록
        Vector3 lookAtPoint = lockedTarget.position + new Vector3(0, lookAtOffsetY, 0);
        Quaternion targetRotation = Quaternion.LookRotation(lookAtPoint - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * lockOnSlerpSpeed);

        // 2. 카메라 위치: 플레이어('target')의 뒤쪽 'distance'만큼
        // 이 부분은 원래 로직을 유지합니다.
        Vector3 targetPosition = (target.position + targetOffset) - (transform.forward * distance);
        transform.position = targetPosition;
    }

    // 평상시 궤도 카메라 로직 (기존 LateUpdate 내용)
    private void HandleOrbitCamera()
    {
        // 1. 마우스 입력 (록온 상태가 아닐 때만)
        x += Input.GetAxis("Mouse X") * xSpeed * Time.deltaTime;
        y -= Input.GetAxis("Mouse Y") * ySpeed * Time.deltaTime;
        y = ClampAngle(y, yMinLimit, yMaxLimit);

        // 2. 부드러운 회전값 계산
        currentRotation = Vector3.SmoothDamp(currentRotation, new Vector3(y, x), ref rotationVelocity, rotationSmoothTime);
        transform.rotation = Quaternion.Euler(currentRotation.x, currentRotation.y, 0);

        // 3. 카메라 위치 계산
        Vector3 targetPosition = (target.position + targetOffset) - (transform.forward * distance);
        transform.position = targetPosition;
    }

    // --- 록온 기능 함수 ---

    // 록온을 시도하는 함수
    private void AttemptLockOn()
    {
        // 카메라 시점(transform.position)에서 카메라 정면(transform.forward)으로 스피어 캐스트 발사
        if (Physics.SphereCast(transform.position, lockOnSphereRadius, transform.forward, out RaycastHit hit, lockOnRange, enemyLayer))
        {
            // "Enemy" 레이어를 가진 물체(적)가 감지됨
            SetLockOn(hit.transform);
        }
        else
        {
            // 2. 적이 없음: 카메라를 플레이어 뒤로 리셋
            ResetCameraToPlayer();
        }
    }

    // 록온 상태로 설정
    private void SetLockOn(Transform newTarget)
    {
        isLockedOn = true;
        lockedTarget = newTarget;
        // Debug.Log("록온: " + newTarget.name);
    }

    // 록온 해제
    private void ClearLockOn()
    {
        isLockedOn = false;
        lockedTarget = null;

        // 중요: 록온이 풀린 순간의 카메라 각도를
        // 궤도 카메라의 x, y 변수에 다시 할당하여 'snap' 현상을 방지
        Vector3 angles = transform.eulerAngles;
        x = angles.y;
        y = angles.x;
        currentRotation = new Vector3(y, x); // 스무딩 값도 리셋
        // Debug.Log("록온 해제");
    }

    // (요청 1) 적이 없을 때 카메라를 플레이어 방향으로 정렬
    private void ResetCameraToPlayer()
    {
        // 궤도 카메라의 좌우(x) 각도를 플레이어의 현재 Y축 방향으로 설정
        x = target.eulerAngles.y;
        
        // y (상하) 각도는 기존 값을 유지하거나, 기본값으로 리셋할 수 있습니다.
        // y = 20f; // 예: 기본 각도로 리셋
        
        currentRotation.y = x; // 스무딩 변수에도 반영
        // Debug.Log("카메라 리셋");
    }

    // 각도 제한 헬퍼 함수
    public static float ClampAngle(float angle, float min, float max)
    {
        if (angle < -360F) angle += 360F;
        if (angle > 360F) angle -= 360F;
        return Mathf.Clamp(angle, min, max);
    }

    private void HandleZoomInput()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0f)
        {
            distance = Mathf.Clamp(distance - scroll, 2f, 5f);
        }
    }
}