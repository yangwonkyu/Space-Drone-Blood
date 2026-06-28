using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DroneManager : MonoBehaviour
{
    // 드론의 생성시간 간격을 1~5초 사이로 설정
    public float minTime = 1;
    public float maxTime = 5;
    // 생성 시간 간격
    float createTime;
    // 현재 시간
    float currentTime;
    // 드론의 스폰 포인트
    public Transform[] spawnPoints;
    // 드론 프리팹
    //public GameObject[] droneFactory;

    // 드론 ScriptableObject 데이터 리스트
    public DroneData[] droneDataList;

    // Start is called before the first frame update
    void Start()
    {
      createTime = Random.Range(minTime, maxTime); //랜덤으로 생성 시간 간격 설정
    }

    // Update is called once per frame
    void Update()
    {
        if (Tower.Instance != null)
        {
            currentTime += Time.deltaTime;
            // 1초~5초 사이 랜덤하게 드론 생성
            if (currentTime > createTime)
            {
                // 랜덤한 드론 데이터 선택
                int dataIndex = Random.Range(0, droneDataList.Length);
                DroneData data = droneDataList[dataIndex];

                int spawnIndex = Random.Range(0, spawnPoints.Length); //랜덤으로 스폰 포인트 선택
                Transform spawnPoint = spawnPoints[spawnIndex];

                // 드론 프리팹을 ScriptableObject에서 가져와 생성
                GameObject drone = Instantiate(data.prefab, spawnPoint.position, Quaternion.identity);

                // 드론에 데이터 할당
                DroneAI droneAI = drone.GetComponent<DroneAI>();
                if (droneAI != null)
                {
                    droneAI.droneData = data;
                }
                currentTime = 0; //현재 시간 초기화
                createTime = Random.Range(minTime, maxTime); //다음 생성 시간 간격을 랜덤으로 설정
            }
        }
        else
        {
            return;
        }
    }
}
