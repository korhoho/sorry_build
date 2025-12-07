using UnityEngine;
using TMPro; 

public class BulletUi : MonoBehaviour
{
    // 유니티 에디터에서 AmmoText 오브젝트를 연결할 변수
    public TextMeshProUGUI bullet;

    // 총알 개수를 받아서 UI 텍스트를 업데이트하는 함수
    public void UpdateAmmoText(int currentAmmo, int maxAmmo)
    {
        bullet.text = currentAmmo + " / " + maxAmmo;
    }
}