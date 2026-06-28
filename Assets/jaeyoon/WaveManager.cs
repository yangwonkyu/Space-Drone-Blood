using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class WaveManager : MonoBehaviour
{
    public DroneData normalDrone;
    public DroneData heavyDrone;
    public DroneData fastDrone;

    public DroneManager droneManager;
    public Text waveMessageText;
    public Text waveNumberText;

    private float waveTimer = 0f;
    private float waveDuration = 15f;
    private int currentWave = 1;
    private bool isWaiting = false;

    [Header("보스 관련")]
    public BossSpawner bossSpawner; 
    // bossPrefab, bossSpawnPoint는 제거됨

    [Header("보스 경고 UI")]
    public CanvasGroup warningPanel;
    public Text warningText;

    private void Start()
    {
        StartCoroutine(StartNextWave(currentWave));
    }

    private void Update()
    {
        if (!isWaiting)
        {
            waveTimer += Time.deltaTime;

            if (waveTimer >= waveDuration)
            {
                isWaiting = true;
                Debug.Log($"웨이브 {currentWave} 종료");

                if (currentWave < 3)
                {
                    StartCoroutine(WaitBeforeNextWave(currentWave + 1));
                }
                else if (currentWave == 3)
                {
                    StartCoroutine(WaitBeforeNextWave(4)); // 보스 웨이브로 전환
                }
            }
        }

        if (waveNumberText != null)
        {
            waveNumberText.text = $"STAGE {Mathf.Min(currentWave, 3)}";
        }
    }

    IEnumerator StartNextWave(int wave)
    {
        Debug.Log($"웨이브 {wave} 시작까지 대기...");

        if (waveMessageText != null)
        {
            waveMessageText.gameObject.SetActive(true);
            waveMessageText.text = "적들이 몰려옵니다!!!";
        }
        yield return new WaitForSeconds(2f);

        if (waveMessageText != null)
            waveMessageText.gameObject.SetActive(false);

        waveTimer = 0f;
        isWaiting = false;
        currentWave = wave;

        Debug.Log($"웨이브 {wave} 시작!");
        SetWave(wave);
    }

    IEnumerator WaitBeforeNextWave(int nextWave)
    {
        if (nextWave <= 3 && waveMessageText != null)
        {
            waveMessageText.gameObject.SetActive(true);
            waveMessageText.text = "적의 기세가 꺾였습니다.\n남은 적들을 처치하세요!";
            yield return new WaitForSeconds(2f);
            waveMessageText.gameObject.SetActive(false);

            yield return new WaitForSeconds(18f); // 총 20초 대기
        }

        if (nextWave == 4)
        {
            StartCoroutine(StartBossStage());
        }
        else
        {
            StartCoroutine(StartNextWave(nextWave));
        }
    }

    void SetWave(int wave)
    {
        switch (wave)
        {
            case 1:
                droneManager.droneDataList = new DroneData[] { normalDrone };
                break;
            case 2:
                droneManager.droneDataList = new DroneData[] { normalDrone, heavyDrone };
                break;
            case 3:
                droneManager.droneDataList = new DroneData[] { heavyDrone, fastDrone };
                break;
        }

        Debug.Log($"드론 구성 변경 (웨이브 {wave})");
    }

    IEnumerator StartBossStage()
    {
        StartCoroutine(ShowBossWarning());
        yield return new WaitForSeconds(2f);

        if (waveMessageText != null)
            waveMessageText.gameObject.SetActive(false);

        waveTimer = 0f;
        isWaiting = false;

        currentWave = 4;
        droneManager.enabled = false;

        SpawnBoss();
    }

    void SpawnBoss()
    {
        if (bossSpawner != null)
        {
            bossSpawner.SpawnBoss();
        }
        else
        {
            Debug.LogWarning("BossSpawner가 연결되지 않았습니다.");
        }
    }

    IEnumerator ShowBossWarning()
    {
        if (warningPanel != null && warningText != null)
        {
            warningText.text = "WARNING!";
            warningPanel.alpha = 1f;
            warningPanel.gameObject.SetActive(true);

            float flashTime = 0.5f;
            for (int i = 0; i < 4; i++)
            {
                warningText.enabled = true;
                yield return new WaitForSeconds(flashTime);
                warningText.enabled = false;
                yield return new WaitForSeconds(flashTime);
            }

            warningPanel.alpha = 0f;
            warningPanel.gameObject.SetActive(false);
        }
    }
}
