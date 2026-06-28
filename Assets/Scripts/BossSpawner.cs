using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossSpawner : MonoBehaviour
{
    // 보스 오브젝트
    public GameObject BossFactory;

    // 보스 스폰 포인트
    public Transform BossSpawnPoint;

    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void SpawnBoss()
    {
        if (BossFactory != null && BossSpawnPoint != null)
        {
            Instantiate(BossFactory, BossSpawnPoint.position, Quaternion.identity);
            Debug.Log("보스 소환 완료!");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
