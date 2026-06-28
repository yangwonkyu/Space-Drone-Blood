using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class BallRobotAI : MonoBehaviour
{
    enum DroneState //드론의 상태 상수 정의
    {
        Idle,
        Move,
        Attack,
        Damage,
        Die
    }
    DroneState state = DroneState.Idle; //초기 시작 상태는 Idle로 설정
    public float idleDelayTime = 2f; //대기 상태의 지속시간
    float currentTime; //경과 시간

    public float moveSpeed = 1; //공격 속도
    Transform tower; //타워위치(타겟위치)
    NavMeshAgent agent; //내비매쉬 에이전트 컴포넌트
    public float attackRange = 3; //타워와 3미터 거리면 공격 시작
    public float attackDelayTime = 2; //공격 딜레이 시간

    // private 변수도 유니티 에디터에서 보이게 하는 어트리뷰트
    [SerializeField] //private속성 이지만 에디터에 노출이 된다.
    int hp = 5;
    //폭발효과 오브젝트
    Transform explosion;
    ParticleSystem expEffect;
    AudioSource expAudio;

    // Start is called before the first frame update
    void Start()
    {
        tower = GameObject.Find("Tower").transform; //타워 오브젝트의 위치를 얻어오기
        explosion = GameObject.Find("Explosion").transform; //폭발 효과 오브젝트의 위치를 얻어오기
        agent = GetComponent<NavMeshAgent>(); //내비매쉬 에이전트 컴포넌트 얻어오기
        //agent.enabled = false;
        agent.isStopped = true;
        agent.speed = moveSpeed; //이동 속도 설정

        expEffect = explosion.GetComponent<ParticleSystem>(); //폭발 효과 파티클 시스템 컴포넌트 얻어오기
        expAudio = explosion.GetComponent<AudioSource>(); //폭발 효과 오디오 소스 컴포넌트 얻어오기


    }

    // Update is called once per frame
    void Update()
    {
        switch (state)
        {
            case DroneState.Idle:
                Idle();
                break;
            case DroneState.Move:
                Move();
                break;
            case DroneState.Attack:
                Attack();
                break;
            case DroneState.Damage:
                Damage();
                break;
            case DroneState.Die:
                Die();
                break;
        }
    }
    void Idle()
    {
        // 시간 재기
        currentTime += Time.deltaTime;
        if (currentTime > idleDelayTime) //idleDelayTime이 경과되면
        {
            agent.isStopped = false;
            state = DroneState.Move; //상태를 Move로 변경
        }
    }
    void Move()
    {
        Vector3 targetPos = tower.position;
        targetPos.y = 1f;

        if (agent.isOnNavMesh)
        {
            agent.SetDestination(targetPos);
        }

        if (Vector3.Distance(transform.position, tower.position) < attackRange)
        {
            agent.isStopped = true; // 공격 시작 전 정지
            state = DroneState.Attack;
        }
    }

    void Attack()
    {
        currentTime += Time.deltaTime;
        if (currentTime > attackDelayTime) //공격 딜레이 시간이 경과되면
        {
            // 타워의 체력을 감소
            Tower.Instance.HP -= 1; //HP 프로퍼티의 Set함수가 실행되어 깜빡거리는 효과 재생
                                    // 피격 이펙트 효과


            currentTime = 0; //경과 시간 초기화
        }
    }
    public void OnDamageProcess(int damage)
    {
        hp--; //볼로봇의 체력 감소
        if (hp > 0)
        {
            state = DroneState.Damage;
            StopAllCoroutines(); //기존 진행 중인 코루틴 해제
            StartCoroutine(Damage());
        }
        // 죽었다면 폭발 이펙트 재생, 드론 파괴
        else
        {

            state = DroneState.Die;
        }
    }
    IEnumerator Damage()
    {
        agent.enabled = false; //내비매쉬 에이전트 비활성화
        Material mat = GetComponentInChildren<MeshRenderer>().material; //드론의 렌더러 컴포넌트의 머티리얼 얻어오기
        Color originalcolor = mat.color; //드론의 머티리얼 색상 얻어오기
        mat.color = Color.red; //드론의 머티리얼 색상을 빨간색으로 변경
        //GetComponent<MeshRenderer>().enabled = false;
        yield return new WaitForSeconds(0.1f); // 0.1초 대기
        //GetComponent<MeshRenderer>().enabled = true; //렌더러 다시 활성화
        // 원래 색상으로 되돌리기
        mat.color = originalcolor;
        // 상태를 Idle로 변경
        state = DroneState.Idle;
        currentTime = 0; //경과 시간 초기화
    }
    void Die()
    {
        agent.enabled = false; //내비매쉬 에이전트 비활성화
        explosion.position = transform.position; //폭발 이펙트 위치 설정
        expEffect.Play(); //폭발 이펙트 재생
        expAudio.Play(); //폭발 이펙트 사운드 재생
        // 킬 카운트 증가
        SkillUIManagement.Instance?.AddKillCount();
        Destroy(gameObject);
    }
}
