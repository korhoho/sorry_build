using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public Transform[] spawnPoint;
    public SpawnData[] spawnData;
    public PlayerController player;

    int level;
    float timer;

    void Awake()
    {
        spawnPoint = GetComponentsInChildren<Transform>();
    }

    void Update()
    {
        if (GameManager.instance == null) return;

        // [추가된 부분] 스포너 본체가 플레이어 위치를 계속 따라다님
        if (GameManager.instance.player != null)
        {
            transform.position = GameManager.instance.player.transform.position;
        }

        // 게임 오버시 스폰 중단
        if (GameManager.instance.gameOverUI.activeSelf)
            return;

        timer += Time.deltaTime;

        // 레벨 계산
        level = Mathf.Min(Mathf.FloorToInt(GameManager.instance.elapsedTime / 10f), spawnData.Length - 1);

        if (timer > spawnData[level].spawnTime)
        {
            timer = 0;
            Spawn();
        }
    }

    void Spawn()
    {
        // 1. 확률 결정
        int rand = Random.Range(0, 100);
        int monsterIndex = 0;

        if (rand < 40) monsterIndex = 0;
        else if (rand < 70) monsterIndex = 1;
        else if (rand < 90) monsterIndex = 2;
        else monsterIndex = 3;

        // 2. 몬스터 가져오기
        GameObject enemy = PoolManager.instance.Get(monsterIndex);

        // 3. 위치 설정 (자식 포인트 중 하나에서 소환)
        // Spawner가 플레이어 위치에 있으므로, 자식 포인트들의 로컬 위치만큼 떨어진 곳에서 나옴
        enemy.transform.position = spawnPoint[Random.Range(1, spawnPoint.Length)].position;

        // 4. 데이터 적용
        SpawnData data = new SpawnData();
        data.spriteType = monsterIndex;
        data.health = spawnData[level].health;
        data.speed = spawnData[level].speed;

        enemy.GetComponent<Enemy>().Init(data);
    }
}

[System.Serializable]
public class SpawnData
{
    public float spawnTime;
    public int spriteType;
    public int health;
    public float speed;
}