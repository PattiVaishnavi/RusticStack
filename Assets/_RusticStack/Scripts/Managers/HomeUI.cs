using DG.Tweening;
using System.Collections;

using UnityEngine;

using UnityEngine.UI;
//using static System.Net.Mime.MediaTypeNames;

public class HomeUI : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button tutorialButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button creditsButton;
    [SerializeField] private Button quitButton; // optional
    [SerializeField] private Button leaderboardButton;
    [SerializeField] private Button AchievementsButton;


    public RectTransform rsLogo;
    public RectTransform childcar;
    public float rsLogoTargetY = 1323f;
    public float childcarTargetY = -2348f;
    public float duration = 1.2f;
    private void OnEnable()
    {
        Time.timeScale = 1f;
        playButton.onClick.AddListener(OnPlayClicked);
        tutorialButton.onClick.AddListener(OnTutorialClicked);
        settingsButton.onClick.AddListener(OnSettingsClicked);
        creditsButton.onClick.AddListener(OnCreditsClicked);
        quitButton?.onClick.AddListener(OnQuitClicked);
        leaderboardButton?.onClick.AddListener(OnLeaderBoardClicked);
        AchievementsButton?.onClick.AddListener(OnAchievementsClicked);
    }

    private void OnDisable()
    {
        RemoveAllListener();
    }
    void RemoveAllListener()
    {
        playButton.onClick.RemoveListener(OnPlayClicked);
        tutorialButton.onClick.RemoveListener(OnTutorialClicked);
        settingsButton.onClick.RemoveListener(OnSettingsClicked);
        creditsButton.onClick.RemoveListener(OnCreditsClicked);
        quitButton?.onClick.RemoveListener(OnQuitClicked);
        leaderboardButton?.onClick.RemoveListener(OnLeaderBoardClicked);
        AchievementsButton?.onClick.RemoveListener(OnAchievementsClicked);
    }

    private void OnPlayClicked()
    {
        RemoveAllListener();
        playButton.transform.DOScale(Vector3.zero, 0.3f).SetEase(Ease.InBack);
         // create a sequence to play animations together
         Sequence  seq = DOTween.Sequence();

        // rsLogo moves UP
        seq.Join(rsLogo.DOAnchorPosY(rsLogoTargetY, duration).SetEase(Ease.InOutQuad));

        //childcar moves DOWN
         
         childcar.gameObject.SetActive(false);
       
        RectTransform obj = Instantiate(childcar,childcar.transform.position,Quaternion.identity, rsLogo.transform);
        obj.gameObject.SetActive(true);
        seq.Join(obj.DOAnchorPosY(childcarTargetY, duration).SetEase(Ease.InOutQuad));
        // After both animations complete → Load Gameplay
        seq.OnComplete(() =>
        {
            AfterHomeanimationComplition();
        });


        AudioManager.Instance.PlayMusic("Click");

    
    }

   void AfterHomeanimationComplition()
    {
        AppStateManager.Instance.SetGameplay();
        // Restart the game
        GamePlayManager.Instance.StartGame();


        // Reset game state
        GameMechanics.Instance.ResetGameState();

        // Save best score before retrying
        DataManager.Instance.SaveBestScoreIfNeeded();
    }

    private void OnTutorialClicked()
    {
        AudioManager.Instance.PlayMusic("Click");
        AppStateManager.Instance.SetTutorial();
    }

    private void OnSettingsClicked()
    {
        AudioManager.Instance.PlayMusic("Click");
        AppStateManager.Instance.SetSettings();
    }

    private void OnCreditsClicked()
    {
        AppStateManager.Instance.SetCredits();
    }

    private void OnQuitClicked()
    {
        AudioManager.Instance.PlayMusic("Click");
        UnityEngine.Application.Quit();
    }
    private void OnLeaderBoardClicked()
    {
        AudioManager.Instance.PlayMusic("Click");
        AppStateManager.Instance.ShowOverlay("Achievement");
    }
    private void OnAchievementsClicked()
    {
        AudioManager.Instance.PlayMusic("Click");
        AppStateManager.Instance.ShowOverlay("LeaderBoard");
    }

}