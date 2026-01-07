using UnityEngine;
using UnityEngine.UI;

public class AchievementButtonUI : MonoBehaviour
{
    [SerializeField] private Image medalIcon;   

    public void SetMedal(Sprite sprite)
    {
        medalIcon.sprite = sprite;
    }
}
