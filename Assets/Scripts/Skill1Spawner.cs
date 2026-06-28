using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Skill1Spawner : MonoBehaviour
{
    public GameObject skill1Prefab;       // 이펙트와 기능이 포함된 구형 오브젝트 프리팹
    public Transform playerTransform;     // 플레이어나 타워 위치 (발사 기준점)
    public float spawnHeight = 0f;        // 살짝 떠있는 위치에서 시작
    private CameraShake cameraShake;      // 카메라 쉐이크 연결용

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C)) // 예: C키를 누르면 발동
        {
            if (SkillUIManagement.Instance.TryUseSkill(1)) // 스킬 인덱스 2번
            {
                UseSkill1();
            }
        }
    }

    void UseSkill1()
    {
        Vector3 forwardOffset = playerTransform.forward * 3f; // 앞쪽으로 3미터
        Vector3 origin = playerTransform.position + forwardOffset + Vector3.up * 5f; // 위에서 쏘기
        RaycastHit hit;

        if (Physics.Raycast(origin, Vector3.down, out hit, 10f, LayerMask.GetMask("Terrain")))
        {
            Vector3 spawnPos = hit.point + Vector3.up * 0.1f; // 지면에서 약간 위
            GameObject skillObj = Instantiate(skill1Prefab, spawnPos, Quaternion.identity);

        }
        else
        {
            Debug.LogWarning("Skill1 스폰 위치 지면 감지 실패");
        }
    }

}
