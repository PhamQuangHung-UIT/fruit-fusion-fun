using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class GameUI : MonoBehaviour
{
    private Label scoreLabel;

    private VisualElement ui, fruitIconElement, fruitBombButton;
    private int fruitBombAmount;

    public static GameUI Instance { get; internal set; }

    private int currentScore;
    private IVisualElementScheduledItem scheduleItem;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else Destroy(this);
    }

    private void OnEnable()
    {
        ui = GetComponent<UIDocument>().rootVisualElement;
        scoreLabel = ui.Q<Label>("score-label");
        fruitIconElement = ui.Q("fruit-icon");
        fruitBombButton = ui.Q("fruit-bomb-button");
        var settingButton = ui.Q<Button>("setting-button");
        // Uncomment the following lines to enable high score feature
        //highScoreLabel = ui.Q<Label>("high-score-label");
        //highScore = PlayerPrefs.GetInt("HighScore", 0);

        //highScoreLabel.text = highScore.ToString();

        fruitBombAmount = PlayerPrefs.GetInt("fruitBombAmount", 1);

        scoreLabel.text = currentScore.ToString();

        fruitBombButton.Q<Label>("amount").text = fruitBombAmount.ToString();

        fruitBombButton.RegisterCallback<ClickEvent>(OnFruitBombButtonClicked);

        settingButton.RegisterCallback<ClickEvent>(e =>
        {
            Time.timeScale = 0;
            SetPausePanel();
        });

        SetNextFruitIcon(FruitManager.Instance.NextFruitConfig.fruitIcon);
    }

    private void OnApplicationPause(bool pause)
    {
        if (pause)
        {
            SetPausePanel();
        }
    }

    private void OnFruitBombButtonClicked(ClickEvent evt)
    {
        if (fruitBombAmount > 0)
        {
            FruitManager.Instance.DestroyLowLevelFruit();
            fruitBombAmount--;
            fruitBombButton.Q<Label>("amount").text = fruitBombAmount.ToString();
        }
    }

    public void AddScore(int score)
    {
        var oldScore = currentScore;
        currentScore += score;

        AnimateScoreText(oldScore, currentScore);

        // Uncomment the following lines to enable high score feature
        //if (currentScore > highScore)
        //{
        //    highScore = currentScore;

        //    PlayerPrefs.SetInt("HighScore", currentScore);
        //}
    }

    void AnimateScoreText(float oldScore, float newScore)
    {
        var frameCount = 0.25f * 30;
        var scoreToAddPerFrame = (newScore - oldScore) / frameCount;
        if (scheduleItem != null)
        {
            scheduleItem.Pause();
            scheduleItem = null;
        }
        scoreLabel.text = ((int)oldScore).ToString();

        scheduleItem = scoreLabel.schedule.Execute(() =>
        {
            oldScore += scoreToAddPerFrame;
            scoreLabel.text = ((int)oldScore).ToString();
        }).Every(1000 / 30).Until(() => frameCount-- < 0);
    }

    public VisualElement GetTopMost(Vector2 position)
    {
        var panel = ui.panel;
        position.y = Screen.height - position.y;

        return panel.Pick(position);
    }

    public void SetNextFruitIcon(Sprite icon)
    {
        fruitIconElement.style.backgroundImage = icon.texture;
    }

    public void SetPausePanel()
    {
        var pausePanel = ui.Q("pause-panel");
        pausePanel.style.display = DisplayStyle.Flex;
        var resumeButton = pausePanel.Q<Button>("resume-button");
        resumeButton.RegisterCallbackOnce<ClickEvent>(e =>
        {
            Time.timeScale = 1;
            pausePanel.style.display = DisplayStyle.None;
        });
    }

    public void SetGameOver()
    {
        var gameOverPanel = ui.Q("game-over-panel");
        gameOverPanel.style.display = DisplayStyle.Flex;
        var score = gameOverPanel.Q<Label>("score-label");
        score.text = currentScore.ToString();
        var replayButton = gameOverPanel.Q<Button>("retry-button");
        replayButton.RegisterCallbackOnce<ClickEvent>(e =>
        {
            SceneManager.LoadScene("Game");
        });
    }
}