using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement; 

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    
    [Header("UI References")] // [추가] 인스펙터를 정리하기 위해 헤더 추가
    public TextMeshProUGUI scoreText;
    public GameObject gameOverUI; 
    public TextMeshProUGUI timerText; // [추가] Timertext UI를 연결할 변수

    [Header("Game State")] // [추가]
    private int score = 0;
    private float elapsedTime = 0f;    // [추가] 게임 시간을 추적할 변수
    private bool isGameOver = false; // [추가] 게임 오버 상태를 확인

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        isGameOver = false; // [추가]
        Time.timeScale = 1f; // [추가] 게임 시작 시 시간 정지 해제
        
        UpdateScoreText();
        
        if (gameOverUI != null)
        {
            gameOverUI.SetActive(false);
        }

        // [추가] 타이머 초기화
        elapsedTime = 0f;
        UpdateTimerText(); 
    }

    // [추가] 타이머는 Update에서 매 프레임 갱신
    void Update()
    {
        // 게임 오버 상태가 아닐 때만 시간이 흐름
        if (!isGameOver)
        {
            elapsedTime += Time.deltaTime; 
            UpdateTimerText();
        }
    }

    public void AddScore(int amount)
    {
        if (isGameOver) return; // [추가] 게임 오버 시 점수 획득 방지
        score += amount;
        UpdateScoreText();
    }

    void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }

    // [추가] 타이머 UI를 00:00 형식으로 업데이트하는 함수
    void UpdateTimerText()
    {
        if (timerText != null)
        {
            // elapsedTime (초)을 분과 초로 변환
            float minutes = Mathf.FloorToInt(elapsedTime / 60);
            float seconds = Mathf.FloorToInt(elapsedTime % 60);
            
            // "00:00" 형식으로 텍스트를 설정
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }

    public void GameOver()
    {
        if (isGameOver) return; // [추가] 게임 오버 중복 호출 방지

        Debug.Log("GameOver function in GameManager was called!");
        isGameOver = true; // [추가]
        
        if (gameOverUI != null)
        {
            gameOverUI.SetActive(true);
        }
        Time.timeScale = 0f; // 게임 시간을 멈춤 (이 코드 덕분에 Update의 타이머도 멈춤)
    }

   
    public void RestartGame()
    {
        // 멈췄던 게임 시간을 다시 흐르게 함
        Time.timeScale = 1f;
        // 현재 활성화된 씬을 다시 로드함
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}