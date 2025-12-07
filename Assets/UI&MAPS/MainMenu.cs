using UnityEngine;
using UnityEngine.SceneManagement; // 이건 이제 안 쓰지만 혹시 몰라 남겨둠
using System.Collections;


public class MainMenu : MonoBehaviour
{
    [Header("연결해야 할 것")]
    public GameObject startScreenBackground; 

    [Header("소리 설정")]
    public AudioSource audioSource;
    public AudioClip clickSound;
    public float delayTime = 0.5f;

    // 소리 재생 함수
    public void PlaySound()
    {
        if (audioSource != null && clickSound != null)
        {
            audioSource.PlayOneShot(clickSound);
        }
    }

    // 게임 시작 (버튼 연결용)
    public void GameStart()
    {
        StartCoroutine(CloseScreenAfterDelay());
    }

    // 딜레이 처리 후 화면 끄기
    IEnumerator CloseScreenAfterDelay()
    {
        PlaySound(); // 1. 소리 재생
        yield return new WaitForSeconds(delayTime); // 2. 대기

        // 3. 씬 이동 대신 -> Background 끄기!
        if (startScreenBackground != null)
        {
            startScreenBackground.SetActive(false); // 화면에서 안 보이게 함
        }
        else
        {
            Debug.LogError("인스펙터에서 Background를 연결해주세요!");
        }
    }

    // 게임 종료
    public void QuitGame()
    {
        PlaySound();
        Debug.Log("게임 종료");
        Application.Quit();
    }
}