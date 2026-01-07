using System.Collections;
using UnityEngine;

public class GamePlayUI : MonoBehaviour
{

    public static GamePlayUI Instance;
    public TMPro.TMP_Text scoreText;
    public TMPro.TMP_Text TapText;
    [SerializeField] private float duration = 2f;
    [SerializeField] private Transform tutorialPanel;
    [SerializeField] private Transform HighScorePanel;
    private GameOverType GameEndType = GameOverType.NotOverYet;
    private int count = 0;

    public float idleTime = 10f;
    [SerializeField] private float IdleCounter = 0;
    private Coroutine tapTutorialRoutine;


    private void Start()
    {
        count = 0;
        Instance = this;

        if (GamePlayManager.Instance != null)
            GamePlayManager.Instance.ScoreTextUI = scoreText;

        if (DataManager.Instance != null)
        {
            UpdateScoreText(DataManager.Instance.GetCurrentScore());
            DataManager.Instance.OnScoreUpdated += UpdateScoreText;
        }

    }
    private void Update()
    {
        if (GamePlayManager.Instance == null) return;
        if (!GamePlayManager.Instance._gameActive) return;
        if (GameMechanics.Instance == null) return;
        if (IdleCounter == idleTime && GameMechanics.Instance.isIdle) return;

        if (GameMechanics.Instance.isIdle)
        {
            IdleCounter += Time.deltaTime;

            if (IdleCounter >= idleTime)
            {
                IdleCounter = idleTime;
                TapText.gameObject.SetActive(true);
                return;
            }
        }
        else
        {
            TapText.gameObject.SetActive(false);
            GameMechanics.Instance.isIdle = true;
            IdleCounter = 0;

        }
    }
    private void UpdateScoreText(int currentScore)
    {
        if (scoreText != null)
            scoreText.text = currentScore.ToString();
    }

    private void OnDestroy()
    {
        if (DataManager.Instance != null)
        {
            DataManager.Instance.OnScoreUpdated -= UpdateScoreText;
        }
    }

    public void ResetValues()
    {
        GameEndType = GameOverType.NotOverYet;
        tutorialPanel.gameObject.SetActive(false);


    }

    public void ActivateTutorial()
    {
        if (count > 0) return;
        StartCoroutine(showTutorial());
        count++;
    }

    IEnumerator showTutorial()
    {
        tutorialPanel.gameObject.SetActive(true);
        yield return new WaitForSeconds(duration);
        tutorialPanel.gameObject.SetActive(false);
    }

    public void PlayGameOverAnimation(GameOverType type)
    {
        switch (type)
        {
            case GameOverType.DroppedOutside:
                Debug.Log("Playing DroppedOutside animation");
                GameEndType = GameOverType.DroppedOutside;
                break;

            case GameOverType.TowerCollapse:
                Debug.Log("Playing TowerCollapse animation");
                GameEndType = GameOverType.TowerCollapse;
                break;

            case GameOverType.WrongCarPlaced:
                GameEndType = GameOverType.WrongCarPlaced;
                Debug.Log("Playing WrongCarPlaced animation");
                break;
        }
    }

    public GameOverType GetGameOverType()
    {
        return GameEndType;
    }

}


