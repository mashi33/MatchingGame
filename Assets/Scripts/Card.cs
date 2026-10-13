using UnityEngine;
using UnityEngine.UI;

public class Card : MonoBehaviour
{
    public int cardID;
    public Image cardImage;          // front image
    public Image cardBackground;     //  background
    public Button cardButton;

    private bool isFlipped = false;
    private bool isMatched = false;
    private GameManager gameManager;

    void Awake()
    {
        cardButton = GetComponent<Button>();
        cardBackground = GetComponent<Image>();
        cardImage = transform.Find("CardImage")?.GetComponent<Image>();
    }

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
        if (cardButton != null)
            cardButton.onClick.AddListener(OnCardClicked);

        HideCard();
    }

    public void SetCard(int id, Sprite sprite)
    {
        cardID = id;

        if (cardImage != null)
        {
            cardImage.sprite = sprite;
            cardImage.preserveAspect = true;
        }
    }

    public void OnCardClicked()
    {
        if (isFlipped || isMatched) return;
        if (gameManager != null)
            gameManager.CardSelected(this);
    }

    public void RevealCard()
    {
        isFlipped = true;

        if (cardImage != null)
            cardImage.gameObject.SetActive(true);

        if (cardBackground != null)
            cardBackground.color = Color.white;
    }

    public void HideCard()
    {
        isFlipped = false;

        if (cardImage != null)
            cardImage.gameObject.SetActive(false);

        if (cardBackground != null)
            cardBackground.color = new Color32(139, 0, 139, 255);
    }

    public void SetMatched()
    {
        isMatched = true;

        if (cardBackground != null)
            cardBackground.color = Color.green;

        if (cardButton != null)
            cardButton.interactable = false;
    }

    public bool IsMatched()
    {
        return isMatched;
    }

    public bool IsFlipped()
    {
        return isFlipped;
    }
}