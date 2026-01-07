using UnityEngine;
using UnityEngine.UI;

public class LeaderBoardPopupUI : MonoBehaviour
{
    [SerializeField] private Button backButton;

    [Header("UI Prefabs")]
    [SerializeField] private Transform contentParent;
    [SerializeField] private GameObject buttonPrefab;

    [Header("Medal Sprites (0 = Gold, 1 = Silver, 2 = Bronze)")]
    [SerializeField] private Sprite[] starSprites;

    private void OnEnable()
    {
       
            backButton.onClick.AddListener(OnBackClicked);
            PopulateLeaderboard();
    }

    private void OnDisable()
    {
        
            backButton.onClick.RemoveListener(OnBackClicked);
    }

    private void OnBackClicked()
    {
        
            AppStateManager.Instance.HideOverlay("LeaderBoard");
    }

    private void PopulateLeaderboard()
    {

        
        foreach (Transform child in contentParent)
        {
            Destroy(child.gameObject);
        }

        
        int numberOfPlayers = DataManager.Instance.NumberOfPlayers;
        Debug.Log(numberOfPlayers + "is the number of players");
        for (int i = 0; i < numberOfPlayers; i++)
        {
            
            int starIndex = Random.Range(0, starSprites.Length);
            GameObject button = Instantiate(buttonPrefab, contentParent);
            button.name = $"AchievementButton_{i}";
            LeaderButtonUI ui = button.GetComponent<LeaderButtonUI>();
            ui.SetMedal(starSprites[starIndex]);

        }
    }
}