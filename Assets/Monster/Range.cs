using System.Collections;
using UnityEngine;

public class Range : Enemy
{
    [Header("원거리 공격 설정")]
    public float stopDistance = 7.0f;
    public float attackRate = 2.0f;
    public GameObject bulletPrefab;

    protected override void FixedUpdate()
    {
        if (!isLive || target == null || isAttacking) return;

        float distance = Vector2.Distance(target.position, transform.position);

        if (distance <= stopDistance)
        {
            StartCoroutine(FireRoutine());
        }
        else
        {
            base.FixedUpdate();
        }
    }

    IEnumerator FireRoutine()
    {
        isAttacking = true;

        // [추가] 사격 중 밀림 방지: 위치 잠금
        rigid.constraints = RigidbodyConstraints2D.FreezeAll;
        rigid.linearVelocity = Vector2.zero;

        anim.SetTrigger("Attack");

        yield return new WaitForSeconds(0.3f);

        if (target != null)
        {
            Vector2 myPos = (Vector2)transform.position;
            Vector2 dir = target.position - myPos;

            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.forward);

            Instantiate(bulletPrefab, transform.position, rotation);
        }

        yield return new WaitForSeconds(attackRate - 0.3f);

        // [추가] 공격 끝: 위치 잠금 해제
        rigid.constraints = RigidbodyConstraints2D.FreezeRotation;
        isAttacking = false;
    }
}