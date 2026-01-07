using UnityEngine;

public class PauseButtonUI : MonoBehaviour
{
    public void OnPauseClicked()
    {
        AudioManager.Instance.PlayMusic("Click");
        AppStateManager.Instance.ShowOverlay("Pause");
        Time.timeScale = 0f;   // Pause the game
    }
}
