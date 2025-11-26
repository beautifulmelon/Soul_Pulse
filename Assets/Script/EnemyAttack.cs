using UnityEngine;
using System.Collections;

public class EnemyAttack : MonoBehaviour
{
    [Header("참조")]
    public GameObject attackPoint;

    [Header("공격 설정")]
    public float attackDelay = 0.05f; // [추가] 적의 공격 선딜레이
    public float attackDuration = 0.3f;

    private bool isAttacking = false;

    void Start()
    {
        if (attackPoint)
        {
            attackPoint.SetActive(false);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (!isAttacking)
            {
                PerformAttack();
            }
        }
    }

    public void PerformAttack()
    {
        StartCoroutine(AttackRoutine());
    }

    IEnumerator AttackRoutine()
    {
        isAttacking = true;

        // [추가] 1. 공격 선딜레이 (0.05초)
        yield return new WaitForSeconds(attackDelay);

        // 2. 공격 판정 활성화
        if (attackPoint)
        {
            attackPoint.SetActive(true);
        }
        // Debug.Log("적 공격!");

        // 3. 공격 판정 유지 시간
        yield return new WaitForSeconds(attackDuration);

        // 4. 공격 판정 비활성화
        if (attackPoint)
        {
            attackPoint.SetActive(false);
        }
        
        isAttacking = false;
    }
}