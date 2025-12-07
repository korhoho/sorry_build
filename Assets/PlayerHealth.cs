using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 3;
    private int currentHealth;
    private bool isDead = false; // 중복 사망 방지 플래그

    [Header("UI 연결")]
    public Slider healthSlider;
    
    // 내부 참조 변수
    private PlayerController playerController;
    private Animator animator; 

    void Awake()
    {
        playerController = GetComponent<PlayerController>();
        animator = GetComponent<Animator>(); 
    }

    void Start()
    {
        currentHealth = maxHealth;
        isDead = false;

        // 슬라이더 초기화
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

    public void TakeDamage(int damage)
    {
        // 1. 이미 죽었거나, 2. 컨트롤러가 무적 상태라면 데미지 무시
        if (isDead || (playerController != null && playerController.isInvincible)) 
        {
            return;
        }

        currentHealth -= damage;
        // Debug.Log("Current Health: " + currentHealth);

        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log("플레이어 사망!");

        // 1. 플레이어 조작 차단 및 완전 무적 설정 (추가 피격 방지)
        if (playerController != null)
        {
            playerController.isMovable = false;
            playerController.isInvincible = true; 
            
            // 미끄러짐 방지를 위해 속도 0으로 고정
            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            if(rb != null) rb.linearVelocity = Vector2.zero;
        }

        // 2. 죽는 애니메이션 재생 (마지막 바라보는 방향 유지됨)
        if (animator != null)
        {
            animator.SetTrigger("Die");
        }

        // 3. 연출을 보여주기 위해 잠시 대기 후 게임오버 처리
        StartCoroutine(DeathSequence());
    }

    IEnumerator DeathSequence()
    {
        // 죽는 모션이 충분히 보일 시간 (약 1.5초)
        yield return new WaitForSeconds(1.5f); 

        // 4. 게임오버 호출
        if (GameManager.instance != null)
        {
            GameManager.instance.GameOver();
        }

        // 5. 플레이어 비활성화
        gameObject.SetActive(false);
    }
}