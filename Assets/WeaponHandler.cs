using System.Collections;
using UnityEngine;

public class WeaponHandler : MonoBehaviour
{
    [Header("무기 데이터")]
    public WeaponData currentWeapon;

    [Header("참조")]
    public Transform firePoint;
    public BulletUi bulletUi;

    [Header("오디오 채널")] 
    public AudioSource shootAudioSource; 
    public AudioSource mechAudioSource;  
    
    [Header("음량 조절")] 
    [Range(0f, 1f)] public float shootVolume = 1.0f; 
    [Range(0f, 1f)] public float mechVolume = 1.0f;  

    [Header("파티클 이펙트")] 
    public ParticleSystem muzzleSmokeEffect;   // 총구 연기
    public ParticleSystem shellEjectionEffect; // 탄피 배출

    [Header("사운드 클립")]
    public AudioClip fireSound; 
    public AudioClip boltCycleSound; 
    public AudioClip boltBackwardSound; 
    public AudioClip insertAmmoSound; 
    public AudioClip boltForwardSound;

    // 내부 변수
    private int currentAmmo;
    public bool isReloading = false; // PlayerController 등에서 접근 가능
    private float nextFireTime = 0f;
    private Camera mainCam;
    private Rigidbody2D rb;

    private InputHandler inputHandler;
    private Animator animator;
    private Coroutine reloadCoroutine;

    void Start()
    {
        mainCam = Camera.main;
        rb = GetComponent<Rigidbody2D>();
        inputHandler = GetComponent<InputHandler>();
        animator = GetComponentInChildren<Animator>();
        
        // 오디오 소스 자동 할당
        AudioSource[] sources = GetComponents<AudioSource>();
        if (sources.Length > 0) shootAudioSource = sources[0];
        else shootAudioSource = gameObject.AddComponent<AudioSource>();

        if (sources.Length > 1) mechAudioSource = sources[1];
        else mechAudioSource = gameObject.AddComponent<AudioSource>();

        shootAudioSource.playOnAwake = false;
        mechAudioSource.playOnAwake = false;

        currentAmmo = currentWeapon.maxAmmo;
        UpdateBulletUI();
    }

    void Update()
    {
        Aim();

        if (inputHandler.IsFirePressed && Time.time >= nextFireTime)
        {
            Shoot();
        }
        else if (!isReloading && inputHandler.IsReloadJustPressed && currentAmmo < currentWeapon.maxAmmo)
        {
            reloadCoroutine = StartCoroutine(Reload());
        }
    }

    void Aim()
    {
        Vector3 mouseWorldPosition = mainCam.ScreenToWorldPoint(inputHandler.MousePosition);
        Vector2 lookDirection = new Vector2(mouseWorldPosition.x - rb.position.x, mouseWorldPosition.y - rb.position.y).normalized;
        float angle = Mathf.Atan2(lookDirection.y, lookDirection.x) * Mathf.Rad2Deg;

        if (firePoint != null) firePoint.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    void Shoot()
    {
        if (isReloading)
        {
            StopCoroutine(reloadCoroutine);
            isReloading = false;
            if(mechAudioSource != null) mechAudioSource.Stop(); 
            animator.ResetTrigger("Reload");
        }

        if (currentAmmo > 0)
        {
            nextFireTime = Time.time + currentWeapon.fireRate;

            Instantiate(currentWeapon.bulletPrefab, firePoint.position, firePoint.rotation);
            currentAmmo--;

            // === 파티클 재생 ===
            if (muzzleSmokeEffect != null) muzzleSmokeEffect.Play();
            if (shellEjectionEffect != null) shellEjectionEffect.Emit(1);
            // =================

            if (fireSound != null && shootAudioSource != null) 
            {
                shootAudioSource.volume = shootVolume; 
                shootAudioSource.PlayOneShot(fireSound);
            }
            
            Vector3 mouseWorldPosition = mainCam.ScreenToWorldPoint(inputHandler.MousePosition);
            Vector2 lookDirection = new Vector2(mouseWorldPosition.x - rb.position.x, mouseWorldPosition.y - rb.position.y).normalized;
            animator.SetFloat("MoveX", lookDirection.x);
            animator.SetFloat("MoveY", lookDirection.y);
            
            animator.SetTrigger("Shoot"); 
            
            UpdateBulletUI();
        }
    }

    IEnumerator Reload()
    {
        isReloading = true;
        
        animator.ResetTrigger("Shoot"); 

        PlayMechSound(boltBackwardSound);
        yield return new WaitForSeconds(0.3f); 

        while (currentAmmo < currentWeapon.maxAmmo)
        {
            animator.SetTrigger("Reload");
            PlayMechSound(insertAmmoSound);
            yield return new WaitForSeconds(currentWeapon.reloadTimePerBullet);
            currentAmmo++;
            UpdateBulletUI();
        }

        PlayMechSound(boltForwardSound);
        isReloading = false;
    }

    public void CancelReload()
    {
        if (isReloading)
        {
            StopCoroutine(reloadCoroutine);
            isReloading = false;
            if(mechAudioSource != null) mechAudioSource.Stop(); 
            animator.ResetTrigger("Reload");
        }
    }

    public void InstantReload()
    {
        if (isReloading) StopCoroutine(reloadCoroutine);
        if(mechAudioSource != null) mechAudioSource.Stop();

        currentAmmo = currentWeapon.maxAmmo;
        isReloading = false;
        
        PlayMechSound(boltForwardSound);
        
        animator.ResetTrigger("Reload");
        animator.Play("Locomotion"); 
        
        UpdateBulletUI();
    }

    void UpdateBulletUI()
    {
        if (bulletUi != null) bulletUi.UpdateAmmoText(currentAmmo, currentWeapon.maxAmmo);
    }

    void PlayMechSound(AudioClip clip)
    {
        if (clip != null && mechAudioSource != null)
        {
            mechAudioSource.Stop();
            mechAudioSource.clip = clip;
            mechAudioSource.volume = mechVolume; 
            mechAudioSource.Play();
        }
    }
}