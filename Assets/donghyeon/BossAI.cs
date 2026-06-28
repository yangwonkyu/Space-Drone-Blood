using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class BossAI : MonoBehaviour
{
    enum BossState
    {
        Idle,
        Move,
        Attack,
        Damage,
        Stamp,
        Beam,
        Die
    }

    BossState state = BossState.Idle;

    public float moveSpeed = 1.5f;
    Transform tower;
    NavMeshAgent agent;
    public float attackRange = 5f;
    bool isAttacking = false;   
    private float currentTime;

    [SerializeField]
    int hp = 5;

    public ParticleSystem diePrefab;
    // Stamp 공격 변수
    Transform player;
    CharacterController playerController;
    public LayerMask playerLayer;
    public float pushForce = 10f;
    public float pushDuration = 0.5f;
    public float pushCooltime = 5f;
    private float lastPushTime;
    public float detectRadius = 5;
    private float idleDelayTime = 1;
    public GameObject pushEffect;
    // Beam 공격 변수
    public ParticleSystem beamStart;
    public LineRenderer beam;
    public ParticleSystem beamImpact;
    public Transform beamPoint;

    bool hasDied = false;
    void Start()
    {
        tower = GameObject.Find("Tower").transform;
        agent = GetComponent<NavMeshAgent>();
        agent.enabled = false;
        agent.speed = moveSpeed;
        player = GameObject.FindWithTag("Player")?.transform;
        playerController = player.GetComponent<CharacterController>();
    }

    void Update()
    {
        if (hasDied) return;
        DetectAndPush();
        switch (state)
        {
            case BossState.Idle:
                Idle();
                break;
            case BossState.Move:
                Move();
                break;
            case BossState.Attack:
                Attack();
                break;
            case BossState.Damage:
                break;
            case BossState.Stamp:
                break;
            case BossState.Beam:
                Beam();
                break;
            case BossState.Die:
                Die();
                break;
        }
    }

    void DetectAndPush()
    {
        // 보스가 죽은 상태가 아니고, 플레이어가 존재할 때만 작동
        if (state == BossState.Die || player == null)
        {
            return;
        }

        // OverlapSphere로 플레이어 감지
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, detectRadius, playerLayer);

        bool playerDetected = false;
        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.CompareTag("Player"))
            {
                playerDetected = true;
                Debug.Log("player Detected");
                break;
            }
        }

        if (playerDetected)
        {
            if (state != BossState.Stamp && Time.time >= lastPushTime + pushCooltime)
            {
                state = BossState.Stamp; // Stamp 상태로 전환
                StopAllCoroutines(); // 다른 동작 중단
                StartCoroutine(PushPlayer()); // 플레이어 밀어내기 코루틴 시작
                lastPushTime = Time.time;
            }
        }
        else
        {
            // 플레이어가 감지되지 않았고, 현재 Stamp 상태였다면, 이전 상태로 돌아가거나 Idle/Move 상태로 전환
            if (state == BossState.Stamp)
            {
                // 플레이어가 범위 밖에 있을 때 다시 타워로 이동
                state = BossState.Move; // 또는 Idle
            }
        }
    }
    IEnumerator PushPlayer()
    {
        agent.enabled = false;
        Vector3 spawnPos = transform.position + Vector3.down;
        GameObject pushParticle = Instantiate(pushEffect, spawnPos, Quaternion.identity);
        Destroy(pushParticle, 2f);
        float timer = 0f;
        Vector3 pushDirection = (player.position - transform.position).normalized;

        while (timer < pushDuration)
        {
            // CharacterController.Move를 사용하여 플레이어를 밀어냄
            if (playerController != null && playerController.enabled)
            {
                playerController.Move(pushDirection * pushForce * Time.deltaTime);
            }
            timer += Time.deltaTime;
            yield return null;
        }
        state = BossState.Move;
        agent.enabled = true;
    }
    void Idle()
    {
        currentTime += Time.deltaTime;
        if (currentTime >= idleDelayTime)
        {
            state = BossState.Move;
            agent.enabled = true;
        }
    }

    void Move()
    {
        if (!tower) return;
        agent.SetDestination(tower.position);


        Vector3 targetPos = tower.position;
        targetPos.y = 1f;

        if (Vector3.Distance(transform.position, targetPos) <= attackRange)
        {
            state = BossState.Attack;
            agent.isStopped = true; // 이동 멈춤
            agent.enabled = false; // 공격 중에는 NavMeshAgent 비활성화 (선택 사항)
        }
    }

    void Attack()
    {
        if (state != BossState.Stamp && !isAttacking)
        {
            Tower.Instance.HP -= 2;
            Debug.Log("타워 공격!");
            isAttacking = true; // 공격 시작
                                // 일정 시간 후 isAttacking = false 로 설정하여 다음 공격 가능하게 함
            Invoke("ResetAttack", 2f); // 예시: 2초 후 공격 쿨다운
        }
    }
    void ResetAttack()
    {
        isAttacking = false;
        // 공격 후 다시 이동 상태로 전환하거나 Idle 상태로 전환
        state = BossState.Move; // 또는 Idle
        agent.enabled = true;
        agent.isStopped = false;
    }
    void Beam()
    {
        ParticleSystem beam1 = Instantiate(beamStart, beamPoint.position, Quaternion.identity);
    }
    public void OnDamageProcess(int damage)
    {
        hp -= damage;

        if (hp > 0)
        {
            StopAllCoroutines();
            StartCoroutine(Damage());
        }
        else
        {
            state = BossState.Die;
        }
    }

    IEnumerator Damage()
    {
        Material mat = GetComponentInChildren<MeshRenderer>().material;
        Color originalColor = mat.color;
        mat.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        mat.color = originalColor;

        currentTime = 0f;
    }

    void Die()
    {
        if (hasDied) return;
        hasDied = true;

        if (diePrefab != null)
        {
            ParticleSystem dieExplosion = Instantiate(diePrefab, transform.position, Quaternion.identity);
            dieExplosion.Play();
        }

        agent.enabled = false;
        Destroy(gameObject);
    }
}
