using UnityEngine;

public class TurretPack : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // 충돌한 오브젝트의 태그가 "Player"인지 확인
        if (other.CompareTag("Player"))
        {
            Debug.Log("TurretPack: 플레이어 충돌 감지! Gun 스크립트를 찾습니다.");

            // 플레이어 오브젝트 또는 그 자식에서 Gun 스크립트를 찾습니다.
            // 플레이어의 구조에 따라 GetComponent<Gun>() 또는 GetComponentInParent<Gun>()을 사용할 수도 있습니다.
            Gun playerGunScript = other.GetComponentInChildren<Gun>();

            if (playerGunScript != null)
            {
                // Gun 스크립트의 ActivateTurretPlacement 메서드를 호출하여 터렛 팩 획득을 알립니다.
                // 이때 Gun 스크립트가 어떤 터렛 프리팹을 배치할지 스스로 결정하도록 null을 넘깁니다.
                // Gun 스크립트의 'turretPrefabToDeploy' 변수를 사용할 것입니다.
                playerGunScript.ActivateTurretPlacement(null);
                Debug.Log("TurretPack: 플레이어의 Gun 스크립트에 터렛 팩 획득이 전달되었습니다.");
            }
            else
            {
                Debug.LogWarning("TurretPack: 플레이어 오브젝트나 그 자식에서 Gun 스크립트를 찾을 수 없습니다. Gun 스크립트가 올바른 위치에 붙어있는지 확인하세요.");
            }

            Destroy(gameObject); // 터렛팩 아이템은 획득 후 사라집니다.
            Debug.Log("TurretPack: 획득한 터렛팩 아이템이 씬에서 파괴되었습니다.");
        }
    }
}