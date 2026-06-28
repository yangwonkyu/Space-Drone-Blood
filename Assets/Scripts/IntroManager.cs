using UnityEngine;
using UnityEngine.UI; // Canvas Group 대신 GameObject.SetActive를 사용하므로 필수는 아니지만, 다른 UI 기능이 있다면 유지해도 무방합니다.
using UnityEngine.SceneManagement;

public class IntroManager : MonoBehaviour
{
    public GameObject gameDescriptionPanel; // 게임 설명 패널 (전체)
    public GameObject mainUIPanel;        // 인트로 씬의 메인 UI 패널 GameObject

    void Start()
    {
        // 게임 시작 시 설명 패널을 비활성화 (숨기기)
        if (gameDescriptionPanel != null)
        {
            gameDescriptionPanel.SetActive(false);
        }
        else
        {
            Debug.LogWarning("게임 설명 패널이 IntroManager 스크립트에 할당되지 않았습니다!");
        }

        // 시작 시 메인 UI 패널은 활성화 (보이게)
        if (mainUIPanel != null)
        {
            mainUIPanel.SetActive(true);
        }
    }

    public void ShowDescriptionPanel() // '게임 설명' 버튼에 연결할 함수: 설명 패널을 활성화
    {
        if (gameDescriptionPanel != null)
        {
            gameDescriptionPanel.SetActive(true);
            Debug.Log("게임 설명 패널이 활성화되었습니다.");

            // 설명 패널이 열리면 기존 메인 UI 패널을 비활성화 (화면에서 안 보이게)
            if (mainUIPanel != null)
            {
                mainUIPanel.SetActive(false);
                Debug.Log("메인 UI 패널이 비활성화되었습니다.");
            }
        }
    }

    public void HideDescriptionPanel() // '닫기' 버튼에 연결할 함수: 설명 패널을 비활성화
    {
        if (gameDescriptionPanel != null)
        {
            gameDescriptionPanel.SetActive(false);
            Debug.Log("게임 설명 패널이 비활성화되었습니다.");

            // 설명 패널이 닫히면 기존 메인 UI 패널을 다시 활성화 (다시 보이게)
            if (mainUIPanel != null)
            {
                mainUIPanel.SetActive(true);
                Debug.Log("메인 UI 패널이 활성화되었습니다.");
            }
        }
    }

    public void OnStart() // 게임 플레이버튼을 누르면 호출되는 함수
    {
        SceneManager.LoadScene("Main");
    }

    public void OnHowToPlay() // 게임 설명 창 호출
    {
        ShowDescriptionPanel();
        Debug.Log("OnHowToPlay 버튼이 눌렸고, 게임 설명 패널을 활성화합니다.");
    }

    public void OnExit() // 게임 종료버튼 누르면 호출되는 함수
    {
        Application.Quit();
    }
}