using UnityEngine;
using UnityEngine.UIElements;

public class PauseMenuPanelController : MonoBehaviour
{
    private GameManager gameManager;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        PanelRenderer renderer = GetComponent<PanelRenderer>();
        renderer.RegisterUIReloadCallback(RenderUI);
    }
    
    private void RenderUI(PanelRenderer _, VisualElement root, int version)
    {
        root.Q<Button>("ResumeButton").clickable.clicked += gameManager.PauseGame;
        root.Q<Button>("SettingsButton").clickable.clicked += Settings;
        root.Q<Button>("QuitButton").clickable.clicked += Quit;
    }

    private void Settings()
    {
        Debug.Log("Settings button clicked");
    }

    private void Quit()
    {
        Application.Quit();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
