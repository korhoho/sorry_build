using System.Collections;
using UnityEngine;

public class BossRange : Enemy
{
    [Header("보스 원거리 공격 설정")]
    public float stopDistance = 7.0f;
    public float attackRate = 2.0f;
    public float spreadAngle = 15.0f;
    public GameObject projectilePrefab;

    protected override void Awake()
    {
        base.Awake();
        scoreValue = 20;
    }

    protected override void FixedUpdate()
    {
        if (!isLive || target == null || isAttacking)
            return;

        float distance = Vector2.Distance(target.position, (Vector2)transform.position);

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
        rigid.constraints = RigidbodyConstraints2D.FreezeAll;
        rigid.linearVelocity = Vector2.zero;

        anim.SetTrigger("Attack");

        yield return new WaitForSeconds(0.5f);

        if (target != null)
        {
            Vector2 myPos = (Vector2)transform.position;
            Vector2 dir = target.position - myPos;

            float baseAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            for (int i = -1; i <= 1; i++)
            {
                float currentAngle = baseAngle + (i * spreadAngle);
                Quaternion rotation = Quaternion.AngleAxis(currentAngle, Vector3.forward);

                GameObject bullet = Instantiate(projectilePrefab, transform.position, rotation);

                Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    // 투사체 생성 시의 회전각(rotation)을 기준으로 앞쪽 방향 계산
                    Vector2 fireDir = rotation * Vector2.right;
                    rb.linearVelocity = fireDir * 7f;
                }

                EnemyProjectile projData = bullet.GetComponent<EnemyProjectile>();
                if (projData != null)
                {
                    projData.damage = 1;
                }
            }
        }

        yield return new WaitForSeconds(attackRate - 0.5f);
        rigid.constraints = RigidbodyConstraints2D.FreezeRotation;
        isAttacking = false;
    }
}