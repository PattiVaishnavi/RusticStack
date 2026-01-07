using UnityEngine;
using UnityEngine.UI;

public class AchievementUI : MonoBehaviour
{
    [SerializeField] private Button backButton;

    [Header("UI Prefabs")]
    [SerializeField] private Transform contentParent;
    [SerializeField] private GameObject buttonPrefab;   
    [Header("Medal Sprites (0 = Gold, 1 = Silver, 2 = Bronze)")]
    [SerializeField] private Sprite[] medalSprites;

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
        AppStateManager.Instance.HideOverlay("Achievement");
    }

    private void PopulateLeaderboard()
    {
        foreach (Transform child in contentParent)
            Destroy(child.gameObject);

        int numberOfPlayers = DataManager.Instance.NumberOfPlayers;
        Debug.Log(numberOfPlayers + " is the number of players");

        for (int i = 0; i < numberOfPlayers; i++)
        {
            int medalIndex = Random.Range(0, medalSprites.Length);

            // Spawn button
            GameObject button = Instantiate(buttonPrefab, contentParent);
            button.name = $"AchievementButton_{i}";
            AchievementButtonUI ui = button.GetComponent<AchievementButtonUI>();
            ui.SetMedal(medalSprites[medalIndex]);
        }
    }
}
