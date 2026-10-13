using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Card Settings")]
    public GameObject cardPrefab;
    public Transform cardParent;
    public Sprite[] cardSprites;

    [Header("UI Texts")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI movesText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI levelText;

    [Header("UI Toolkit Win Panel")]
    public UIDocument winPanelDocument;
    private VisualElement winPanel;
    private UnityEngine.UIElements.Button restartBtn;
    private UnityEngine.UIElements.Button nextLevelBtn;
    private UnityEngine.UIElements.Button startAgainBtn;
    private UnityEngine.UIElements.Label winTitleLabel;
    private UnityEngine.UIElements.Label topScoresLabel;         

    [Header("UI Toolkit Login Panel")]
    public UIDocument loginPanelDocument;
    private VisualElement loginPanel;
    private TextField usernameField;
    private UnityEngine.UIElements.Button loginButton;
    private Label errorLabel;

    private List<Card> allCards = new List<Card>();
    private Card firstCard = null;
    private Card secondCard = null;

    private int score = 0;
    private int moves = 0;
    private int matchedPairs = 0;
    private bool canClick = true;
    private float timer = 0f;
    private bool isTimerRunning = true;

    private int currentLevel = 1;
    private string currentUsername = "";
    private int totalScore = 0;   

    private const string USERNAME_KEY = "CurrentUsername";
    private const string HIGHSCORE_PREFIX = "HighScore_";
    private const string LEADERBOARD_KEY = "Leaderboard";     

    [Header("Grid Settings")]
    public GridLayoutGroup gridLayoutGroup;

    private int[] pairsPerLevel = { 0, 8, 12, 18, 24 };
    private int[] columnsPerLevel = { 0, 4, 5, 6, 7 };

    void Start()
{
    SetupLoginPanel();
    SetupUIToolkit();

    // Login Panel show in every start
    currentUsername = "";

    if (loginPanel != null)
        loginPanel.style.display = DisplayStyle.Flex;

    if (winPanel != null)
        winPanel.style.display = DisplayStyle.None;
}

    void Update()
    {
        if (isTimerRunning)
        {
            timer += Time.deltaTime;
            if (timerText != null)
                timerText.text = "Time: " + timer.ToString("F1") + "s";
        }
    }

    void SetupLoginPanel()
    {
        if (loginPanelDocument == null) return;

        var root = loginPanelDocument.rootVisualElement;
        loginPanel = root.Q<VisualElement>("LoginPanel");
        usernameField = root.Q<TextField>("UsernameField");
        loginButton = root.Q<UnityEngine.UIElements.Button>("LoginButton");
        errorLabel = root.Q<Label>("ErrorLabel");

        if (loginButton != null)
            loginButton.clicked += OnLoginClicked;

        if (loginPanel != null)
            loginPanel.style.display = DisplayStyle.None;
    }

    void OnLoginClicked()
    {
        string username = usernameField != null ? usernameField.value.Trim() : "";

        if (string.IsNullOrEmpty(username))
        {
            if (errorLabel != null)
                errorLabel.text = "Enter a username!";
            return;
        }

        if (username.Length < 3)
        {
            if (errorLabel != null)
                errorLabel.text = "Need at least 3 letters for the username!";
            return;
        }

        // Login successful
        currentUsername = username;
        PlayerPrefs.SetString(USERNAME_KEY, currentUsername);
        PlayerPrefs.Save();

        if (errorLabel != null)
            errorLabel.text = "";

        if (loginPanel != null)
            loginPanel.style.display = DisplayStyle.None;

        LoadUserScore();
        StartLevel(currentLevel);
    }

    void LoadUserScore()
    {
        if (string.IsNullOrEmpty(currentUsername)) return;

        string key = HIGHSCORE_PREFIX + currentUsername;
        int highScore = PlayerPrefs.GetInt(key, 0);

        if (levelText != null)
            levelText.text = currentUsername + " | High: " + highScore;
    }

    void SaveUserScore(int newScore)
    {
        if (string.IsNullOrEmpty(currentUsername)) return;

        string key = HIGHSCORE_PREFIX + currentUsername;
        int currentHigh = PlayerPrefs.GetInt(key, 0);

        if (newScore > currentHigh)
        {
            PlayerPrefs.SetInt(key, newScore);
            PlayerPrefs.Save();
            Debug.Log(currentUsername + " 's New High Score: " + newScore);
        }
    }

    // ==================== TOP 5 LEADERBOARD ====================
    void SaveToLeaderboard(int newScore)
    {
        if (string.IsNullOrEmpty(currentUsername)) return;

        List<string> entries = new List<string>();
        string saved = PlayerPrefs.GetString(LEADERBOARD_KEY, "");

        if (!string.IsNullOrEmpty(saved))
            entries.AddRange(saved.Split('|'));

        entries.Add(currentUsername + ":" + newScore);

        entries.Sort((a, b) =>
        {
            int scoreA = int.Parse(a.Split(':')[1]);
            int scoreB = int.Parse(b.Split(':')[1]);
            return scoreB.CompareTo(scoreA);
        });

        if (entries.Count > 5)
            entries = entries.GetRange(0, 5);

        PlayerPrefs.SetString(LEADERBOARD_KEY, string.Join("|", entries));
        PlayerPrefs.Save();
    }

    string GetTop5Text()
    {
        string saved = PlayerPrefs.GetString(LEADERBOARD_KEY, "");
        if (string.IsNullOrEmpty(saved))
            return "No scores yet";

        string[] entries = saved.Split('|');
        string result = "===== TOP 5 SCORES =====\n\n";

        for (int i = 0; i < entries.Length; i++)
        {
            string[] parts = entries[i].Split(':');
            if (parts.Length == 2)
                result += (i + 1) + ". " + parts[0] + "  -  " + parts[1] + "\n";
        }
        return result;
    }
    // ========================================================

    void SetupUIToolkit()
    {
        if (winPanelDocument == null) return;

        var root = winPanelDocument.rootVisualElement;
        winPanel = root.Q<VisualElement>("WinPanel");
        restartBtn = root.Q<UnityEngine.UIElements.Button>("RestartButton");
        nextLevelBtn = root.Q<UnityEngine.UIElements.Button>("NextLevelButton");
        startAgainBtn = root.Q<UnityEngine.UIElements.Button>("StartAgainButton");
        winTitleLabel = root.Q<UnityEngine.UIElements.Label>("WinTitle");
        topScoresLabel = root.Q<UnityEngine.UIElements.Label>("TopScoresLabel");   

        if (restartBtn != null)
            restartBtn.clicked += RestartGame;

        if (nextLevelBtn != null)
            nextLevelBtn.clicked += NextLevel;

        if (startAgainBtn != null)
            startAgainBtn.clicked += RestartGame;

        if (winPanel != null)
            winPanel.style.display = DisplayStyle.None;
    }

    void StartLevel(int level)
    {
        foreach (Transform child in cardParent)
        {
            Destroy(child.gameObject);
        }
        allCards.Clear();

        firstCard = null;
        secondCard = null;
        matchedPairs = 0;
        moves = 0;
        timer = 0f;
        isTimerRunning = true;
        canClick = true;

        if (winPanel != null)
            winPanel.style.display = DisplayStyle.None;

        if (gridLayoutGroup != null && level < columnsPerLevel.Length)
        {
            gridLayoutGroup.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayoutGroup.constraintCount = columnsPerLevel[level];
        }

        int totalPairs = (level < pairsPerLevel.Length) ? pairsPerLevel[level] : 8;
        CreateCards(totalPairs);
        ShuffleCards();
        UpdateUI();
    }

    void CreateCards(int totalPairs)
    {
        if (cardSprites == null || cardSprites.Length < totalPairs)
        {
            Debug.LogError("Card Sprites not enough! Add Sprites.");
            return;
        }

        for (int i = 0; i < totalPairs; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                GameObject cardObj = Instantiate(cardPrefab, cardParent);
                Card card = cardObj.GetComponent<Card>();
                card.SetCard(i, cardSprites[i]);
                allCards.Add(card);
            }
        }
    }

    void ShuffleCards()
    {
        for (int i = 0; i < allCards.Count; i++)
        {
            Card temp = allCards[i];
            int randomIndex = Random.Range(i, allCards.Count);
            allCards[i] = allCards[randomIndex];
            allCards[randomIndex] = temp;
        }

        for (int i = 0; i < allCards.Count; i++)
        {
            allCards[i].transform.SetSiblingIndex(i);
        }
    }

    public void CardSelected(Card selectedCard)
    {
        if (!canClick || selectedCard.IsFlipped() || selectedCard.IsMatched()) return;

        selectedCard.RevealCard();

        if (firstCard == null)
        {
            firstCard = selectedCard;
        }
        else
        {
            secondCard = selectedCard;
            moves++;
            UpdateUI();
            StartCoroutine(CheckMatch());
        }
    }

    IEnumerator CheckMatch()
    {
        canClick = false;
        yield return new WaitForSeconds(0.7f);

        if (firstCard.cardID == secondCard.cardID)
        {
            firstCard.SetMatched();
            secondCard.SetMatched();
            score += 10;
            matchedPairs++;
            UpdateUI();

            int totalPairs = (currentLevel < pairsPerLevel.Length) ? pairsPerLevel[currentLevel] : 8;

            if (matchedPairs >= totalPairs)
            {
                WinGame();
            }
        }
        else
        {
            firstCard.HideCard();
            secondCard.HideCard();
        }

        firstCard = null;
        secondCard = null;
        canClick = true;
    }

    void UpdateUI()
    {
        if (scoreText != null) scoreText.text = "Score: " + score;
        if (movesText != null) movesText.text = "Moves: " + moves;
        if (levelText != null)
        {
            if (!string.IsNullOrEmpty(currentUsername))
                levelText.text = currentUsername + " | Level: " + currentLevel;
            else
                levelText.text = "Level: " + currentLevel;
        }
    }

    void WinGame()
{
    isTimerRunning = false;
    canClick = false;

    // ===== calculate the score in this Level =====
    int totalPairs = (currentLevel < pairsPerLevel.Length) ? pairsPerLevel[currentLevel] : 8;
    int baseScore = totalPairs * 100;
    int movesPenalty = moves * 5;

    int timeBonus = 0;
    if (timer <= 30f) timeBonus = 150;
    else if (timer <= 45f) timeBonus = 100;
    else if (timer <= 60f) timeBonus = 50;

    int levelScore = baseScore - movesPenalty + timeBonus;
    if (levelScore < 0) levelScore = 0;

    // Add to total Score 
    totalScore += levelScore;
    score = levelScore;
    UpdateUI();

    SaveUserScore(totalScore);

    // ========== Show panel with animation ==========
    if (winPanel != null)
    {
        winPanel.style.display = DisplayStyle.Flex;
        winPanel.style.scale = new Scale(new Vector2(0.7f, 0.7f));
        StartCoroutine(AnimateWinPanel());
    }
    // ==========================================================

    bool isLastLevel = (currentLevel >= pairsPerLevel.Length - 1);

    if (isLastLevel)
    {
        // ===== GAME OVER  =====
        SaveToLeaderboard(totalScore);

        if (winTitleLabel != null)
            winTitleLabel.text = "Game Over!\nCongratulations " + currentUsername + "!\nFinal Score: " + totalScore;

        if (topScoresLabel != null)
        {
            topScoresLabel.text = GetTop5Text();
            topScoresLabel.style.display = DisplayStyle.Flex;
        }

        if (nextLevelBtn != null) nextLevelBtn.style.display = DisplayStyle.None;
        if (restartBtn != null) restartBtn.style.display = DisplayStyle.None;
        if (startAgainBtn != null) startAgainBtn.style.display = DisplayStyle.Flex;
    }
    else
    {
        // A normal Level 
        if (winTitleLabel != null)
            winTitleLabel.text = "Congratulations " + currentUsername + "!\nLevel Score: " + levelScore + "\nTotal: " + totalScore;

        if (topScoresLabel != null)
            topScoresLabel.style.display = DisplayStyle.None;

        if (nextLevelBtn != null) nextLevelBtn.style.display = DisplayStyle.Flex;
        if (restartBtn != null) restartBtn.style.display = DisplayStyle.Flex;
        if (startAgainBtn != null) startAgainBtn.style.display = DisplayStyle.None;
    }
}

IEnumerator AnimateWinPanel()
{
    float t = 0f;
    while (t < 1f)
    {
        t += Time.deltaTime * 4f;
        float scale = Mathf.Lerp(0.7f, 1f, t);
        if (winPanel != null)
            winPanel.style.scale = new Scale(new Vector2(scale, scale));
        yield return null;
    }

    if (winPanel != null)
        winPanel.style.scale = new Scale(Vector2.one);
}
    public void NextLevel()
    {
        if (currentLevel < 4)
        {
            currentLevel++;
            StartLevel(currentLevel);
        }
        else
        {
            Debug.Log("Finish all levels!");
        }
    }

    public void RestartGame()
{
    currentLevel = 1;
    score = 0;
    totalScore = 0;          
    StartLevel(currentLevel);
}
}