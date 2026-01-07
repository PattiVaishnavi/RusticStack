using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameOverAnimationUI : MonoBehaviour
{
    public List<Sprite> characters;
    public List<Sprite> dialogueBox;

    public GameObject activeChar;

    private Image imageCharacterUI1;
    private Image imageDialogueBox1;
    private Image imageCharacterUI2;
    private Image imageDialogueBox2;
    [SerializeField] private GameObject parentPanel;

    private Vector2 leftStart = new Vector2(-1200f, 150);
    private Vector2 leftEnd = new Vector2(-350f, 150);
    private Vector2 rightStart = new Vector2(1200f, -200);
    private Vector2 rightEnd = new Vector2(350f, -200);


    public static GameOverAnimationUI Instance; 

    private GameOverType GameOverType;
    Sequence seq;

    void Start()
    {
        Instance = this;
        GameOverType = GamePlayUI.Instance.GetGameOverType();
        switch (GameOverType)
        {
            case GameOverType.DroppedOutside:
                GameOverAnimation(0,1,0,1);
                break;

            case GameOverType.TowerCollapse:
                GameOverAnimation(0,1,2,3);
                break;

            case GameOverType.WrongCarPlaced:
                GameOverAnimation(0,1,4,5);
                break;
        }
        
    }

    
    void Update()
    {
        
    }


    public void GameOverAnimation(int a, int b, int c, int d)
    {
        Time.timeScale = 1f;
        Debug.Log("GameOverAnimationUI: Starting Game Over Animation");
        GameObject obj1 = Instantiate(activeChar, parentPanel.transform,false);
        GameObject obj2 = Instantiate(activeChar, parentPanel.transform, false);

        RectTransform objRect1 = obj1.GetComponent<RectTransform>();
        RectTransform objRect2 = obj2.GetComponent<RectTransform>();

        imageCharacterUI1 = obj1.transform.GetChild(0).GetComponent<Image>();
        imageDialogueBox1 = obj1.transform.GetChild(1).GetComponent<Image>();
        imageCharacterUI2 = obj2.transform.GetChild(0).GetComponent<Image>();
        imageDialogueBox2 = obj2.transform.GetChild(1).GetComponent<Image>();

        imageDialogueBox1.gameObject.SetActive(false);
        imageDialogueBox2.gameObject.SetActive(false);

        imageCharacterUI1.sprite = characters[a];
        imageCharacterUI2.sprite = characters[b];
        imageDialogueBox1.sprite = dialogueBox[c];
        imageDialogueBox2.sprite = dialogueBox[d];

        imageCharacterUI1.preserveAspect = true;
        imageCharacterUI2.preserveAspect = true;
        imageDialogueBox1.preserveAspect = true;
        imageDialogueBox2.preserveAspect = true;

        imageCharacterUI1.SetNativeSize();
        imageCharacterUI2.SetNativeSize();
        imageDialogueBox1.SetNativeSize();
        imageDialogueBox2.SetNativeSize();


        RectTransform charRect1 = imageCharacterUI1.GetComponent<RectTransform>();
        RectTransform dialogRect1 = imageDialogueBox1.GetComponent<RectTransform>();
        RectTransform charRect2 = imageCharacterUI2.GetComponent<RectTransform>();
        RectTransform dialogRect2 = imageDialogueBox2.GetComponent<RectTransform>();

        dialogRect1.anchoredPosition = new Vector2(812f, dialogRect1.anchoredPosition.y);
        dialogRect2.anchoredPosition = new Vector2(-812f, dialogRect2.anchoredPosition.y);


        objRect1.anchoredPosition = leftStart;
        objRect2.anchoredPosition = rightStart;


         seq = DOTween.Sequence();

        seq.Append(objRect1.DOAnchorPosX(leftEnd.x, 1f).SetEase(Ease.OutCubic).SetUpdate(true));
        seq.AppendInterval(0.5f);
        seq.AppendCallback(() => imageDialogueBox1.gameObject.SetActive(true));
        seq.AppendInterval(1f);
        seq.Append(objRect2.DOAnchorPosX(rightEnd.x, 1f).SetEase(Ease.OutCubic).SetUpdate(true));
        seq.AppendInterval(0.5f);
        seq.AppendCallback(() => imageDialogueBox2.gameObject.SetActive(true));

        seq.OnComplete(() =>
        {
            return;
        });

        seq.Play();
    }
    void OnDestroy()
    {
        seq.Kill();
    }
}
