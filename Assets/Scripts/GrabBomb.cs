using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class GrabBomb : MonoBehaviour
{
    // 물체를 잡고 있는지 여부
    bool isGrabbing = false;
    // 잡고 있는 물체
    GameObject grabbedObject;
    // 잡을 물체의 종류
    public LayerMask grabbedLayer;
    // 잡을 수 있는 거리
    public float grabRange = 1f;
    // Start is called before the first frame update

    Vector3 prevPos; // 이전 위치 저장용
    Quaternion prevRot; // 이전 회전 저장용
    float throwPower = 10f; // 던질 힘

    // 원거리에서 물체를 잡는 기능 활성화 여부
    public bool isRemotGrab = true;
    // 원격으로 잡을 수 있는 거리
    public float remoteGrabDistance = 20f; 

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // 물체를 잡고 있다면
        if(isGrabbing == false)
        {
            TryGrab();
        }
        else
        {
            TryUnGrab();
        }
    }

    void TryGrab()
    {
        // 오른쪽 핸드 트리거 버튼을 눌렀다면
        if(ARAVRInput.GetDown(ARAVRInput.Button.HandTrigger, ARAVRInput.Controller.RTouch))
        {

            if (isRemotGrab)
            {
                //오른손 방향으로 Ray를 생성
                Ray ray = new Ray(ARAVRInput.RHandPosition, ARAVRInput.RHandDirection);
                RaycastHit hithinfo;
                // 가상의 구(0.5f 반지름)를 발사하여 충돌한 오브젝트 정보를 hithinfo에 저장
                if (Physics.SphereCast(ray, 0.5f, out hithinfo, remoteGrabDistance, grabbedLayer))
                {
                    // 잡고 있는 상태로 변경
                    isGrabbing = true;
                    // 잡을 물체를 설정
                    grabbedObject = hithinfo.collider.gameObject;
                    StartCoroutine(GrabbingAnimator());
                }
                return; // 원격 잡기 기능이 활성화되어 있다면 여기서 종료
            }

            // 일정영역 안에 있는 모든 폭탄을 검출
            Collider[] hitObjects = Physics.OverlapSphere(ARAVRInput.RHandPosition, grabRange, grabbedLayer);
           int closesst = 0;
            for(int i = 1; i < hitObjects.Length; i++)
            {
                // 손과 가장 가까운 물체와의 거리
                Vector3 closestPos = hitObjects[closesst].transform.position;
                float closestDistance = Vector3.Distance(closestPos, ARAVRInput.RHandPosition);
                // 다음 물체와 손의 거리
                Vector3 nextPos = hitObjects[i].transform.position;
                float nextDistance = Vector3.Distance(nextPos, ARAVRInput.RHandPosition);
                // 다음 물체와의 거리가 더 가깝다면
                if (nextDistance < closestDistance)
                { 
                    closesst = i;
                }
            }
            // 잡을 물체가 있다면
            if (hitObjects.Length > 0)
            {
                // 잡고 있는 상태로 변경
                isGrabbing = true;
                // 잡을 물체를 설정
                grabbedObject = hitObjects[closesst].gameObject;
                // 잡은 물체의 위치를 오른손 위치로 설정
                grabbedObject.transform.parent = ARAVRInput.RHand;
                // 물리 기능 정지
                grabbedObject.GetComponent<Rigidbody>().isKinematic = true;

                // 던질 방향을 구하기 위한 오른손 이전 위치 저장
                prevPos = ARAVRInput.RHandPosition;

            }
        }
        
    }

    
    void TryUnGrab()
    {
        // 던질 방향
        Vector3 throwDirection = (ARAVRInput.RHandPosition - prevPos);
        //prevPos = ARAVRInput.RHandPosition; // 위치 기억
        // 오른쪽 핸드 트리거 버튼을 떼었다면
        if (ARAVRInput.GetUp(ARAVRInput.Button.HandTrigger, ARAVRInput.Controller.RTouch))
        {
            // 잡고 있는 상태를 해제
            isGrabbing = false;
            // 물리 기능 활성화
            grabbedObject.GetComponent<Rigidbody>().isKinematic = false;
            // 손에서 폭탄 떼어내기
            grabbedObject.transform.parent = null;
            // 던지기
            //grabbedObject.GetComponent<Rigidbody>().velocity = throwDirection * throwPower;
            grabbedObject.GetComponent<Rigidbody>().velocity = ARAVRInput.RHandDirection * throwPower;
            // 잡은 물체 초기화
            grabbedObject = null;
            
        }
    }

    IEnumerator GrabbingAnimator()
    {
        grabbedObject.GetComponent<Rigidbody>().isKinematic = true; // 물리 기능 정지
        prevPos = ARAVRInput.RHandPosition; // 초기 위치값 지정
        prevRot = ARAVRInput.RHand.rotation; // 초기 회전값 지정
        Vector3 startLocation = grabbedObject.transform.position; // 시작 위치
        Vector3 targetLocation = ARAVRInput.RHandPosition + ARAVRInput.RHandDirection * 0.1f; // 목표 위치

        // 시간을 재기 위한 변수
        float currentTime = 0;
        // 0.2초 동안 물체를 끌어온다.
        float finishTime = 0.2f;
        // 경과율
        float elapsedRate = currentTime / finishTime;
        while(elapsedRate < 1)
        {
            currentTime += Time.deltaTime; // 시간을 재고
            elapsedRate = currentTime / finishTime; // 현재 시간 / 0.2초 = 경과율
            // 위치 보간
            grabbedObject.transform.position = Vector3.Lerp(startLocation, targetLocation, elapsedRate);
            // 회전 보간
            //grabbedObject.transform.rotation = Quaternion.Lerp(prevRot, ARAVRInput.RHand.rotation, elapsedRate);
            yield return null; // 다음 프레임까지 대기
        }

        // 잡은 물체를 손의 자식으로 등록
        grabbedObject.transform.position = targetLocation;
        grabbedObject.transform.parent = ARAVRInput.RHand;
    }
}
