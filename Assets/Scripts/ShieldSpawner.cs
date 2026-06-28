using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShieldSpawner : MonoBehaviour
{

    public GameObject shieldPrefab;
    public Transform towerTransform;
    private GameObject currentShield;



    public void ActivateShield()
    {
        if (currentShield != null) return; // 중복 방지

        currentShield = Instantiate(shieldPrefab, towerTransform.position, Quaternion.identity);
    }

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.X)) // 예: X키로 발동
        {
            if (SkillUIManagement.Instance.TryUseSkill(0)) // 스킬 인덱스 1번
            {
                ActivateShield();
            }
        }
    }
}
