using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerSkills : MonoBehaviour
{
    
    [Header("데드아이(Dead Eye) 설정")]
    public int killsForStack = 15;
    public int maxDeadEyeStacks = 2;
    public float deadEyeDuration = 5f;
    public LayerMask enemyLayer;
    public GameObject lockOnMarkerPrefab;

    private int currentKillCount = 0;
    private int deadEyeStacks = 0;
    private bool isDeadEyeActive = false;
    private List<Transform> lockedOnEnemies = new List<Transform>();
    private List<GameObject> markers = new List<GameObject>();

    private InputHandler inputHandler;
    private WeaponHandler weaponHandler;
    private PlayerController playerController;
    private Camera mainCam;
    private Animator animator;
    

    // isSkillKill 매개변수를 받도록 수정
    public void OnEnemyKilled(bool isSkillKill)
    {
        if (isSkillKill) return;

        currentKillCount++;
        Debug.Log("Kill Count: " + currentKillCount);
        
        if (currentKillCount >= killsForStack)
        {
            if (deadEyeStacks < maxDeadEyeStacks)
            {
                deadEyeStacks++;
                Debug.Log("Dead Eye 스택 충전! 현재 스택: " + deadEyeStacks);
            }
            currentKillCount = 0;
        }
    }

  
    void Awake()
    {
        inputHandler = GetComponent<InputHandler>();
        weaponHandler = GetComponent<WeaponHandler>();
        playerController = GetComponent<PlayerController>();
        mainCam = Camera.main;
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (!isDeadEyeActive && deadEyeStacks > 0 && inputHandler.IsSkillHeld)
        {
            StartCoroutine(DeadEyeSequence());
        }
    }

    private IEnumerator DeadEyeSequence()
{
    isDeadEyeActive = true;
    deadEyeStacks--;
    lockedOnEnemies.Clear();
    Time.timeScale = 0.5f;
    playerController.isMovable = false; // PlayerController가 방향 제어 못하게 막음
    weaponHandler.CancelReload();
    float timer = 0f;
    Debug.Log("데드아이 발동! (락온 시작)");

    // [수정] 1. 락온 중 (스킬 누르고 있는 동안)
    while (timer < deadEyeDuration && inputHandler.IsSkillHeld)
    {
        // !! animator.SetFloat 코드를 여기서 제거 !!
        // (락온 중에는 마우스를 따라가지 않음)

        // ... (기존 락온 Raycast 로직) ...
        RaycastHit2D hit = Physics2D.Raycast(mainCam.ScreenToWorldPoint(Input.mousePosition), Vector2.zero, Mathf.Infinity, enemyLayer);
        if (hit.collider != null)
        {
            Transform enemyTransform = hit.transform;
            if (lockedOnEnemies.Count < 6 && !lockedOnEnemies.Contains(enemyTransform))
            {
                lockedOnEnemies.Add(enemyTransform);
                GameObject marker = Instantiate(lockOnMarkerPrefab, enemyTransform.position, Quaternion.identity, enemyTransform);
                markers.Add(marker);
                Debug.Log(enemyTransform.name + " 락온!");
            }
        }
        timer += Time.unscaledDeltaTime;
        yield return null;
    }

    Time.timeScale = 1f;

    // [수정] 2. 발사 중 (락온 끝난 후)
    if (lockedOnEnemies.Count > 0)
    {
        foreach (Transform target in lockedOnEnemies)
        {
            if (target != null)
            {
                // [!! 이 코드는 유지 !!]
                // 발사 직전에 '타겟 방향'으로 애니메이션 갱신
                Vector2 direction = (target.position - weaponHandler.firePoint.position).normalized;
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                Quaternion rotation = Quaternion.Euler(0, 0, angle);
                
                animator.SetFloat("MoveX", direction.x);
                animator.SetFloat("MoveY", direction.y);

                // ... (총알 생성 및 발사) ...
                GameObject newBullet = Instantiate(weaponHandler.currentWeapon.bulletPrefab, weaponHandler.firePoint.position, rotation);
                Bullet bulletScript = newBullet.GetComponent<Bullet>();
                if (bulletScript != null)
                {
                    bulletScript.isSkillShot = true;
                }
                yield return new WaitForSeconds(0.1f);
            }
        }
    }
        foreach (GameObject marker in markers) { if (marker != null) Destroy(marker); }
        markers.Clear();
        weaponHandler.InstantReload();
        playerController.isMovable = true;
        isDeadEyeActive = false;
    }
}