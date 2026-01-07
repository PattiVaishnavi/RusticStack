using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PowerupsController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public static PowerupsController instance;
    [SerializeField] private Button TowerStraightnerBtn;
    [SerializeField] private Button undoMagnetBtn;
    private int TCount = 0;
    private int UCount = 0;
    [SerializeField] private TMP_Text TretriesLeft;
    [SerializeField] private TMP_Text UretriesLeft;
    private int TprevScore = 0;
    private int UprevScore = 0;

    public int GetTowerStraightnerCount() {
        return TCount;
    }

    public int GetUndoMagnetCount()
    {
        return UCount;
    }
    void Start()
    {
        instance = this;
        TowerStraightnerBtn.onClick.AddListener(TowerStraightner);
        undoMagnetBtn.onClick.AddListener(undoMagnet);
        TowerStraightnerBtn.gameObject.SetActive(false);
        undoMagnetBtn.gameObject.SetActive(false);
        TprevScore = 0;
        UprevScore = 0;
        
    }

    // Update is called once per frame
    void Update()
    {
        if((DataManager.Instance != null && DataManager.Instance.GetCurrentScore() > 0) && DataManager.Instance.GetCurrentScore() % 5 == 0 && DataManager.Instance.GetCurrentScore() != TprevScore)
        {
            UpdateTCount();
        }
        if ((DataManager.Instance != null && DataManager.Instance.GetCurrentScore() > 0) && DataManager.Instance.GetCurrentScore() % 10 == 0 && DataManager.Instance.GetCurrentScore() != UprevScore)
        {
            UpdateUCount();
        }
    }

    void UpdateTCount()
    {
        TCount++;
        TowerStraightnerBtn.gameObject.SetActive(true);
        TretriesLeft.text = TCount.ToString() + " Left";
        TprevScore = DataManager.Instance.GetCurrentScore();
    }

    void UpdateUCount()
    {
        UCount++;
        undoMagnetBtn.gameObject.SetActive(true);
        UretriesLeft.text = UCount.ToString() + " Left";
        UprevScore = DataManager.Instance.GetCurrentScore();
    }
    
    public void UpdateAllPowerupCounts()
    {
        if (itsTPowerUp)
        {
            UpdateTCount();
        }
        else
        {
            UpdateUCount();
        }
       
    }

    public void resetValues()
    {
        TCount = 0;
        UCount = 0;
        TowerStraightnerBtn.gameObject.SetActive(false);
        undoMagnetBtn.gameObject.SetActive(false);
        TprevScore = 0;
        UprevScore = 0;
    }

    private bool itsTPowerUp = false; 
    void TowerStraightner()
    {
        AudioManager.Instance.PlayMusic("Click");
       if(TCount > 0 && GamePlayManager.Instance.TriggerTowerStraightner())
        {
            TCount--;
            TretriesLeft.text = TCount.ToString() + " Left";
        }
       else
       {
           itsTPowerUp = true;
           AppStateManager.Instance.ShowOverlay("WatchAdPopup");
       }
    }
    void undoMagnet()
    {
        AudioManager.Instance.PlayMusic("Click");
        if (UCount > 0 && GamePlayManager.Instance.TriggerUndoMagnet())
        {
            UCount--;
            UretriesLeft.text = UCount.ToString() + " Left";
        }
        else if(UCount == 0 && PowerUps.instance.UsageCount == 0)
        {
            itsTPowerUp = false;
            AppStateManager.Instance.ShowOverlay("WatchAdPopup");
        }
        else if(PowerUps.instance.UsageCount > 0)
        {
            AppStateManager.Instance.ShowOverlay("AlertMessage");
        }
    }
}
