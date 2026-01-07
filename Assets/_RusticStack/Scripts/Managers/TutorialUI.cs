using UnityEngine;
using DG.Tweening;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine.UI;

public class TutorialUI : MonoBehaviour
{
    public List<Sprite> characters;
    public List<Sprite> dialogueBox;

    public GameObject activeChar;

    private Image imageCharacterUI;
    private Image imageDialogueBox;
    [SerializeField] private GameObject parentPanel;

    private Vector2 leftStart = new Vector2(-1200f, -600);
    private Vector2 leftEnd = new Vector2(-350f, -600);
    private Vector2 rightStart = new Vector2(1200f, -600);
    private Vector2 rightEnd = new Vector2(350f, -600);

    private int currentIndex =0;
    private bool isLeft = true;

    private List<RectTransform> spawnedRect = new List<RectTransform>();
    private float moveHeight = 500f;
    Sequence seq;

    [SerializeField] private Button skipButton;
    [SerializeField] private Sprite nextButtonSprite;


    class CharacterDialogue
    {
        public Sprite character;
        public Sprite dialogueBox;
        public CharacterDialogue(Sprite character, Sprite dialogueBox)
        {
            this.character = character;
            this.dialogueBox = dialogueBox;
        }
    }

    void Start()
    {
        if (characters == null || characters.Count == 0)
        {
            Debug.LogError("TutorialUI: 'characters' list is empty or unassigned in the inspector.");
            return;
        }
        if (dialogueBox == null || dialogueBox.Count == 0)
        {
            Debug.LogError("TutorialUI: 'dialogueBox' list is empty or unassigned in the inspector.");
            return;
        }

        FirstDialogue();
    }


    void FirstDialogue()
    {
        if (currentIndex >= characters.Count || currentIndex >= dialogueBox.Count)
        {
            return;
        }
        if (currentIndex == characters.Count - 1 || currentIndex == dialogueBox.Count - 1)
        {
            skipButton.image.sprite = nextButtonSprite;
        }


        CharacterDialogue dialogue = new CharacterDialogue(characters[currentIndex], dialogueBox[currentIndex]);


        GameObject obj = Instantiate(activeChar,parentPanel.transform);

        RectTransform objRect = obj.GetComponent<RectTransform>();

        imageCharacterUI = obj.transform.GetChild(0).GetComponent<Image>();
        imageDialogueBox = obj.transform.GetChild(1).GetComponent<Image>();
        imageDialogueBox.gameObject.SetActive(false);


        imageCharacterUI.sprite = dialogue.character;
        imageDialogueBox.sprite = dialogue.dialogueBox;
        imageCharacterUI.preserveAspect = true;
        imageDialogueBox.preserveAspect = true;
        imageCharacterUI.SetNativeSize();
        imageDialogueBox.SetNativeSize();
        RectTransform charRect = imageCharacterUI.GetComponent<RectTransform>();
        RectTransform dialogRect = imageDialogueBox.GetComponent<RectTransform>();

        dialogRect.anchoredPosition = isLeft ? new Vector2(812f, dialogRect.anchoredPosition.y) : new Vector2(-812f, dialogRect.anchoredPosition.y);


        
        Vector2 startAnchPos = isLeft ? leftStart : rightStart;
        Vector2 targetAnchPos = isLeft ? leftEnd : rightEnd;



        objRect.anchoredPosition = startAnchPos;

        spawnedRect.Add(objRect);


        seq = DOTween.Sequence();

        seq.Append(objRect.DOAnchorPosX(targetAnchPos.x, 1f).SetEase(Ease.OutCubic));
        seq.AppendInterval(0.5f); 
        seq.AppendCallback(() =>
        {
            AudioManager.Instance.PlayMusic("dialouge");
            imageDialogueBox.gameObject.SetActive(true);
        }
        );
        seq.AppendInterval(1f);
        if (spawnedRect.Count == characters.Count)
        {
            return;
        }
        else {
            seq.Append(objRect.DOAnchorPosY(targetAnchPos.y + moveHeight, 1f).SetEase(Ease.InCubic));
        }

        

        for (int i = 0; i < spawnedRect.Count; i++)
        {
            seq.Join(spawnedRect[i].DOAnchorPosY(spawnedRect[i].anchoredPosition.y + moveHeight, 1f).SetEase(Ease.InCubic));
        }

        seq.OnComplete(() =>
        {
            currentIndex++;
            isLeft = !isLeft;
            FirstDialogue();
        });


    }


    public void OnSkipTutorial()
    {
        seq.Kill();
        AppStateManager.Instance.SetHome();
    }

}

