using Oculus.Interaction;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class Turret : MonoBehaviour
{
    Rigidbody rb;
    protected LineRenderer lineRenderer;
    public Transform gunPoint;
    public float attackInterval = 1f;
    public int damage = 1; 
    public float nextAttackTime;
    public float rotationSpeed = 5;
    bool isShooting = false;    
    private List<Collider> dronesInRange = new List<Collider>();
    protected void Start()
    {
        rb = GetComponent<Rigidbody>();
        lineRenderer = GetComponent<LineRenderer>();
        if(lineRenderer == null)
        {
            lineRenderer = gameObject.AddComponent<LineRenderer>();
            lineRenderer.startWidth = 0.1f;
            lineRenderer.endWidth = 0.1f;
            lineRenderer.material = new Material(Shader.Find("Sprites/Default")); 
            lineRenderer.startColor = Color.yellow; // 시작 색상
            lineRenderer.endColor = Color.red;
        }
        lineRenderer.enabled = false;
        nextAttackTime = 0;
    }
    protected virtual void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.layer == LayerMask.NameToLayer("Drone"))
        {
            if(!dronesInRange.Contains(other))
                dronesInRange.Add(other);
        }
    }
    protected virtual void Update()
    {
        if (Time.time >= nextAttackTime && !isShooting && dronesInRange.Count > 0)
        {
            Collider targetDrone = GetClosestDrone();
            if (targetDrone != null) 
            {
                Vector3 dir = targetDrone.transform.position - transform.position;
                Quaternion targetRotation = Quaternion.LookRotation(dir);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
                Vector3 rayOrigin = gunPoint != null ? gunPoint.position : transform.position;
                Vector3 rayDirection = gunPoint != null ? gunPoint.forward : transform.forward;

                RaycastHit hit;
                if (Physics.Raycast(rayOrigin, rayDirection, out hit, 20))
                {
                    StartCoroutine(ShotEffect(hit.point));
                    DroneAI drone = hit.transform.GetComponent<DroneAI>();
                    if (drone)
                    {
                        drone.OnDamageProcess(damage);
                        nextAttackTime = Time.time + attackInterval;
                    }
                }
            }
           
        }
    }
    private Collider GetClosestDrone()
    {
        Collider closestDrone = null;
        float minDistance = Mathf.Infinity;
        Vector3 currentPosition = transform.position;

        // null 참조를 피하기 위해 뒤에서부터 순회하며 제거 (드론이 파괴되었을 경우)
        for (int i = dronesInRange.Count - 1; i >= 0; i--)
        {
            Collider drone = dronesInRange[i];
            if (drone == null || !drone.gameObject.activeSelf) // 드론이 파괴되었거나 비활성화된 경우
            {
                dronesInRange.RemoveAt(i);
                continue;
            }

            float distance = Vector3.Distance(currentPosition, drone.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                closestDrone = drone;
            }
        }
        return closestDrone;
    }

    protected virtual void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Drone"))
        {
            // 드론이 범위 밖으로 나가면 리스트에서 제거
            if (dronesInRange.Contains(other))
            {
                dronesInRange.Remove(other);
            }
        }
    }
    IEnumerator ShotEffect(Vector3 hitPosition)
    {
        isShooting = true;
        // 라인 렌더러를 활성화하여 탄알 궤적을 그림
        lineRenderer.enabled = true;

        lineRenderer.SetPosition(0, gunPoint.position);
        lineRenderer.SetPosition(1, hitPosition);
        // 0.03초 동안 잠시 처리를 대기
        yield return new WaitForSeconds(0.03f);

        // 라인 렌더러를 비활성화하여 탄알 궤적을 지움
        lineRenderer.enabled = false;
        isShooting = false;
    }
}