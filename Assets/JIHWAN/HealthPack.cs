using UnityEngine;

// 스크립트 파일 이름과 클래스 이름이 'HealthPack'으로 동일해야 합니다.
public class HealthPack : MonoBehaviour
{
    // 인스펙터에서 설정할 수 있는 회복량
    public int healAmount = 2;

    private void OnTriggerEnter(Collider other)
    {
        // 충돌한 오브젝트의 태그가 "Player"인지 확인
        if (other.CompareTag("Player"))
        {
            Debug.Log("HealthPack: 타워 체력 회복 시도!");

            if (Tower.Instance != null)
            {
                Tower.Instance.HP += healAmount; // 타워 체력 회복
                Debug.Log($"타워 체력 {healAmount} 회복! 현재 타워 체력: {Tower.Instance.HP}");

                // 추가: 타워의 치유 시각 효과를 호출 (초록색 점멸)
                Tower.Instance.StartHealEffect();
            }
            else
            {
                Debug.LogWarning("HealthPack: Tower.Instance를 찾을 수 없습니다. 타워가 씬에 없거나, Tower 스크립트가 올바르게 설정되지 않았습니다.");
            }

            Destroy(gameObject); // 헬스팩 아이템 사라짐
        }
    }
}