using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("기본 설정")]
    public float moveSpeed = 7f; 

    [Header("장전 패널티 설정")]
    [Range(0.1f, 1.0f)] public float reloadSpeedFactor = 0.5f; 

    [Header("대시(회피) 설정")]
    public float dashSpeed = 25f;      
    public float dashDuration = 0.15f;   
    public float dashCooldown = 0.8f;    

    [Header("오디오")] 
    public AudioClip dashSound; 
    public AudioClip footstepSound; 
    [Range(0f, 1f)] public float footstepVolume = 0.5f; 
    [Range(0.1f, 1.0f)] public float stepRate = 0.5f;   

    [Header("상태")]
    public bool isMovable = true;     
    public bool isInvincible = false; 

    private Rigidbody2D rb;          
    private bool canDash = true;      
    private bool isDashing = false;   
    
    private float nextStepTime = 0f;
    private AudioSource audioSource; 
    private InputHandler inputHandler; 
    private Animator animator;
    private WeaponHandler weaponHandler;

    // [수정] 레이어 번호를 저장할 변수 2개
    private int playerLayer;
    private int enemyLayerIndex = -1;   // "Enemy" 레이어 번호
    private int monsterLayerIndex = -1; // "Monster" 레이어 번호

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        inputHandler = GetComponent<InputHandler>();
        animator = GetComponent<Animator>();
        weaponHandler = GetComponent<WeaponHandler>();
        
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();

        // 1. 플레이어 레이어 찾기
        playerLayer = gameObject.layer;

        // 2. "Enemy"와 "Monster" 레이어 번호를 모두 찾습니다.
        enemyLayerIndex = LayerMask.NameToLayer("Enemy");
        monsterLayerIndex = LayerMask.NameToLayer("Monster");
        
        if (enemyLayerIndex == -1 && monsterLayerIndex == -1)
        {
            Debug.LogWarning("주의: 'Enemy'도 'Monster'도 레이어에 없습니다! 대시 통과가 작동하지 않을 수 있습니다.");
        }
    }

    void Update()
    {
        if (inputHandler.IsDashJustPressed && canDash)
        {
            StartCoroutine(Dash());
        }
    }

    void FixedUpdate()
    {
        if (!isDashing && isMovable)
        {
            Vector2 worldMoveInput = inputHandler.MoveInput;
            
            float currentSpeed = moveSpeed;
            if (weaponHandler != null && weaponHandler.isReloading)
            {
                currentSpeed *= reloadSpeedFactor;
            }

            rb.linearVelocity = worldMoveInput * currentSpeed;

            float moveSpeedValue = worldMoveInput.magnitude;
            animator.SetFloat("MoveSpeed", moveSpeedValue);
            animator.SetBool("IsMoving", moveSpeedValue > 0.01f);

            if (moveSpeedValue > 0.1f && Time.time >= nextStepTime)
            {
                PlayFootstep();
                nextStepTime = Time.time + stepRate; 
            }

            bool isCurrentlyShooting = animator.GetCurrentAnimatorStateInfo(0).IsName("Shooting");
            if (!isCurrentlyShooting && !inputHandler.IsSkillHeld)
            {
                if (moveSpeedValue > 0.01f) 
                {
                    animator.SetFloat("MoveX", worldMoveInput.x);
                    animator.SetFloat("MoveY", worldMoveInput.y);
                }
            }
        }
        else if (!isDashing) 
        {
            rb.linearVelocity = Vector2.zero;
            animator.SetFloat("MoveSpeed", 0f);
            animator.SetBool("IsMoving", false);
        }
    }

    void PlayFootstep()
    {
        if (footstepSound != null && audioSource != null)
        {
            audioSource.pitch = Random.Range(0.95f, 1.05f);
            float randomVolume = footstepVolume * Random.Range(0.8f, 1.0f);
            audioSource.PlayOneShot(footstepSound, randomVolume);
        }
    }

    private IEnumerator Dash()
    {
        canDash = false;
        isDashing = true;
        isMovable = false;
        isInvincible = true; 

        // [핵심 수정] 존재하는 모든 적 레이어와 충돌 무시
        if (enemyLayerIndex != -1) 
            Physics2D.IgnoreLayerCollision(playerLayer, enemyLayerIndex, true);
        
        if (monsterLayerIndex != -1) 
            Physics2D.IgnoreLayerCollision(playerLayer, monsterLayerIndex, true);

        if (dashSound != null && audioSource != null) 
        {
            audioSource.pitch = 1.0f; 
            audioSource.PlayOneShot(dashSound);
        }

        animator.SetTrigger("Dash");

        Vector2 dashDirection = inputHandler.MoveInput != Vector2.zero ? inputHandler.MoveInput.normalized : (Vector2)transform.right;
        rb.linearVelocity = dashDirection * dashSpeed;

        animator.SetFloat("MoveX", dashDirection.x);
        animator.SetFloat("MoveY", dashDirection.y);

        yield return new WaitForSeconds(dashDuration);

        // [핵심 수정] 충돌 무시 해제 (원상복구)
        if (enemyLayerIndex != -1) 
            Physics2D.IgnoreLayerCollision(playerLayer, enemyLayerIndex, false);
            
        if (monsterLayerIndex != -1) 
            Physics2D.IgnoreLayerCollision(playerLayer, monsterLayerIndex, false);

        isDashing = false;
        isMovable = true;
        isInvincible = false; 
        rb.linearVelocity = Vector2.zero; 

        yield return new WaitForSeconds(dashCooldown);
        
        canDash = true;
    }
}