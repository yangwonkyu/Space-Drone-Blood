using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class DroneAI : MonoBehaviour
{
    public DroneData droneData; // 드론 데이터 연결 (ScriptableObject)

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

    Transform tower; //타워위치(타겟위치)
    NavMeshAgent agent; //내비매쉬 에이전트 컴포넌트
    public float attackRange = 3; //타워와 3미터 거리면 공격 시작

    //폭발효과 오브젝트
    Transform explosion;
    ParticleSystem expEffect;
    AudioSource expAudio;

    // 드론 체력 UI
    public Image hpBarImage; // HPFill 이미지 연결용
    [SerializeField]
    private int currentHp;

    [Header("드론 정보")]
    [SerializeField] private string droneName;
    [SerializeField] private float moveSpeed;
    [SerializeField] private int maxHp;
    [SerializeField] private float attackDelayTime;
    [SerializeField] private int score;

    // 추가: 터렛 팩 드롭 관련 변수
    public GameObject turretPackPrefab; // 유니티 에디터에서 할당할 터렛 팩 프리팹
    [Range(0f, 1f)]
    public float dropChance = 0.05f; // 터렛 팩 드롭 확률 (5%)

    void Start()
    {// 디버그용 변수 초기화 (인스펙터 표시용)
        droneName = droneData.droneName;
        moveSpeed = droneData.moveSpeed;
        maxHp = droneData.maxHp;
        attackDelayTime = droneData.attackDelayTime;

        // 드론 체력
        currentHp = droneData.maxHp;

        tower = GameObject.Find("Tower").transform; //타워 오브젝트의 위치를 얻어오기
        explosion = GameObject.Find("Explosion").transform; //폭발 효과 오브젝트의 위치를 얻어오기

        agent = GetComponent<NavMeshAgent>(); //내비매쉬 에이전트 컴포넌트 얻어오기
        agent.enabled = false;
        agent.speed = droneData.moveSpeed; // 드론별 움직이는 속도 

        expEffect = explosion.GetComponent<ParticleSystem>(); //폭발 효과 파티클 시스템 컴포넌트 얻어오기
        expAudio = explosion.GetComponent<AudioSource>(); //폭발 효과 오디오 소스 컴포넌트 얻어오기

        var renderer = GetComponentInChildren<Renderer>();
        if (renderer != null)
            renderer.material.color = droneData.color;

        UpdateHPBar();
    }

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
        currentTime += Time.deltaTime;
        if (currentTime > idleDelayTime)
        {
            agent.enabled = true;
            state = DroneState.Move;
        }
    }

    void Move()
    {
        if (tower == null)
        {
            agent.enabled = false;
            state = DroneState.Idle;
            return;
        }

        Vector3 targetPos = tower.position;
        targetPos.y = 1f;

        agent.SetDestination(targetPos);

        if (Vector3.Distance(transform.position, tower.position) < attackRange)
        {
            agent.enabled = false;
            currentTime = 0f;
            state = DroneState.Attack;
        }
    }

    void Attack()
    {
        if (Tower.Instance == null)
        {
            state = DroneState.Idle;
            return;
        }

        currentTime += Time.deltaTime;
        if (currentTime > droneData.attackDelayTime)
        {
            Tower.Instance.HP -= 1;
            currentTime = 0;
        }
    }

    public void OnDamageProcess(int damage)
    {
        currentHp -= damage;

        UpdateHPBar();

        if (currentHp > 0)
        {
            state = DroneState.Damage;
            StopAllCoroutines();
            StartCoroutine(Damage());
        }
        else
        {
            state = DroneState.Die;
        }
    }

    IEnumerator Damage()
    {
        agent.enabled = false;
        Material mat = GetComponentInChildren<MeshRenderer>().material;
        Color originalcolor = mat.color;
        mat.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        mat.color = originalcolor;
        state = DroneState.Idle;
        currentTime = 0;
    }

    private void UpdateHPBar()
    {
        if (hpBarImage != null)
        {
            hpBarImage.fillAmount = (float)currentHp / droneData.maxHp;
        }
    }

    void Die()
    {
        agent.enabled = false;
        explosion.position = transform.position;
        expEffect.Play();
        expAudio.Play();
        GameManager.Instance?.AddScore(droneData.score);
        SkillUIManagement.Instance?.AddKillCount();

        // 터렛 팩 드롭 로직 추가
        if (turretPackPrefab != null)
        {
            float randomValue = Random.value; // 0.0f에서 1.0f 사이의 무작위 값
            if (randomValue <= dropChance)
            {
                Instantiate(turretPackPrefab, transform.position, Quaternion.identity);
                Debug.Log("TurretPack이 드롭되었습니다!");
            }
        }

        Destroy(gameObject);
    }
}