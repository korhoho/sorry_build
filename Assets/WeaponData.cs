using UnityEngine;

[CreateAssetMenu(fileName = "New WeaponData", menuName = "ScriptableObjects/WeaponData", order = 1)]
public class WeaponData : ScriptableObject
{
    [Header("기본 정보")]
    public string weaponName = "모신 나강";
    public GameObject bulletPrefab;

    [Header("공격 능력치")]
    public float fireRate = 0.5f;

    [Header("탄약 능력치")]
    public int maxAmmo = 6;
    
    [Tooltip("총알 한 발을 장전하는 데 걸리는 시간")]
    public float reloadTimePerBullet = 0.4f; 
}