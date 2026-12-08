using UnityEngine;
using UnityEngine.UIElements;

public class MainMenuController : MonoBehaviour
{
    private GameManager _gameManager;
    private GameObject _camera;
    private GameObject _mainMenu;

    public void Start()
    {
        _gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        _camera = GameObject.Find("MainMenuScreenBG");
        _mainMenu = GameObject.Find("MainMenu");
        PanelRenderer renderer = GetComponent<PanelRenderer>();
        renderer.RegisterUIReloadCallback(RenderUI);
    }

    private void RenderUI(PanelRenderer _, VisualElement root, int version)
    {
        root.Q<Button>("PlayGameButton").clickable.clicked += PlayGame;
        root.Q<Button>("SettingsButton").clickable.clicked += Settings;
        root.Q<Button>("QuitButton").clickable.clicked += Quit;
    }

    private void PlayGame()
    {
        _camera.SetActive(false);
        _mainMenu.SetActive(false);
        _gameManager.StartGame();
    }

    private void Settings()
    {
        Debug.Log("Settings button clicked");
        _gameManager.OpenSettings();
    }

    private void Quit()
    {
        Application.Quit();
    }

}
