using UnityEngine;
using UnityEngine.UI;

public class PausePopupFunctionality : MonoBehaviour
{
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button homeButton;

    private void OnEnable()
    {
        resumeButton.onClick.AddListener(OnResumeClicked);
        restartButton.onClick.AddListener(OnRestartClicked);
        homeButton.onClick.AddListener(OnHomeClicked);
    }

    private void OnDisable()
    {
        resumeButton.onClick.RemoveListener(OnResumeClicked);
        restartButton.onClick.RemoveListener(OnRestartClicked);
        homeButton.onClick.RemoveListener(OnHomeClicked);
    }

    private void OnResumeClicked()
    {
        Time.timeScale = 1f;
        AudioManager.Instance.PlayMusic("Click");
        AppStateManager.Instance.HideOverlay("Pause");
    }

    private void OnRestartClicked()
    {
        Debug.Log("Retry Button Clicked");
        DataManager.Instance.SaveBestScoreIfNeeded();// Save best score before retrying
        GamePlayManager.Instance.RestartGame();
        AudioManager.Instance.PlayMusic("Click");
        AppStateManager.Instance.HideOverlay("Pause");
    }

    private void OnHomeClicked()
    {
        Time.timeScale = 1f;
        DataManager.Instance.SaveBestScoreIfNeeded();
        GamePlayManager.Instance.EndGame();
        AppStateManager.Instance.HideOverlay("Pause");
        AudioManager.Instance.PlayMusic("Click");
        AppStateManager.Instance.SetHome();
    }
}
