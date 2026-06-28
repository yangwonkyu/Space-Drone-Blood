using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("스코어")]
    public int score = 0;
    public Text scoreText;

    [Header("타이머")]
    public float playTime = 0f; // 누적 시간
    public Text timerText;      // UI 연결

   /* [Header("타워HP")]
    public Image towerhp;*/

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // 씬 이동해도 유지
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        // 시간 누적
        playTime += Time.deltaTime;
        UpdateTimerUI();
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {score}";
        }
    }

    void UpdateTimerUI()
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(playTime / 60f);
            int seconds = Mathf.FloorToInt(playTime % 60f);
            timerText.text = $"Time: {minutes:00}:{seconds:00}";
        }
    }
}
