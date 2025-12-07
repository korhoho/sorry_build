using UnityEngine;
using TMPro;

public class PlayerShooting : MonoBehaviour
{
    // 총알 프리팹과 발사 위치를 인스펙터에서 연결
    public GameObject bulletPrefab;
    public Transform firePoint;

    

    [Header("탄약 설정")]
    public int maxAmmo = 30; // 최대 장탄수
    private int currentAmmo; // 현재 장탄수

    [Header("UI 설정")]
    public TextMeshProUGUI bullet; 
    void Start()
    {
        // 게임 시작 시 장탄수를 최대로 채움
        currentAmmo = maxAmmo;
        UpdateAmmoUI();
    }

    void Update()
    {
        
        if (Input.GetButtonDown("Fire1"))
        {
            Shoot();
        }

        // 재장전 (예시)
        if (Input.GetKeyDown(KeyCode.R))
        {
            Reload();
        }
    }

    void Shoot()
    {
        // 총알이 남아있을 때만 발사
        if (currentAmmo > 0)
        {
            // 총알을 1개 소모
            currentAmmo--;

            // 총알 프리팹을 firePoint 위치에 생성
            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

            // UI 텍스트를 업데이트합
            UpdateAmmoUI();
        }
        else
        {
            // 총알이 없을 때의 처리 (예: '딸깍' 소리 재생)
            Debug.Log("총알이 없습니다!");
        }
    }

    void Reload()
    {
        currentAmmo = maxAmmo;
        UpdateAmmoUI();
        Debug.Log("재장전 완료!");
    }

    void UpdateAmmoUI()
    {
        // "AMMO: 30 / 30" 와 같은 형태로 텍스트를 한 줄로 만듭니다.
        bullet.text = "bullet: " + currentAmmo + " / " + maxAmmo;
    }
}