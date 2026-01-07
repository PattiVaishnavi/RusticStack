using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{

    public static GameOverUI Instance;
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private TextMeshProUGUI bestScoreText;
    [SerializeField] private Button homeButton;
    [SerializeField] private Button retryButton;


    private void Start()
    {
        Instance = this;
    }
    private void OnEnable()
    {
        var result = DataManager.Instance.GetFinalResult();
        
       // finalScoreText.text = result.finalScore.ToString();
        AddScoreAnimation(result.finalScore);
        bestScoreText.text = result.bestScore.ToString();


        // Add button listeners
        homeButton.onClick.AddListener(OnHomeButtonClicked);
        retryButton.onClick.AddListener(OnRetryButtonClicked);
    }
    public void AddScoreAnimation(int fianlScore)
    {
       // int currentScore = 0;
        int displayedScore = 0;
        finalScoreText.text = displayedScore.ToString();

        int targetScore = fianlScore; // Increment score by 1, adjust as needed

        // Use DOTween to animate the 'displayedScore' from its current value to the target
        DOTween.To(() => displayedScore, x => displayedScore = x, targetScore, 1.5f) // Tween for 1.5 seconds
            .OnUpdate(() => {
                // Update the UI text every frame during the tween
                finalScoreText.text = displayedScore.ToString();
            })
            .SetEase(Ease.OutBounce); // Optional: add a smooth easing effect
        
    }

    private void OnDisable()
    {
        // Remove listeners to avoid duplicates
        homeButton.onClick.RemoveListener(OnHomeButtonClicked);
        retryButton.onClick.RemoveListener(OnRetryButtonClicked);
    }

    public void OnHomeButtonClicked()
    {

        AudioManager.Instance.PlayMusic("Click");
        Debug.Log("Home Button Clicked");
        DataManager.Instance.SaveBestScoreIfNeeded();
        GamePlayManager.Instance.EndGame();

        // Go to home screen - overlays will be hidden automatically after this frame
        AppStateManager.Instance.SetHome();
        AppStateManager.Instance.HideOverlay("FinalScorePopUp");
    }

    public void OnRetryButtonClicked()
    {

        AudioManager.Instance.PlayMusic("Click");
        Debug.Log("Retry Button Clicked");
        GamePlayManager.Instance.RestartGame();
        AppStateManager.Instance.HideOverlay("FinalScorePopUp");
    }

    public void UpdateScore(int score)
    {
        Debug.Log("Score is getting Updated");
        finalScoreText.text = "Final Score: " + score;
    }
}