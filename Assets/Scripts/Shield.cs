using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Shield : MonoBehaviour
{
    public float durationTime = 5f;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(DeactivateAfterDuration());
    }

    IEnumerator DeactivateAfterDuration()
    {
        yield return new WaitForSeconds(durationTime);
        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Drone"))
        {
            Debug.Log("쉴드에 닿은 드론 파괴!");

            var drone = other.GetComponent<BallRobotAI>(); // 정확한 스크립트로 수정!
            if (drone != null)
            {
                drone.OnDamageProcess(999); // 또는 drone.ForceDie();
            }
            else
            {
                Debug.LogWarning("드론 스크립트 없음. 그냥 파괴");
                Destroy(other.gameObject);
            }
        }
    }



    // Update is called once per frame
    void Update()
    {
        
    }
}
