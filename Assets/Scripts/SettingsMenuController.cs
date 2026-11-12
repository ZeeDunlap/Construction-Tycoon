
using UnityEngine;
using UnityEngine.UIElements;

public class SettingsMenuController : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private UIDocument settingsDocument;

    private Button backButton;

    private void OnEnable()
    {
        if (settingsDocument == null)
            settingsDocument = GetComponent<UIDocument>();

        backButton = settingsDocument.rootVisualElement
            .Q<Button>("BackButton");

        if (backButton != null)
            backButton.clicked += GoBack;
        else
            Debug.LogError("BackButton not found in SettingsMenu.uxml!");
    }

    private void OnDisable()
    {
        if (backButton != null)
            backButton.clicked -= GoBack;
    }

    private void GoBack()
    {
        gameObject.SetActive(false);

        if (pausePanel != null)
            pausePanel.SetActive(true);
    }
}
