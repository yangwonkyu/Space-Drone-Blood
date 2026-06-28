using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class SkillUIManagement : MonoBehaviour
{

    public static SkillUIManagement Instance; // 싱글턴 접근용
    //킬카운트 변수
    public float killcount;

    //스킬 쿨타임 이미지 변수
    public Image[] skillCoolTimeImage;

    //스킬 쿨타임 텍스트 변수
    public Text[] skillCoolTimeText;

    // 각 스킬이 원하는 킬 수
    public int[] requiredKills = new int[3] {10, 1, 15};

    // 각 스킬 가능 여부
    public bool[] skillAvailable = new bool[3] { false, false, false };

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < skillCoolTimeImage.Length; i++)
        {
            if (killcount >= requiredKills[i])
            {
                skillAvailable[i] = true;
                skillCoolTimeText[i].text = "Ready!";
                skillCoolTimeImage[i].fillAmount = 0f;
            }
            else
            {
                skillAvailable[i] = false;
                float progress = Mathf.Clamp01(killcount / requiredKills[i]);
                skillCoolTimeImage[i].fillAmount = 1f - progress;
                skillCoolTimeText[i].text = $"{Mathf.Min((int)killcount, requiredKills[i])} / {requiredKills[i]}";
            }
        }
    }

    public bool TryUseSkill(int skillIndex)
    {
        if (skillAvailable[skillIndex])
        {
            killcount = 0; 
            skillAvailable[skillIndex] = false;
            return true;
        }

        return false;
    }


    public void AddKillCount()
    {
        killcount++;
        Debug.Log($"킬 수 증가! 현재: {killcount}");
    }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
