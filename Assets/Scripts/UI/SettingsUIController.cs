using UnityEngine;
using UnityEngine.UIElements;

public class SettingsUIController : MonoBehaviour
{
    private GameManager _gameManager;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        PanelRenderer renderer = GetComponent<PanelRenderer>();
        renderer.RegisterUIReloadCallback(RenderUI);
    }

    private void RenderUI(PanelRenderer _, VisualElement root, int version)
    {
        root.Q<Button>("CloseButton").clickable.clicked += _gameManager.CloseSettings;
    }
}
