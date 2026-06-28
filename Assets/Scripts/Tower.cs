using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Tower : MonoBehaviour
{
    public static Tower Instance; //Tower의 싱글톤 객체
    //데미지 표현할 UI
    public Transform damageUI;
    public Image currentImg;
    public Image damageImage; // 현재 데미지/회복 효과를 표시하는 Image
    public int initialHP = 10; //멤버변수, 필드
    public GameObject gameoverui;
    public
    int _hp = 0;

    public Image hpBarImage;
    public int HP
    {
        get => _hp;
        set
        {
            _hp = value;

            if (this != null && gameObject != null)
            {
                // HP 변경 시 데미지 이벤트만 호출하도록 유지 (회복 이벤트는 HealthPack에서 직접 호출)
                // 현재 진행 중인 모든 코루틴을 중지하여 중복 효과를 방지
                StopAllCoroutines();
                StartCoroutine(DamageEvent()); // 체력 변화 시 기본적으로 데미지 효과 (빨간색)
            }

            if (hpBarImage != null)
                hpBarImage.fillAmount = (float)_hp / initialHP;

            if (_hp <= 0 && gameObject != null)
            {
                Destroy(gameObject);
                if (gameoverui != null)
                    gameoverui.SetActive(true);
            }
        }
    }
    public float damageTime = 0.1f;
    private Color originalDamageImageColor; // damageImage의 원래 색상을 저장할 변수

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this; //싱글톤 객체 값 할당
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        _hp = initialHP; //초기 체력 설정
        // 카메라의 nearClipPlane 값을 저장
        float z = Camera.main.nearClipPlane + 0.1f;
        // 데미지 UI를 카메라의 자식으로 등록
        damageUI.parent = Camera.main.transform;
        // UI 위치를 카메라의 near 값으로 설정
        damageUI.localPosition = new Vector3(0, 0, z); //카메라의 z축 위치에 맞춰서 UI 위치 설정
        damageImage.enabled = false; //초기에는 이미지 비활성화

        // damageImage의 초기 색상을 저장 (원래 색상으로 되돌리기 위함)
        if (damageImage != null)
        {
            originalDamageImageColor = damageImage.color;
        }
    }

    // 데미지 시각 효과 (빨간색)
    IEnumerator DamageEvent()
    {
        if (damageImage != null)
        {
            damageImage.color = Color.red; // 빨간색으로 설정
            damageImage.enabled = true; //이미지 활성화
        }
        yield return new WaitForSeconds(damageTime);
        if (damageImage != null)
        {
            damageImage.enabled = false;
            damageImage.color = originalDamageImageColor; // 원래 색상으로 되돌림
        }
    }

    // 외부에서 호출될 치유 시각 효과 시작 함수
    public void StartHealEffect()
    {
        // 현재 진행 중인 모든 코루틴을 중지하여 중복 효과를 방지
        StopAllCoroutines();
        StartCoroutine(HealEvent());
    }

    // 치유 시각 효과 (연두색)
    IEnumerator HealEvent()
    {
        if (damageImage != null)
        {
            damageImage.color = Color.green; // 연두색으로 설정
            damageImage.enabled = true; //이미지 활성화
        }
        yield return new WaitForSeconds(damageTime);
        if (damageImage != null)
        {
            damageImage.enabled = false;
            damageImage.color = originalDamageImageColor; // 원래 색상으로 되돌림
        }
    }

    void DestroyTower()
    {
        Destroy(gameObject); // 타워의 체력이 0이되면 타워, 플레이어, 카메라가 모두 제거
                             // 맵에 있는 모든 드론 제거

        // 모든 스폰에서 드론 생성 중단

        // 이펙트 생성

    }

    // Update is called once per frame
    void Update()
    {

    }
}