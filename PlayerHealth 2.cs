using UnityEngine;
using UnityEngine.UI; // [추가] UI 컴포넌트(Slider)를 사용하기 위해 필요합니다.

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 3;
    private int currentHealth;

    public Slider healthSlider; // [추가] HealthBar 슬라이더를 연결할 변수

    void Start()
    {
        currentHealth = maxHealth;

        // [추가] HealthBar의 최대값과 현재값을 초기화합니다.
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

    // 데미지를 받는 함수
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log("Player Health: " + currentHealth);

        // [추가] 체력이 변할 때마다 HealthBar의 값도 갱신합니다.
        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // 죽었을 때 호출될 함수
    void Die()
    {
        Debug.Log("Player Died! Attempting to call GameOver...");
        if (GameManager.instance != null)
        {
            GameManager.instance.GameOver();
        }
        gameObject.SetActive(false);
    }
}