using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 35f;
    public float lifeTime = 2f;
    public int damage = 1; // [추가] 데미지 변수 명시

    public bool isSkillShot = false;

    void Start()
    {
        // 총알이 물리 엔진(중력 등)의 영향을 받지 않도록 안전장치
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.gravityScale = 0;
            rb.linearVelocity = Vector2.zero; // Unity 6 (구버전은 velocity)
        }

        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        // 스킬샷일 때는 시간 정지(TimeScale 0)에도 움직이도록 unscaledDeltaTime 사용
        float deltaTime = isSkillShot ? Time.unscaledDeltaTime : Time.deltaTime;
        transform.Translate(Vector3.right * speed * deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // [핵심 1] 재배치 영역(Area), 플레이어, 바닥은 무시하고 통과
        if (other.CompareTag("Area") || other.CompareTag("Player") || other.CompareTag("Ground"))
            return;

        // 1. 적과 충돌 시
        if (other.CompareTag("Enemy"))
        {
            // Enemy 클래스 가져오기 (Melee, Range 모두 Enemy를 상속받았으므로 이걸로 됨)
            Enemy enemy = other.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.Die(isSkillShot); // 사망 처리
            }

            // [핵심 2] 스킬샷(관통)이면 총알을 파괴하지 않고 함수 종료
            if (isSkillShot)
            {
                return;
            }
        }

        // 2. 적이 아니거나(벽 등), 관통탄이 아니면 파괴
        Destroy(gameObject);
    }
}