using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int scoreValue = 1; // 이 적을 처치했을 때 얻는 점수

    // 적이 파괴될 때 호출되는 함수
    public void Die(bool isSkillKill = false) // [수정 1] isSkillKill 인자를 받도록 변경
    {
        if (GameManager.instance != null)
        {
            GameManager.instance.AddScore(scoreValue);
        }

        // [수정 2] PlayerSkills를 찾아 OnEnemyKilled를 호출 (데드아이 스택용)
        PlayerSkills playerSkills = FindFirstObjectByType<PlayerSkills>();
        if (playerSkills != null)
        {
            playerSkills.OnEnemyKilled(isSkillKill);
        }

        Destroy(gameObject);
    }
    // --- [추가] 다른 오브젝트와 물리적으로 부딪혔을 때 호출되는 함수 ---
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // 부딪힌 오브젝트의 태그가 "Player"인지 확인
        if (collision.gameObject.CompareTag("Player"))
        {
            // PlayerMovement 스크립트를 가져와서 데미지를 줌
            PlayerHealth player = collision.gameObject.GetComponent<PlayerHealth>();
            if (player != null)
            {
                player.TakeDamage(1); // 1의 데미지를 입힘
            }
        }
    }
}