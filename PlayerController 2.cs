using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // --- public 변수: Unity 인스펙터 창에서 값을 쉽게 수정하기 위함 ---
    [Header("기본 설정")]
    public float moveSpeed = 7f; // 플레이어의 평소 이동 속도

    [Header("대시(회피) 설정")]
    public float dashSpeed = 25f;      // 대시(회피)할 때의 속도
    public float dashDuration = 0.15f;   // 대시가 지속되는 시간 (이 시간 동안 무적)
    public float dashCooldown = 0.8f;    // 대시를 다시 사용하기까지의 대기 시간

    [Header("플레이어 상태 (읽기 전용)")]
    public bool isMovable = true;     // 외부 스크립트에서 이 값을 바꿔 이동을 막을 수 있음
    public bool isInvincible = false; // 현재 무적 상태인지 외부에서 이 값으로 확인 가능함

    // --- private 변수: 이 스크립트 내부에서만 사용하는 변수 ---
    private Rigidbody2D rb;          // 물리 효과를 제어하기 위한 Rigidbody2D 컴포넌트
    private bool canDash = true;      // 대시 사용 가능 여부 (쿨타임 제어용)
    private bool isDashing = false;   // 현재 대시 중인지 상태를 저장함

    // --- 참조 변수: 다른 스크립트(컴포넌트)와 통신하기 위함 ---
    private InputHandler inputHandler; // 입력 신호를 받아오기 위한 InputHandler 스크립트 참조
    private Animator animator;
    private WeaponHandler weaponHandler;

    // 스크립트가 활성화될 때 한 번 호출됨. 주로 초기화에 사용.
    void Awake()
    {
        // 물리 계산을 위해 Rigidbody2D 컴포넌트를 미리 찾아 변수에 저장해둠 (성능 최적화)
        rb = GetComponent<Rigidbody2D>();
        // 입력 처리를 위해 같은 오브젝트에 있는 InputHandler 컴포넌트를 찾아 변수에 저장해둠
        inputHandler = GetComponent<InputHandler>();
        animator = GetComponent<Animator>();
    }

    // 매 프레임마다 호출됨. 주로 입력을 감지하는 데 사용.
    void Update()
    {
        // InputHandler로부터 '대시 키가 방금 눌렸는지'와 '대시가 사용 가능한 상태인지' 확인
        if (inputHandler.IsDashJustPressed && canDash)
        {
            // Dash 코루틴을 시작함
            StartCoroutine(Dash());
        }
    }

    // 고정된 시간 간격으로 호출됨. 물리 계산에 적합.
    void FixedUpdate()
{
    if (!isDashing && isMovable)
    {
        // 1. 물리 이동
        Vector2 worldMoveInput = inputHandler.MoveInput;
        rb.linearVelocity = worldMoveInput * moveSpeed;

        // 2. 애니메이터 속도 설정
        float moveSpeedValue = worldMoveInput.magnitude;
        animator.SetFloat("MoveSpeed", moveSpeedValue);
        animator.SetBool("IsMoving", moveSpeedValue > 0.01f);

        // 3. [!! 핵심 수정 !!]
        // 사격이나 스킬을 사용하고 있지 '않을' 때만 이동 방향으로 애니메이션을 설정
        if (!inputHandler.IsFirePressed && !inputHandler.IsSkillHeld)
        {
            // 이동 중일 때만 방향 갱신
            if (moveSpeedValue > 0.01f)
            {
                animator.SetFloat("MoveX", worldMoveInput.x);
                animator.SetFloat("MoveY", worldMoveInput.y);
            }
            // 멈췄을 때(Idle)는 아무것도 하지 않음 (이전 방향 유지)
        }
    }
    else if (!isDashing)
    {
        // 멈춤
        rb.linearVelocity = Vector2.zero;
        animator.SetFloat("MoveSpeed", 0f);
        animator.SetBool("IsMoving", false);
    }
}
    // 대시의 시작-지속-종료-쿨타임 과정을 순차적으로 처리하는 코루틴
    private IEnumerator Dash()
{
    canDash = false;
    isDashing = true;
    isMovable = false;
    isInvincible = true;

    animator.SetTrigger("Dash");

    Vector2 dashDirection = inputHandler.MoveInput != Vector2.zero ? inputHandler.MoveInput.normalized : (Vector2)transform.right;
    rb.linearVelocity = dashDirection * dashSpeed;

    // 대시 방향으로 애니메이터 즉시 설정
    animator.SetFloat("MoveX", dashDirection.x);
    animator.SetFloat("MoveY", dashDirection.y);

    yield return new WaitForSeconds(dashDuration);

    // ... (대시 종료 로직) ...
    isDashing = false;
    isMovable = true;
    isInvincible = false;
    rb.linearVelocity = Vector2.zero; 

    yield return new WaitForSeconds(dashCooldown);
    
    canDash = true;
}
}