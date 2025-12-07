using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossMelee : Enemy
{
    [Header("보스 기본 공격 설정")]
    public float attackRange = 1.5f;   // 공격 사거리
    public float attackRate = 1.0f;    // 공격 쿨타임
    public int damage = 1;

    [Header("대쉬 스킬 설정")]
    public float dashMaxRange = 8.0f;    // 대쉬를 시도할 수 있는 최대 거리
    public float dashSpeed = 15.0f;
    public float dashDuration = 0.5f;    // 대쉬 최대 지속 시간
    public float dashCooldown = 3.0f;

    bool isDashing = false;
    float lastDashTime = -10f;

    protected override void Awake()
    {
        base.Awake();
        scoreValue = 20;
    }

    protected override void FixedUpdate()
    {
        if (!isLive || target == null || isAttacking || isDashing)
            return;

        // 거리 계산 (Vector2 변환으로 모호함 방지)
        Vector2 myPos = (Vector2)transform.position;
        float distance = Vector2.Distance(target.position, myPos);

        // --- [수정된 대쉬 발동 조건] ---
        // 1. 쿨타임이 됐고
        // 2. 플레이어가 대쉬 최대 사거리(dashMaxRange) 안으로 들어왔으며
        // 3. 동시에 최소 거리(최대 사거리의 0.25배) 이상 떨어져 있을 때
        float minDashCondition = dashMaxRange * 0.25f;

        bool canDash = (Time.time >= lastDashTime + dashCooldown)
                       && (distance <= dashMaxRange)
                       && (distance >= minDashCondition);

        if (canDash)
        {
            StartCoroutine(DashRoutine());
        }
        else if (distance <= attackRange)
        {
            StartCoroutine(AttackRoutine());
        }
        else
        {
            base.FixedUpdate(); // 평소에는 걸어서 추격
        }
    }

    IEnumerator DashRoutine()
    {
        isDashing = true;
        anim.SetTrigger("Dash");

        Vector2 startPos = (Vector2)transform.position;
        Vector2 dir = (target.position - startPos).normalized;

        float timer = 0;

        // --- [수정된 대쉬 이동 로직] ---
        while (timer < dashDuration)
        {
            // 실시간으로 플레이어와의 거리 체크
            float currentDist = Vector2.Distance(target.position, (Vector2)transform.position);

            // [핵심] 대쉬 중이라도 공격 사거리 안에 들어오면 즉시 정지!
            if (currentDist <= attackRange)
            {
                break; // 루프 탈출 -> 바로 공격으로 넘어감
            }

            // 이동 계속
            rigid.linearVelocity = dir * dashSpeed;

            timer += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        // 대쉬 끝 (혹은 중단)
        rigid.linearVelocity = Vector2.zero;
        isDashing = false;
        lastDashTime = Time.time;

        // 대쉬가 끝나거나 멈췄으니 바로 공격 시도
        StartCoroutine(AttackRoutine());
    }

    IEnumerator AttackRoutine()
    {
        isAttacking = true;
        rigid.constraints = RigidbodyConstraints2D.FreezeAll;
        rigid.linearVelocity = Vector2.zero;

        anim.SetTrigger("Attack");

        yield return new WaitForSeconds(0.5f); // 선딜레이

        // 공격 판정 (보정치 +0.5f로 약간 넉넉하게)
        if (target != null && Vector2.Distance(target.position, (Vector2)transform.position) <= attackRange + 0.5f)
        {
            PlayerHealth playerHealth = target.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
        }

        yield return new WaitForSeconds(attackRate - 0.5f);
        isAttacking = false;
    }
}