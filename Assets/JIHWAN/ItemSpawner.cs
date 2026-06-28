using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class ItemSpawner : MonoBehaviour
{
    // 싱글톤 인스턴스
    public static ItemSpawner Instance;

    public GameObject[] items; // 생성할 랜덤 아이템들 (헬스팩 등)
    public GameObject turretPackPrefab; // 터렛팩 프리팹을 직접 할당할 변수

    // 터렛팩 드롭 확률 (0.0f ~ 1.0f 사이, 0.5f는 50%)
    [Range(0f, 1f)]
    public float turretPackDropChance = 0.5f;

    public Transform playerTransform; // 플레이어 트랜스폼

    public float maxDistance = 5f; // 아이템 배치될 위치반경

    public float timeBetSpawnMax = 10f; // 아이템 배치 최대 시간 간격 (랜덤 스폰용)
    public float timeBetSpawnMiN = 5f; // 아이템 배치 최소 시간 간격 (랜덤 스폰용)
    public float timeBetSpawn; // 아이템 생성 간격

    public float itemLifetime = 5f; // 아이템이 유지될 시간, 초 단위

    private float lastSpawnTime; // 마지막 생성 시점
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        timeBetSpawn = Random.Range(timeBetSpawnMiN, timeBetSpawnMax);
        lastSpawnTime = 0; // 아이템 생성 시점 초기화
    }

    //주기적으로 랜덤 아이템 생성 처리 실행
    private void Update()
    {
        if (Time.time >= lastSpawnTime + timeBetSpawn && playerTransform != null)
        {
            lastSpawnTime = Time.time;
            timeBetSpawn = Random.Range(timeBetSpawnMiN, timeBetSpawnMax);
            SpawnRandomItem();
        }
    }

    // 무작위 아이템을 생성하는 기존 메서드
    public void SpawnRandomItem()
    {
        if (items.Length == 0)
        {
            Debug.LogWarning("ItemSpawner: 스폰할 랜덤 아이템 프리팹이 Items 배열에 설정되어 있지 않습니다!");
            return;
        }
        // 랜덤 아이템은 여전히 플레이어 주변에 스폰됩니다.
        SpawnItemAtRandomLocation(items[Random.Range(0, items.Length)], playerTransform.position);
    }

    // 터렛팩을 특정 위치(몬스터 사망 위치)에 스폰하도록 함
    public void SpawnTurretPack(Vector3 spawnCenter) // <--- 매개변수로 스폰 중심 위치 받음
    {
        if (turretPackPrefab == null)
        {
            Debug.LogWarning("ItemSpawner: TurretPack Prefab이 할당되어 있지 않습니다!");
            return;
        }
        // 몬스터 사망 위치를 중심으로 터렛팩 스폰
        SpawnItemAtRandomLocation(turretPackPrefab, spawnCenter); // <--- spawnCenter 전달
        Debug.Log("터렛팩이 스폰되었습니다!");
    }

    // 실제 아이템 생성 처리 (공통 로직): 이제 스폰 중심 위치를 매개변수로 받습니다.
    private void SpawnItemAtRandomLocation(GameObject itemToSpawn, Vector3 center) // <--- center 매개변수 추가
    {
        // 'center'를 기준으로 'maxDistance' 반경 내에서 NavMesh 위 랜덤 위치 찾기
        Vector3 spawnPosition = GetRandomPointOnNavMesh(center, maxDistance);
        spawnPosition += Vector3.up * 1f; // 바닥에서 0.5만큼 위로 올리기

        Debug.Log("아이템 스폰 위치: " + spawnPosition);

        GameObject item = Instantiate(itemToSpawn, spawnPosition, Quaternion.identity);

        Destroy(item, itemLifetime); // 생성된 아이템을 'itemLifetime' 초 뒤에 파괴
    }

    // 네비메시 위에 랜덤한 위치를 반환하는 메서드 (변경 없음)
    private Vector3 GetRandomPointOnNavMesh(Vector3 center, float distance)
    {
        Vector3 randomPoint = center + Random.insideUnitSphere * distance;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomPoint, out hit, distance, NavMesh.AllAreas))
        {
            return hit.position;
        }
        Debug.LogWarning("NavMesh에서 유효한 스폰 위치를 찾을 수 없습니다. NavMesh 베이킹을 확인하세요. (센터: " + center + ")");
        return center; // 유효한 위치를 찾지 못하면 일단 센터 위치 반환
    }
}