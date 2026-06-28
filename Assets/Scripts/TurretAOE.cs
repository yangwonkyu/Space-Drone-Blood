using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurretAOE : Turret
{
    public float attackRange = 10f;
    public float radius = 5;
    public int segments = 50; // 원을 그릴 때 사용할 선분 개수 (원 부드럽기 조절)
    public GameObject explosionPrefab;
    public ParticleSystem muzzleFlash;
    private new void Start() // base.Start() 대신 new를 사용하여 Turret의 Start를 호출
    {
        base.Start(); // 부모 클래스(Turret)의 Start 호출

        // AOE 터렛은 LineRenderer를 공격 궤적 대신 범위 표시용으로 사용
        if (lineRenderer == null)
        {
            lineRenderer = gameObject.AddComponent<LineRenderer>();
        }
        lineRenderer.useWorldSpace = false; // 터렛의 로컬 좌표계 사용 (터렛을 이동시켜도 원이 따라다니게)
        lineRenderer.startWidth = 0.05f;
        lineRenderer.endWidth = 0.05f;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = new Color(0, 1, 1, 0.5f); // 하늘색, 반투명
        lineRenderer.endColor = new Color(0, 1, 1, 0.5f);
        lineRenderer.positionCount = segments + 1; // 원을 닫기 위해 segments + 1
        
    }

    private new void Update() // Update 메서드를 새로 정의
    {
        // 공격 주기가 되었을 때만 공격 로직 실행
        if (Time.time >= nextAttackTime)
        {
            AttackAOE();
            nextAttackTime = Time.time + attackInterval;
        }
    }
    private void AttackAOE()
    {

        // OverlapSphere로 범위 내 모든 드론 감지
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, radius, LayerMask.GetMask("Drone"));

        if (hitColliders.Length > 0)
        {
            Vector3 targetDir = hitColliders[0].transform.position - transform.position;
            transform.rotation = Quaternion.LookRotation(targetDir);
            GameObject explosion = Instantiate(explosionPrefab, hitColliders[0].transform.position, Quaternion.identity);
            // 범위 내 모든 드론에게 피해를 줌
            foreach (var hitCollider in hitColliders)
            {
                DroneAI drone = hitCollider.GetComponent<DroneAI>();
                if (drone)
                {
                    drone.OnDamageProcess(damage);
                }
            }
        }
    }

    // LineRenderer를 사용하여 원형 공격 범위 그리기
    private void DrawRadiusCircle(Vector3 center, float currentRadius)
    {
        if (lineRenderer == null) return;

        // 원을 그리기 위한 각도 계산
        float angle = 0f;
        for (int i = 0; i < segments + 1; i++)
        {
            float x = Mathf.Sin(Mathf.Deg2Rad * angle) * currentRadius;
            float z = Mathf.Cos(Mathf.Deg2Rad * angle) * currentRadius;

            lineRenderer.SetPosition(i, center + new Vector3(x, 0f, z)); // y축은 0으로 고정하여 평평한 원
            angle += (360f / segments);
        }
        lineRenderer.enabled = true; // 원 표시 활성화
    }

}
