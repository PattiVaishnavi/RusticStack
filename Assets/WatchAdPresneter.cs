using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class WatchAdPresneter : MonoBehaviour
{
    public Button watchADbtn;
    public Button quitAdPopup;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        watchADbtn.onClick.AddListener(WatchAd);
        quitAdPopup.onClick.AddListener(QuitAd);
    }

    void WatchAd()
    {
        AdManager.Instance.ShowAd();
    }
    public void QuitAd()
    {
        AppStateManager.Instance.HideOverlay("WatchAdPopup");
    }
}
