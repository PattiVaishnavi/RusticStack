using UnityEngine;
using UnityEngine.UI;

public class LeaderButtonUI : MonoBehaviour
{
    [SerializeField] private Image starIcon;

    public void SetMedal(Sprite sprite)
    {
        starIcon.sprite = sprite;
    }
}
