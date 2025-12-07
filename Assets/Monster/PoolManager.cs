using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
    // 어디서든 접근 가능하게 static 인스턴스 선언
    public static PoolManager instance;

    public GameObject[] prefabs;
    List<GameObject>[] pools;

    void Awake()
    {
        instance = this; // 싱글톤 초기화

        pools = new List<GameObject>[prefabs.Length];

        for (int index = 0; index < pools.Length; index++)
        {
            pools[index] = new List<GameObject>();
        }
    }

    public GameObject Get(int index)
    {
        GameObject select = null;

        foreach (GameObject item in pools[index])
        {
            // [중요 수정] 켜져있는(active) 애를 잡는게 아니라, 꺼져있는(!active) 애를 잡아야 함
            if (!item.activeSelf)
            {
                select = item;
                select.SetActive(true);
                break;
            }
        }

        if (!select)
        {
            select = Instantiate(prefabs[index], transform);
            pools[index].Add(select);
        }

        return select;
    }
}