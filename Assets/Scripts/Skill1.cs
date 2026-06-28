using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Skill1 : MonoBehaviour
{
    public float range = 60f;                     // 최종 범위
    public float expandDuration = 1f;             // Lerp 시간
    public ParticleSystem skillEffect;            // 이펙트
    public CameraShake cameraShake;               // 카메라 쉐이크 참조

    private Vector3 initialScale;
    private Vector3 targetScale;

    void Start()
    {
        // 구형 오브젝트가 커지는 범위 설정
        initialScale = Vector3.zero;
        targetScale = Vector3.one * range;

        // 여기서 카메라 찾기 (PC vs VR 대응)
#if UNITY_STANDALONE
        cameraShake = Camera.main?.GetComponent<CameraShake>();
#else
    cameraShake = GameObject.Find("CenterEyeAnchor")?.GetComponent<CameraShake>();
#endif

        StartCoroutine(ExpandAndExplode());
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer != LayerMask.NameToLayer("Drone"))
            return; // Drone이 아닌 것은 무시

        Debug.Log("드론 감지됨!");

        var drone = other.GetComponent<DroneAI>();
        if (drone != null)
        {
            drone.OnDamageProcess(999);
        }
        else
        {
            Destroy(other.gameObject);
        }
    }


    IEnumerator ExpandAndExplode()
    {
        float timer = 0f;
        // 카메라 쉐이크
        if (cameraShake != null)
            cameraShake.Shake(0.3f, 0.5f);

        // 이펙트 재생
        if (skillEffect != null)
            skillEffect.Play();

        // Lerp로 점점 커짐
        while (timer < expandDuration)
        {
            timer += Time.deltaTime;
            transform.localScale = Vector3.Lerp(initialScale, targetScale, timer / expandDuration);
            yield return null;
        }

        // 최종 크기 도달 후 주변 드론 파괴
        int droneLayer = LayerMask.NameToLayer("Drone");
        int droneMask = 1 << droneLayer;

        Collider[] drones = Physics.OverlapSphere(transform.position, range, droneMask);
        foreach (Collider drone in drones)
        {
            Destroy(drone.gameObject);
        }

        Destroy(gameObject); // 스킬 오브젝트 제거
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
