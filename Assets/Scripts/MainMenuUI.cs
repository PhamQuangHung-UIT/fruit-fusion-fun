using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MainMenuUI : MonoBehaviour
{
    private VisualElement ui;

    private void OnEnable()
    {
        ui = GetComponent<UIDocument>().rootVisualElement;

        var playButton = ui.Q<Button>("play-button");

        playButton.AddToClassList("play-button-show");

        playButton.RegisterCallbackOnce<ClickEvent>(evt =>
        {
            SceneManager.LoadScene("Game");
        });
    }
}
