using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // 1. 따라갈 대상 (플레이어)
    public Transform target;

    // 2. 부드러움을 조절할 변수 (목표에 도달하기까지 걸리는 시간)
   
    [Range(0.01f, 1.0f)]
    public float smoothTime = 0.15f;

    // 3. 카메라와 플레이어의 기본 거리
    public Vector3 offset = new Vector3(0f, 0f, -10f);

    // 4. 내부 계산에 필요한 변수 
    private Vector3 velocity = Vector3.zero;

    // 물리 업데이트 주기에 맞춰 실행되는 FixedUpdate() 사용
    void FixedUpdate()
    {
        // 따라갈 대상이 없으면 아무것도 하지 않음
        if (target == null)
        {
            return;
        }

        // 목표 위치 계산 (플레이어 위치 + 오프셋)
        Vector3 targetPosition = target.position + offset;

        // SmoothDamp를 사용하여 현재 위치에서 목표 위치로 부드럽게 이동
        // transform.position: 현재 카메라 위치
        // targetPosition: 목표 위치
        // ref velocity: 현재 속도 (함수가 자동으로 계산하고 업데이트함)
        // smoothTime: 목표까지 도달하는 시간
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
    }
}