using Oculus.Interaction;
using System.Collections;
using System.Collections.Generic;
using UnityEditor; // 이 부분은 빌드시 문제가 될 수 있으니 최종 배포시에는 제거하거나 조건부 컴파일 사용 고려
using UnityEngine;
using UnityEngine.AI; // NavMesh 관련 사용을 위해 추가

public class Gun : MonoBehaviour
{
    public Transform bulletImpact; // 총알 파편 효과 위치
    ParticleSystem bulletEffect; // 총알 파편 파티클 시스템
    AudioSource bulletAudio; // 총알 파편 효과 사운드
    public Transform crosshair; // 조준점 위치

    // --- 터렛 배치 관련 변수 ---
    [Header("Turret Placement")]
    // private GameObject currentTurretPrefabToPlace; // 이 변수는 이제 직접 사용되지 않습니다.
    private bool isPlacingTurret = false;            // 터렛 배치 모드인지 여부
    private GameObject ghostTurretInstance;          // 배치 미리보기용 고스트 터렛

    // 이 변수에 실제 배치될 터렛 프리팹을 유니티 에디터 인스펙터에서 할당해야 합니다.
    public GameObject turretPrefabToDeploy;

    public float placementRange = 10f; // 플레이어로부터 터렛을 배치할 수 있는 최대 거리
    public LayerMask placementLayer;     // 터렛을 배치할 수 있는 지면 레이어 (예: "Ground" 레이어)

    void Start()
    {
        bulletEffect = bulletImpact.GetComponent<ParticleSystem>();
        bulletAudio = GetComponent<AudioSource>();
        //Cursor.visible = false; // VR 환경에서는 보통 사용하지 않음
    }

    void Update()
    {
        // ARAVRInput.DrawCrosshair는 Crosshair Transform을 기반으로 조준점을 그립니다.
        // 이 함수가 Crosshair를 UI로 렌더링하는 대신, 단순히 Transform을 업데이트하는 함수일 수 있습니다.
        // 실제 Crosshair UI가 따로 있다면, 이 함수가 아니라 UI를 직접 제어해야 할 수 있습니다.
        ARAVRInput.DrawCrosshair(crosshair); // Crosshair Transform이 제대로 할당되어 있는지 확인 필수!

        if (isPlacingTurret) // 터렛 배치 모드일 때
        {
            HandleTurretPlacementMode();
        }
        else // 터렛 배치 모드가 아닐 때 (총 발사 모드)
        {
            HandleGunFireMode();
        }
    }

    // --- 터렛 배치 활성화 메서드 (TurretPack 획득 시 TurretPack.cs에서 호출됨) ---
    // TurretPack에서 null을 넘기도록 했으므로, Gun 스크립트의 'turretPrefabToDeploy'를 사용합니다.
    public void ActivateTurretPlacement(GameObject turretPrefabParameter) // 인수는 받지만 사용하지 않음
    {
        // 이미 배치 모드이거나 배치할 터렛 프리팹이 할당되지 않았다면 중복 활성화 방지
        if (isPlacingTurret || turretPrefabToDeploy == null)
        {
            if (turretPrefabToDeploy == null) Debug.LogWarning("Gun: 'Turret Prefab To Deploy'가 Gun 스크립트 인스펙터에 할당되지 않았습니다!");
            return;
        }

        // currentTurretPrefabToPlace = turretPrefabToDeploy; // 이 줄은 이제 필요 없습니다. turretPrefabToDeploy를 직접 사용합니다.
        isPlacingTurret = true;
        Debug.Log("Gun: 터렛 배치 모드 활성화! 배치할 터렛: " + turretPrefabToDeploy.name);

        // 고스트 터렛 생성 (미리보기)
        if (ghostTurretInstance == null)
        {
            ghostTurretInstance = Instantiate(turretPrefabToDeploy); // currentTurretPrefabToPlace 대신 turretPrefabToDeploy 사용
            ApplyGhostTurretTint(ghostTurretInstance, new Color(0.2f, 0.8f, 0.2f, 0.5f)); // 투명한 녹색
            // 고스트 터렛의 콜라이더 비활성화
            Collider[] colliders = ghostTurretInstance.GetComponentsInChildren<Collider>();
            foreach (Collider col in colliders)
            {
                if (col != null) col.enabled = false; // null 체크 추가
            }
            // Rigidbody도 kinematic으로 설정
            Rigidbody rb = ghostTurretInstance.GetComponent<Rigidbody>();
            if (rb != null) rb.isKinematic = true;
        }
        ghostTurretInstance.SetActive(true); // 활성화 보장
    }

    // --- 터렛 배치 비활성화 메서드 ---
    void DeactivateTurretPlacement()
    {
        isPlacingTurret = false;
        // currentTurretPrefabToPlace = null; // 초기화 (이제 필요 없습니다.)
        if (ghostTurretInstance != null)
        {
            Destroy(ghostTurretInstance);
            ghostTurretInstance = null;
        }
        Debug.Log("Gun: 터렛 배치 모드 비활성화.");
    }

    // --- 터렛 배치 모드 로직 ---
    void HandleTurretPlacementMode()
    {
        Vector3 desiredPlacementPosition = GetDesiredPlacementPosition();
        NavMeshHit hit;

        // NavMesh.SamplePosition을 사용하여 유효한 NavMesh 위에 터렛을 배치할 수 있는지 확인
        if (NavMesh.SamplePosition(desiredPlacementPosition, out hit, placementRange, NavMesh.AllAreas))
        {
            Vector3 validPlacementPosition = hit.position;
            if (ghostTurretInstance != null)
            {
                ghostTurretInstance.SetActive(true);
                // 지면 위에 살짝 띄우기 위해 Y값 조정
                ghostTurretInstance.transform.position = validPlacementPosition + Vector3.up * 0.1f;
            }

            // 터렛 설치 버튼 (예: HandTrigger)
            if (ARAVRInput.GetDown(ARAVRInput.Button.HandTrigger))
            {
                Instantiate(turretPrefabToDeploy, validPlacementPosition, Quaternion.identity); // currentTurretPrefabToPlace 대신 turretPrefabToDeploy 사용
                Debug.Log("Gun: 터렛이 배치되었습니다!");
                DeactivateTurretPlacement();
            }
        }
        else
        {
            // 유효한 위치가 아니면 고스트 터렛 비활성화
            if (ghostTurretInstance != null)
            {
                ghostTurretInstance.SetActive(false);
                //Debug.Log("Gun: 유효한 터렛 배치 위치를 찾을 수 없습니다."); // 디버그용
            }
        }

        // 터렛 배치 취소 버튼 (예: Button.One)
        if (ARAVRInput.GetDown(ARAVRInput.Button.One))
        {
            DeactivateTurretPlacement();
        }
    }

    // --- 총 발사 로직 ---
    void HandleGunFireMode()
    {
        if (ARAVRInput.GetDown(ARAVRInput.Button.IndexTrigger))
        {
            ARAVRInput.PlayVibration(ARAVRInput.Controller.RTouch);
            Ray ray = new Ray(ARAVRInput.RHandPosition, ARAVRInput.RHandDirection);
            RaycastHit hitInfo;
            int playerLayer = LayerMask.NameToLayer("Player");
            int towerLayer = LayerMask.NameToLayer("Tower");
            // 플레이어와 타워 레이어를 제외한 모든 레이어 마스크 생성
            int layerMask = ~((1 << playerLayer) | (1 << towerLayer));

            if (Physics.Raycast(ray, out hitInfo, 200, layerMask))
            {
                Debug.Log($"Gun: 충돌한 오브젝트: {hitInfo.transform.name}");
                DroneAI dron = hitInfo.transform.GetComponentInParent<DroneAI>();
                if (dron != null)
                {
                    Debug.Log("Gun: DroneAI 피격 감지됨");
                    dron.OnDamageProcess(1);
                    return;
                }
                BossAI dron2 = hitInfo.transform.GetComponentInParent<BossAI>();
                if (dron2 != null)
                {
                    Debug.Log("Gun: BallRobotAI 피격 감지됨");
                    dron2.OnDamageProcess(1);
                    return;
                }
                Debug.Log("Gun: 맞긴 했는데 타겟 아님");
                bulletEffect.Stop();
                bulletEffect.Play();
                bulletImpact.forward = hitInfo.normal;
                bulletImpact.position = hitInfo.point;
            }
        }
    }

    // --- 터렛을 배치할 원하는 위치를 반환 (플레이어의 시야 방향) ---
    private Vector3 GetDesiredPlacementPosition()
    {
        // Crosshair Transform을 사용하여 Raycast를 수행 (VR 환경에 적합)
        Ray ray = new Ray(crosshair.position, crosshair.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, placementRange, placementLayer))
        {
            return hit.point;
        }
        // Raycast에 아무것도 맞지 않으면, Crosshair의 전방 일정 거리 지점을 반환
        return crosshair.position + crosshair.forward * (placementRange / 2f);
    }

    // --- Gun 스크립트 자체의 OnTriggerEnter는 이제 필요 없으므로 제거하거나 주석 처리 ---
    // private void OnTriggerEnter(Collider other)
    // {
    //     if (other.CompareTag("TurretPackItem"))
    //     {
    //         Debug.Log("Gun: TurretPackItem 획득 감지! (이 로직은 TurretPack.cs로 이동됨)");
    //         // ActivateTurretPlacement(turretPrefabToDeploy); // 이 부분은 TurretPack.cs에서 호출됩니다.
    //         // Destroy(other.gameObject);
    //     }
    // }

    // --- 고스트 터렛의 투명도 및 색상을 설정하는 도우미 함수 ---
    private void ApplyGhostTurretTint(GameObject ghostObj, Color color)
    {
        Renderer[] renderers = ghostObj.GetComponentsInChildren<Renderer>(true);
        foreach (Renderer renderer in renderers)
        {
            foreach (Material mat in renderer.materials)
            {
                // 표준 셰이더의 렌더링 모드를 Fade/Transparent로 변경
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.DisableKeyword("_ALPHATEST_ON");
                mat.EnableKeyword("_ALPHABLEND_ON");
                mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                mat.renderQueue = 3000; // Transparent 렌더 큐

                mat.color = color; // 색상과 투명도 설정
            }
        }
    }
}