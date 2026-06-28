using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class TeleportStraight : MonoBehaviour
{
    // Start is called before the first frame update
    // 텔레포트 표시 ui
    public Transform teleportCircleUI;
    // 선을 그릴 렌더러
    LineRenderer lr;
    // 최초의 텔레포트 UI의 크기
    Vector3 originScale = Vector3.one * 0.02f;

    // 워프 사용 여부
    public bool isWarp = false;
    // 워프에 걸리는 시간
    public float warpTime = 0.1f;
    // 사용하고 있는 포스트프로세싱 볼륨컴포넌트
    public PostProcessVolume post;
    void Start()
    {
        teleportCircleUI.gameObject.SetActive(false);
        lr = GetComponent<LineRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        // 버튼을 눌렀다면
        if (ARAVRInput.GetDown(ARAVRInput.Button.One, ARAVRInput.Controller.LTouch))
        {
            lr.enabled = true;
        }
        //버튼에 손을 떼면
        else if(ARAVRInput.GetUp(ARAVRInput.Button.One, ARAVRInput.Controller.LTouch))
        {
            
            // 선을 그리는 렌더러 비활성화
            lr.enabled = false;
            if(teleportCircleUI.gameObject.activeSelf)
            {
                if(isWarp == false) // 워프가 사용중이 아니라면
                {
                    // 캐릭터 컨트롤러 컴포넌트 비활성화
                    GetComponent<CharacterController>().enabled = false;
                    // 텔레포트 UI의 위치로 캐릭터 이동
                    transform.position = teleportCircleUI.position + Vector3.up;
                    // 캐릭터 컨트롤러 컴포넌트 활성화
                    GetComponent<CharacterController>().enabled = true;
                }
                else // 워프가 사용중이라면
                {
                    StartCoroutine(Warp()); // 워프 코루틴 시작
                }
                
            }
            // 텔레포트 UI 비활성화
            teleportCircleUI.gameObject.SetActive(false);
        }

        if (ARAVRInput.Get(ARAVRInput.Button.One, ARAVRInput.Controller.LTouch))
        {
            // 왼손을 기준으로 레이를 생성
            Ray ray = new Ray(ARAVRInput.LHandPosition, ARAVRInput.LHandDirection);
            RaycastHit hitinfo;

            //Terrain만 Ray충돌 검출
            int layer = 1 << LayerMask.NameToLayer("Terrain");
            if (Physics.Raycast(ray, out hitinfo, 200, layer))
            {
                // 부딪힌 지점에 텔레포트 UI 표시
                lr.SetPosition(0, ray.origin);
                lr.SetPosition(1, hitinfo.point);
                // 텔레포트 UI 활성화
                teleportCircleUI.gameObject.SetActive(true);
                // 텔레포트 UI위치와 방향 설정
                teleportCircleUI.position = hitinfo.point;
                teleportCircleUI.forward = hitinfo.normal;
                // 텔레포트의 ui가 거리에따라 보정되도록 설정
                teleportCircleUI.localScale = originScale * Mathf.Max(1, hitinfo.distance);
            }
            else
            {
                // Ray충돌이 발생하지 않으면
                // 라인렌더러의 끝점을 200으로 설정
                lr.SetPosition(0, ray.origin);
                lr.SetPosition(1, ray.origin + ARAVRInput.LHandPosition * 200);
                // 텔레포트는 화면에서 비활성화
                teleportCircleUI.gameObject.SetActive(false);

            }
        }
    }

    IEnumerator Warp()
    {
        // 워프 느낌을 표현할 모션 블러
        MotionBlur blur;
        // 워프 시작 지점
        Vector3 pos = transform.position;
        // 목적지점은 텔레포트 UI의 위치 + 위쪽 방향
        Vector3 targetPos = teleportCircleUI.position + Vector3.up;
        // 워프경과 시간
        float currentTime = 0f;
        // 포스트 프로세싱에서 사용 중인 프로파일에서 모션 블러 설정을 가져옴
        post.profile.TryGetSettings<MotionBlur>(out blur);
        // 워프 시작전 블러 활성화
        blur.active = true;
        GetComponent<CharacterController>().enabled = false;
        // 경과 시간이 워프보다 짧은 시간동안 이동 처리
        while(currentTime < warpTime)
        {
            // 경과 시간 재기
            currentTime += Time.deltaTime;
            // 워프 시작점에서 도착점에 도착하기 위해 워프시간 동안 이동
            transform.position = Vector3.Lerp(pos, targetPos, currentTime/warpTime);
            //코루틴 대기
            yield return null;
        }
        // 텔레포트 UI의 위치로 캐릭터 이동
        transform.position = teleportCircleUI.position + Vector3.up;
        // 캐릭터 컨트롤러 컴포넌트 활성화
        GetComponent<CharacterController>().enabled = true;
        // 워프가 끝나면 모션 블러 비활성화
        blur.active = false;
    }
}
