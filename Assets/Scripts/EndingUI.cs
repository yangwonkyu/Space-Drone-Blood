using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class EndingUI : MonoBehaviour
{
    public Text scoreText;
    public Text timeText;

    private void Start()
    {
        int score = GameManager.Instance.score;
        float time = GameManager.Instance.playTime;
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);

        scoreText.text = $"{score}";
        timeText.text = $"{minutes:00}:{seconds:00}";
    }


    public void OnStart() // 게임 시작버튼을 누르면 호출되는 함수
    {
        ResetGame();
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainScene");
    }
    public void OnIntro() // 게임 시작버튼을 누르면 호출되는 함수
    {
        ResetGame();
        Time.timeScale = 1f;
        SceneManager.LoadScene("IntroScene");
    }
    public void OnExit() // 게임 종료버튼 누르면 호출되는 함수
    {
        Application.Quit();
    }
    public void ResetGame()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.score = 0;
            GameManager.Instance.playTime = 0f;
        }
    }
}
