using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float speed = 5f;
    CharacterController cc;

    public float jumpPower = 5; // 점프 파워
    public int jumpCount = 0; // 점프 횟수 제한
    bool isJumping = false; // 점프 중인지 여부


    // 중력가속도
    public float gravity = -20f;
    // 수직 속도
    float yVelocity = 0f;
    // Start is called before the first frame update
    void Start()
    {
        cc = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        // 사용자 입력을 받음
        float h = ARAVRInput.GetAxis("Horizontal");
        float v = ARAVRInput.GetAxis("Vertical");

        // 방향을 정함
        Vector3 dir = new Vector3(h, 0, v);
        //사용자가 바라보는 방향으로 전환
        dir = Camera.main.transform.TransformDirection(dir);
        
        dir.y = yVelocity; // 수직 속도를 방향에 추가
        // 이동
        cc.Move(dir * speed * Time.deltaTime);

        // 중력 적용한 수직 방향 추가
        yVelocity += gravity * Time.deltaTime;
        if(cc.isGrounded)
        {
            // 바닥에 닿아있으면 수직 속도를 0으로 초기화
            yVelocity = 0f;
            isJumping = true; 
            jumpCount = 0; // 바닥에 닿았을 때 점프 횟수 초기화
        }
        if(ARAVRInput.GetDown(ARAVRInput.Button.Two, ARAVRInput.Controller.RTouch) && isJumping)
        {
            
            // 점프 버튼을 눌렀을 때 수직 속도에 점프 파워를 추가
            yVelocity = jumpPower;
            jumpCount++;
            // 점프 횟수 증가
            if(jumpCount > 2)
            {
                isJumping = false;
                yVelocity = 0f;
            }

        }
       
    }
}
