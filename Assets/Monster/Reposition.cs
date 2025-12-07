using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Reposition : MonoBehaviour
{
    Collider2D coll;

    void Awake()
    {
        coll = GetComponent<Collider2D>();
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Area"))
            return;

        Vector3 playerPos = Vector3.zero;
        GameObject p = GameObject.FindWithTag("Player");

        if (p != null)
        {
            playerPos = p.transform.position;
        }
        else
        {
            return;
        }

        Vector3 myPos = transform.position;
        float diffX = Mathf.Abs(playerPos.x - myPos.x);
        float diffY = Mathf.Abs(playerPos.y - myPos.y);

        float dirX = playerPos.x - myPos.x < 0 ? -1 : 1;
        float dirY = playerPos.y - myPos.y < 0 ? -1 : 1;

        if (transform.CompareTag("Enemy"))
        {
            Vector3 randomOffset = new Vector3(Random.Range(-3f, 3f), Random.Range(-3f, 3f), 0f);

            if (diffX > diffY)
            {
                transform.Translate(Vector3.right * dirX * 20f + randomOffset);
            }
            else
            {
                transform.Translate(Vector3.up * dirY * 20f + randomOffset);
            }
        }
    }
}