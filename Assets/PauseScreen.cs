using UnityEngine;
using UnityEngine.UI;

public class PauseScreen : MonoBehaviour
{
    [SerializeField] private Button resumeBtn;
    [SerializeField] private Button homeBtn;

    void Start()
    {
        resumeBtn.onClick.AddListener(onResume);
        homeBtn.onClick.AddListener(onHome);

    }

    public void onResume()
    {
        Time.timeScale = 1f;

    }
    public void onHome()
    {
        Time.timeScale = 1f;
        AppStateManager.Instance.SetHome();
    }
}
