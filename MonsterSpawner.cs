using System.Collections;
using UnityEngine;

public class MonsterSpawner : MonoBehaviour
{
    [Header("스폰 설정")]
    [Tooltip("스폰할 몬스터 프리팹")]
    public GameObject monsterPrefab;

    [Tooltip("스폰 주기 (초) - 낮을수록 빠름")]
    public float spawnInterval = 2f; // 기본값을 2초로 낮췄습니다.

    [Tooltip("스포너에서 얼마나 '멀리' 스폰될지 거리")]
    public float spawnDistance = 5f; // '반경' 대신 '거리'를 사용합니다.

    // 4방향 (동, 서, 남, 북)
    private Vector2[] spawnDirections = new Vector2[]
    {
        Vector2.up,    // 북 (0, 1)
        Vector2.down,  // 남 (0, -1)
        Vector2.right, // 동 (1, 0)
        Vector2.left   // 서 (-1, 0)
    };

    void Start()
    {
        StartCoroutine(SpawnMonsterRoutine());
    }

    IEnumerator SpawnMonsterRoutine()
    {
        while (true)
        {
            // 1. 스폰할 방향 랜덤 선택
            // 0, 1, 2, 3 중에 랜덤한 숫자 하나를 고름
            int randomIndex = Random.Range(0, spawnDirections.Length);
            Vector2 direction = spawnDirections[randomIndex];

            // 2. 스폰할 위치 계산
            // 스포너 위치 + 선택된 방향 * 거리
            Vector3 spawnPosition = transform.position + (Vector3)(direction * spawnDistance);

            // 3. 몬스터 프리팹 생성
            Instantiate(monsterPrefab, spawnPosition, Quaternion.identity);

            // 4. 대기
            yield return new WaitForSeconds(spawnInterval);
        }
    }
}