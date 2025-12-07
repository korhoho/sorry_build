using System.Collections;
using UnityEngine;

public class Melee : Enemy
{
    [Header("근접 공격 설정")]
    public float attackRange = 1.2f;
    public float attackRate = 1.0f;
    public int damage = 1;

    protected override void FixedUpdate()
    {
        if (!isLive || target == null || isAttacking) return;

        float distance = Vector2.Distance(target.position, transform.position);

        if (distance <= attackRange)
        {
            StartCoroutine(AttackRoutine());
        }
        else
        {
            base.FixedUpdate();
        }
    }

    IEnumerator AttackRoutine()
    {
        isAttacking = true;

        // [추가] 공격 중 밀림 방지: 위치 잠금
        rigid.constraints = RigidbodyConstraints2D.FreezeAll;
        rigid.linearVelocity = Vector2.zero; // 혹시 모를 관성 제거

        anim.SetTrigger("Attack");

        yield return new WaitForSeconds(0.4f);

        if (target != null && Vector2.Distance(target.position, transform.position) <= attackRange)
        {
            PlayerHealth playerHealth = target.GetComponent<PlayerHealth>();
            if (playerHealth != null) playerHealth.TakeDamage(damage);
        }

        yield return new WaitForSeconds(attackRate - 0.4f);

        // [추가] 공격 끝: 위치 잠금 해제
        rigid.constraints = RigidbodyConstraints2D.FreezeRotation; // 회전만 잠금 유지
        isAttacking = false;
    }
}