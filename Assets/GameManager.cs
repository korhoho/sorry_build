using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement; 

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Game Object References")]
    public PlayerController player;  // 스포너 플레이어 유지를 위한 설정
    public PoolManager pool;  // 

    [Header("UI References (In-Game)")]
    public TextMeshProUGUI scoreText; // 게임 중 상단 점수
    public TextMeshProUGUI timerText; // 게임 중 상단 시간
    public GameObject gameOverUI;     // 게임오버 패널 오브젝트
    
    [Header("UI References (Game Over)")]
    public TextMeshProUGUI finalScoreText; // [추가] 결과창 점수
    public TextMeshProUGUI finalTimeText;  // [추가] 결과창 시간

    [Header("Cursor Settings")]
    public Texture2D cursorTexture; 
    public Texture2D skillCursorTexture; 
    public Vector2 cursorHotspot = new Vector2(16, 16);

    [Header("Game State")]
    private int score = 0;
    public float elapsedTime = 0f;  // 스포너에 사용가능하게 private를 public으로 수정
    private bool isGameOver = false;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        isGameOver = false;
        Time.timeScale = 1f;
        
        UpdateScoreText();
        UpdateTimerText();
        
        if (gameOverUI != null) gameOverUI.SetActive(false);

        // 커서 초기화
        SetCursorState(false);
    }

    void Update()
    {
        if (!isGameOver)
        {
            elapsedTime += Time.deltaTime; 
            UpdateTimerText();
        }
    }

    // 스킬 사용 시 커서 모양 변경
    public void SetCursorState(bool isSkillActive)
    {
        if (isSkillActive && skillCursorTexture != null)
        {
            Cursor.SetCursor(skillCursorTexture, new Vector2(skillCursorTexture.width / 2, skillCursorTexture.height / 2), CursorMode.ForceSoftware);
        }
        else if (cursorTexture != null)
        {
            Cursor.SetCursor(cursorTexture, cursorHotspot, CursorMode.ForceSoftware);
        }
    }

    public void AddScore(int amount)
    {
        if (isGameOver) return;
        score += amount;
        UpdateScoreText();
    }

    void UpdateScoreText()
    {
        if (scoreText != null) scoreText.text = "Score: " + score;
    }

    void UpdateTimerText()
    {
        if (timerText != null)
        {
            float minutes = Mathf.FloorToInt(elapsedTime / 60);
            float seconds = Mathf.FloorToInt(elapsedTime % 60);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }

    public void GameOver()
    {
        if (isGameOver) return;
        Debug.Log("GameOver Logic Started");
        isGameOver = true;
        
        // 1. 게임오버 UI 켜기
        if (gameOverUI != null) 
        {
            gameOverUI.SetActive(true);

            // 2. [추가] 최종 결과 텍스트 갱신
            if (finalScoreText != null)
                finalScoreText.text = "Final Score: " + score;
            
            if (finalTimeText != null)
            {
                float minutes = Mathf.FloorToInt(elapsedTime / 60);
                float seconds = Mathf.FloorToInt(elapsedTime % 60);
                finalTimeText.text = string.Format("Survived: {0:00}:{1:00}", minutes, seconds);
            }
        }

        // 3. 시간 정지 및 커서 복구
        Time.timeScale = 0f;
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}