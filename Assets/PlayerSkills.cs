using UnityEngine;
using UnityEngine.UI; 
using System.Collections;
using System.Collections.Generic;

public class PlayerSkills : MonoBehaviour
{
    [Header("데드아이(Dead Eye) 설정")]
    public int killsForStack = 15;
    public int maxDeadEyeStacks = 2;
    public float deadEyeDuration = 5f;
    
    [Range(0.01f, 1f)] public float slowMotionScale = 0.3f; 

    public LayerMask enemyLayer;
    public GameObject lockOnMarkerPrefab;

    [Header("락온 비주얼")] 
    public Sprite[] lockOnNumberSprites; 
    [Range(0.1f, 5f)] public float markerScale = 1.0f;

    [Header("UI 연결")] 
    public Slider[] skillGauges; 
    
    // [추가] 게이지의 색상을 바꾸기 위한 이미지 배열
    public Image[] skillFillImages; 

    // [추가] 색상 설정 (기본: 흰색 -> 빨간색)
    public Color emptyColor = Color.white; 
    public Color fullColor = Color.red;

    [Header("오디오")]
    public AudioClip skillSound; 
    private AudioSource audioSource; 

    [Header("현재 상태 (디버깅용)")] 
    [SerializeField] private int currentKillCount = 0;
    [SerializeField] private int deadEyeStacks = 0; 
    
    private bool isDeadEyeActive = false;
    private List<Transform> lockedOnEnemies = new List<Transform>();
    private List<GameObject> markers = new List<GameObject>();

    private InputHandler inputHandler;
    private WeaponHandler weaponHandler;
    private PlayerController playerController;
    private Camera mainCam;
    private Animator animator;

    public void OnEnemyKilled(bool isSkillKill)
    {
        if (isSkillKill) return;
        if (deadEyeStacks >= maxDeadEyeStacks) return;

        currentKillCount++;
        
        if (currentKillCount >= killsForStack)
        {
            if (deadEyeStacks < maxDeadEyeStacks)
            {
                deadEyeStacks++;
                Debug.Log("스택 충전! 현재: " + deadEyeStacks);
            }
            currentKillCount = 0; 
        }

        UpdateSkillUI(); 
    }
  
    void Awake()
    {
        inputHandler = GetComponent<InputHandler>();
        weaponHandler = GetComponent<WeaponHandler>();
        playerController = GetComponent<PlayerController>();
        mainCam = Camera.main;
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
    }

    void Start()
    {
        if (skillGauges != null)
        {
            foreach(var gauge in skillGauges)
            {
                if(gauge != null) 
                {
                    gauge.maxValue = killsForStack;
                    gauge.value = 0;
                }
            }
        }

        if (killsForStack == 0)
        {
            deadEyeStacks = maxDeadEyeStacks;
        }

        UpdateSkillUI(); 
    }

    void Update()
    {
        if (!isDeadEyeActive && deadEyeStacks > 0 && inputHandler.IsSkillHeld)
        {
            StartCoroutine(DeadEyeSequence());
        }
    }

    // [핵심 로직 수정] 게이지 값 + 색상 변경
    void UpdateSkillUI()
    {
        if (skillGauges == null || skillGauges.Length < 2) return;
        if (skillFillImages == null || skillFillImages.Length < 2) return; // 이미지 연결 확인

        // 1번 게이지 처리
        if (deadEyeStacks > 0)
        {
            // 1스택 이상 -> 꽉 참 -> 색상 변경(빨강)
            skillGauges[0].value = killsForStack;
            skillFillImages[0].color = fullColor;
        }
        else
        {
            // 0스택 -> 채워지는 중 -> 색상 변경(흰색)
            skillGauges[0].value = currentKillCount;
            skillFillImages[0].color = emptyColor;
        }

        // 2번 게이지 처리
        if (deadEyeStacks > 1)
        {
            // 2스택(만땅) -> 꽉 참 -> 색상 변경(빨강)
            skillGauges[1].value = killsForStack;
            skillFillImages[1].color = fullColor;
        }
        else if (deadEyeStacks == 1)
        {
            // 1스택 -> 2번째 게이지 채워지는 중 -> 색상 변경(흰색)
            skillGauges[1].value = currentKillCount;
            skillFillImages[1].color = emptyColor;
        }
        else
        {
            // 0스택 -> 비어있음 -> 색상 변경(흰색)
            skillGauges[1].value = 0;
            skillFillImages[1].color = emptyColor;
        }
    }

    private IEnumerator DeadEyeSequence()
    {
        isDeadEyeActive = true;
        deadEyeStacks--; 
        UpdateSkillUI(); 

        lockedOnEnemies.Clear();
        
        if (skillSound != null && audioSource != null) audioSource.PlayOneShot(skillSound);

        Time.timeScale = slowMotionScale; 
        weaponHandler.CancelReload(); 
        
        if (GameManager.instance != null) GameManager.instance.SetCursorState(true); 

        float timer = 0f;
        Debug.Log("데드아이 발동! (락온 시작)");

        while (timer < deadEyeDuration && inputHandler.IsSkillHeld)
        {
            RaycastHit2D hit = Physics2D.Raycast(mainCam.ScreenToWorldPoint(Input.mousePosition), Vector2.zero, Mathf.Infinity, enemyLayer);
            if (hit.collider != null)
            {
                Transform enemyTransform = hit.transform;
                if (lockedOnEnemies.Count < 6 && !lockedOnEnemies.Contains(enemyTransform))
                {
                    lockedOnEnemies.Add(enemyTransform);
                    
                    GameObject marker = Instantiate(lockOnMarkerPrefab, enemyTransform.position, Quaternion.identity, enemyTransform);
                    
                    Vector3 parentScale = enemyTransform.lossyScale;
                    Vector3 targetScale = Vector3.one * markerScale;
                    float newX = (parentScale.x != 0) ? targetScale.x / Mathf.Abs(parentScale.x) : targetScale.x;
                    float newY = (parentScale.y != 0) ? targetScale.y / Mathf.Abs(parentScale.y) : targetScale.y;
                    marker.transform.localScale = new Vector3(newX, newY, 1f);

                    SpriteRenderer markerSprite = marker.GetComponent<SpriteRenderer>();
                    if (markerSprite != null && lockOnNumberSprites.Length > 0)
                    {
                        int spriteIndex = lockedOnEnemies.Count - 1;
                        if (spriteIndex < lockOnNumberSprites.Length)
                        {
                            markerSprite.sprite = lockOnNumberSprites[spriteIndex];
                        }
                    }
                    markers.Add(marker);
                }
            }
            timer += Time.unscaledDeltaTime; 
            yield return null;
        }

        if (lockedOnEnemies.Count > 0)
        {
            foreach (Transform target in lockedOnEnemies)
            {
                Vector3 targetPos = (target != null) ? target.position : weaponHandler.firePoint.position + (Vector3)weaponHandler.transform.right * 10f;
                Vector2 direction = (targetPos - weaponHandler.firePoint.position).normalized;
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                Quaternion rotation = Quaternion.Euler(0, 0, angle);
                
                animator.SetFloat("MoveX", direction.x);
                animator.SetFloat("MoveY", direction.y);
                animator.SetTrigger("Shoot"); 

                GameObject newBullet = Instantiate(weaponHandler.currentWeapon.bulletPrefab, weaponHandler.firePoint.position, rotation);
                Bullet bulletScript = newBullet.GetComponent<Bullet>();
                if (bulletScript != null) bulletScript.isSkillShot = true; 

                if (weaponHandler.shootAudioSource != null && weaponHandler.fireSound != null)
                {
                    weaponHandler.shootAudioSource.volume = weaponHandler.shootVolume;
                    weaponHandler.shootAudioSource.PlayOneShot(weaponHandler.fireSound);
                }
                
                if (weaponHandler.shellEjectionEffect != null) 
                {
                    weaponHandler.shellEjectionEffect.Emit(1);
                }
                
                yield return new WaitForSecondsRealtime(0.15f); 
            }
        }

        foreach (GameObject marker in markers) { if (marker != null) Destroy(marker); }
        markers.Clear();
        
        weaponHandler.InstantReload(); 
        
        Time.timeScale = 1f; 
        if (GameManager.instance != null) GameManager.instance.SetCursorState(false);

        isDeadEyeActive = false;
    }
}