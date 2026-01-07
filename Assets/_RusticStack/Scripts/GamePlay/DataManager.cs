using JetBrains.Annotations;
using System;
using RusticStack.Constant;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class DataManager : MonoBehaviour
{
    // Singleton instance
    public static DataManager Instance { get; private set; }

    [Inject] private GameConstants gameConstants;

    private const string SCORE_KEY = "CURRENT_SCORE";
    private const string BEST_SCORE_KEY = "BEST_SCORE";
    private const string DYNAMIC_HIGH_SCORE_KEY = "DYNAMIC_BEST_SCORE";
    public int FinalScore = 0;
    public int Score = 0;
    public event Action<int> OnNewBestScore;
    public event Action<int> OnScoreUpdated;


    public int NumberOfPlayers = 5;

    [Inject]
    public void Construct(GameConstants gameConstants)
    {
        this.gameConstants = gameConstants;
    }

    private void Awake()
    {
        // Singleton setup
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (!PlayerPrefs.HasKey(BEST_SCORE_KEY))
        {
            PlayerPrefs.SetInt(BEST_SCORE_KEY, 0);
            PlayerPrefs.Save();
        }

        Debug.Log($"DataManager initialized with {NumberOfPlayers} players");
    }

    private void Start()
    {
        //always reset score on first launch of the game -latest update for debug
        ResetScore();

    }

    public int GetCurrentScore()
    {
        return PlayerPrefs.GetInt(SCORE_KEY, 0);
    }

    public int GetBestScore()
    {
        return PlayerPrefs.GetInt(BEST_SCORE_KEY, 0);
    }
    public int GetDynamicBestScore()
    {
        return PlayerPrefs.GetInt(DYNAMIC_HIGH_SCORE_KEY, 0);
    }

    public void UpdateScore()
    {
        highScoreAchieved = false;
        Score += gameConstants.scoreIncementer;
        PlayerPrefs.SetInt(SCORE_KEY, Score);
        PlayerPrefs.Save();
        FinalScore = Score;
        Debug.Log("The final score is " + FinalScore);
        int bestScore = GetBestScore();
        OnScoreUpdated?.Invoke(FinalScore);

        if (FinalScore > bestScore && !PlayerPrefs.HasKey(DYNAMIC_HIGH_SCORE_KEY))
        {
            PlayerPrefs.SetInt(DYNAMIC_HIGH_SCORE_KEY, FinalScore);
            OnNewBestScore?.Invoke(FinalScore);
            Debug.Log("-> New High Score Reached DURING GAMEPLAY");
            if (FinalScore != 1)
                highScoreAchieved = true;
            
        }
        SaveBestScoreIfNeeded();
    }

    private bool highScoreAchieved  = false;

    public bool HasHighScore()
    {
        return highScoreAchieved;
    }

    public void UndoScore()
    {
        Score--;
        if (Score < 0)
        {
            Score = 0;
        }
        PlayerPrefs.SetInt(SCORE_KEY, Score);
        PlayerPrefs.Save();
        OnScoreUpdated?.Invoke(Score);

    }

    public void ResetScore()
    {
        PlayerPrefs.SetInt(SCORE_KEY, 0);
        PlayerPrefs.DeleteKey(DYNAMIC_HIGH_SCORE_KEY);
        PlayerPrefs.Save();
        Score = 0;
        gameConstants.scoreIncementer = 1;
        OnScoreUpdated?.Invoke(Score);

    }


    public void SaveBestScoreIfNeeded()
    {
        int finalScore = FinalScore;
        int bestScore = GetBestScore();

        if (finalScore > bestScore)
        {
            PlayerPrefs.SetInt(BEST_SCORE_KEY, finalScore);
            PlayerPrefs.Save();
        }
    }

    public (int finalScore, int bestScore) GetFinalResult()
    {
        return (FinalScore, GetBestScore());
    }
}