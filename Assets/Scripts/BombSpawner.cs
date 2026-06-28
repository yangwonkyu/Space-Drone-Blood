using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombSpawner : MonoBehaviour
{
    // 폭탄들을 담을 리스트
    public GameObject[] Bomb;

    // 크로스헤어 표기
    public GameObject SpawnMarker;

    // 폭탄의 갯수
    public int BombCount = 5;

    // 폭탄이 떨어질 간격
    public float SpawnRange = 20f;

    // 크로스헤어가 뜨고 폭탄이 떨어지는 시간
    public float delayTime = 1f;

    // 플레이어 위치
    public Transform playertransform;

    private List<GameObject> activeMakers = new List<GameObject>();

    public void UseSkill()
    {
        StartCoroutine(SpawnBomb());
        
    }


    IEnumerator SpawnBomb()
    {   
        // 폭탄 떨굴 위치
        List<Vector3> spawnPositions = new List<Vector3>();

        //플레이어 정면 기준
        for (int i = 0; i < BombCount; i++)
        {
            Vector3 forward = playertransform.forward;
            Vector3 randomOffset = new Vector3(Random.Range(-2f, 2f), 0, Random.Range(5f, 20f));
            Vector3 estimatePos = playertransform.position + (forward * randomOffset.z) + (playertransform.right * randomOffset.x);

            // Raycast로 지면 높이 정확히 계산
            Vector3 rayStart = estimatePos + Vector3.up * 10f; // 위에서 아래로
            RaycastHit hit;
            if (Physics.Raycast(rayStart, Vector3.down, out hit, 20f, LayerMask.GetMask("Terrain")))
            {
                // 마커를 지면에 정확히 생성
                GameObject marker = Instantiate(SpawnMarker, hit.point, Quaternion.identity);
                activeMakers.Add(marker);
                spawnPositions.Add(hit.point); // 폭탄도 그 위치로 떨어지게 저장
            }
            else
            {
                Debug.LogWarning("Raycast 실패: Terrain 레이어 위가 아님?");
            }
        }

        yield return new WaitForSeconds(delayTime);

        // 크로스헤어 해체 후 폭탄 떨구기
        foreach (GameObject marker in activeMakers)
        {
            Destroy(marker);
        }
        activeMakers.Clear();

        foreach(Vector3 pos in spawnPositions)
        {
            int bombIndex = Random.Range(0, BombCount);
            Vector3 dropPos = pos + Vector3.up * 20f;
            Quaternion rotation = Quaternion.LookRotation(Vector3.down);
            Instantiate(Bomb[bombIndex], dropPos, rotation);
        }

    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Z))
        {
            // skillIndex 3번이라고 가정
            if (SkillUIManagement.Instance != null && SkillUIManagement.Instance.TryUseSkill(2))
            {
                UseSkill(); // 스킬 실행
            }
            else
            {
                Debug.Log("스킬 사용 불가! 킬 수 부족.");
            }
        }
    }
}
