using RusticStack.Constant;
using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class GamePlayManager : MonoBehaviour
{
    public TMPro.TMP_Text ScoreTextUI;
    public static GamePlayManager Instance { get; private set; }
    [Header("References")]
    [NotEditable] private GameConstants constants;
    [SerializeField] private GameObject GamePlayPrefab;
    private Vector3 SpawnPos = new Vector3(-3.352923f, -0.6339999f, -0.02123093f);
    public event Action OnGameStarted;
    public event Action<int> OnScoreChanged;
    public bool _gameActive = false;
    private GameObject GamePlayLogic;
    public GameConstants GetConstants() => constants;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Update()
    {
        if (EventSystem.current.IsPointerOverGameObject())
            return;
    }
    public void StartGame()
    {
        Debug.Log("GAME: StartGame()");
        Time.timeScale = 1f;
        if (GamePlayLogic == null)
        {
            GamePlayLogic = Instantiate(GamePlayPrefab, SpawnPos, Quaternion.identity);
        }
        AppStateManager.Instance.SetGameplay();

        _gameActive = true;

        if (PowerUps.instance != null) PowerUps.instance.ResetPowerUps();

        DataManager.Instance.ResetScore();

        GroundCollision.Instance?.resetValues();
        GamePlayUI.Instance.ResetValues();
        OnGameStarted?.Invoke();
    }
    public void EndGame()
    {
        _gameActive = false;

        if (GamePlayLogic != null)
        {
            GameMechanics.Instance.ResetGameState();
            Destroy(GamePlayLogic);
            GamePlayLogic = null;
        }
    }

    public void TriggerGameOver(GameOverType type)
    {
        _gameActive = false;
        Debug.Log($"GAME OVER → {type}");
        GamePlayUI.Instance.PlayGameOverAnimation(type);
        AppStateManager.Instance.ShowOverlay("FinalScorePopUp");
    }

    public void RestartGame()
    {
        DataManager.Instance.SaveBestScoreIfNeeded(); // Save best score before retrying
        GameMechanics.Instance.ResetGameState();  // Reset game state
        StartGame();
    }
    public void UpdateScoreUI()
    {
        int score = DataManager.Instance.GetCurrentScore();
        ScoreTextUI.text = score.ToString();
        OnScoreChanged?.Invoke(score);
    }
    
    public bool TriggerTowerStraightner()
    {
        if (!_gameActive) return false;
        PowerUps.instance.TowerMovement();
       bool res = PowerUps.instance.StraightTower();
        return res;
    }
    public bool TriggerUndoMagnet()
    {
        if (!_gameActive) return false;
        bool res = PowerUps.instance.UndoFunction();
        return res;
    }
}
