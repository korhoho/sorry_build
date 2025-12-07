using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("기본 스탯")]
    public float speed;
    public float health;
    public float maxHealth;
    public int scoreValue = 10;

    [Header("참조")]
    public RuntimeAnimatorController[] animCon;
    public Rigidbody2D target;

    protected bool isLive;
    protected bool isAttacking;
    protected bool isDead;

    protected Rigidbody2D rigid;
    protected Animator anim;
    protected SpriteRenderer spriter;
    protected Collider2D coll;

    protected virtual void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriter = GetComponent<SpriteRenderer>();
        coll = GetComponent<Collider2D>();
    }

    protected virtual void FixedUpdate()
    {
        if (!isLive || isDead || target == null || isAttacking)
            return;

        Vector2 dirVec = target.position - rigid.position;
        Vector2 nextVec = dirVec.normalized * speed * Time.fixedDeltaTime;
        rigid.MovePosition(rigid.position + nextVec);

        // [수정] rigid.linearVelocity = Vector2.zero; 코드 삭제함 (보스 대쉬 허용)
    }

    protected virtual void LateUpdate()
    {
        if (!isLive || isDead || target == null) return;

        if (!isAttacking)
        {
            spriter.flipX = target.position.x < rigid.position.x;
        }

        // [핵심] 문워크 방지 및 Idle/Run 전환을 위한 Speed 신호 전달
        if (isAttacking)
        {
            anim.SetFloat("Speed", 0f); // 공격 중엔 멈춤 상태 유도
        }
        else
        {
            anim.SetFloat("Speed", speed); // 이동 상태 전달
        }
    }

    protected virtual void OnEnable()
    {
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null) target = playerObj.GetComponent<Rigidbody2D>();

        isLive = true;
        isAttacking = false;
        isDead = false;

        coll.enabled = true;
        rigid.simulated = true;


        health = maxHealth;
    }

    public void Init(SpawnData data)
    {
        anim.runtimeAnimatorController = animCon[data.spriteType];

        if (data.speed > 0) speed = data.speed;

        if (data.health > 0)
        {
            maxHealth = data.health;
            health = data.health;
        }
        else
        {
            health = maxHealth;
        }
    }

    public void Die(bool isSkillShot)
    {
        if (isDead) return;

        isDead = true;

        if (GameManager.instance != null) GameManager.instance.AddScore(scoreValue);
        if (!isSkillShot && target != null)
        {
            PlayerSkills skills = target.GetComponent<PlayerSkills>();
            if (skills != null) skills.OnEnemyKilled(false);
        }

        coll.enabled = false;
        rigid.linearVelocity = Vector2.zero;
        anim.SetTrigger("Dead");

        StartCoroutine(DeadRoutine());
    }

    IEnumerator DeadRoutine()
    {
        yield return new WaitForSeconds(1.5f);
        gameObject.SetActive(false);
    }
}