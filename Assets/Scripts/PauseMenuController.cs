
using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenuController : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject pauseHint;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject settingsMenu;


    private bool isPaused;
    private CursorLockMode previousLockState;
    private bool previousCursorVisible;

    [SerializeField] private Transform player;

    private Vector3 playerStartPosition;
    private Quaternion playerStartRotation;
    private CharacterController playerCharacterController;
    private Rigidbody playerRigidbody;

    private void Awake()
    {
        if (pausePanel == null)
        {
            Debug.LogError("Pause Panel is not assigned!", this);
            enabled = false;
            return;
        }
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }

        pausePanel.SetActive(false);
        Time.timeScale = 1f;

        if (player == null)
        {
            GameObject playerObject = GameObject.Find("Player");

            if (playerObject != null)
                player = playerObject.transform;
        }

        if (player != null)
        {
            playerStartPosition = player.position;
            playerStartRotation = player.rotation;

            playerCharacterController =
                player.GetComponent<CharacterController>();

            playerRigidbody = player.GetComponent<Rigidbody>();
        }
        else
        {
            Debug.LogError(
                "Player not assigned to PauseMenuController."
            );
        }
    }

    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.pKey.wasPressedThisFrame)
        {
            if (isPaused)
                Resume();
            else
                Pause();
        }
    }

    public void Pause()
    {
        if (isPaused) return;

        previousLockState = Cursor.lockState;
        previousCursorVisible = Cursor.visible;

        isPaused = true;

        if (pauseHint != null)
            pauseHint.SetActive(false);

        pausePanel.SetActive(true);
        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }


    public void Resume()
    {
        if (!isPaused) return;

        pausePanel.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;

        if (pauseHint != null)
            pauseHint.SetActive(true);

        Cursor.lockState = previousLockState;
        Cursor.visible = previousCursorVisible;
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();

        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }


    public void RestartGame()
    {
        Time.timeScale = 1f;

        // Restore the normal gameplay cursor state.
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        UnityEngine.SceneManagement.SceneManager
            .LoadScene(
                UnityEngine.SceneManagement.SceneManager
                    .GetActiveScene().buildIndex
            );
    }

    public void ResetCharacter()
    {
        if (player == null)
        {
            Debug.LogError("Cannot reset: Player reference is missing.");
            return;
        }

        // Temporarily disable the CharacterController for teleporting.
        if (playerCharacterController != null)
            playerCharacterController.enabled = false;

        player.SetPositionAndRotation(
            playerStartPosition,
            playerStartRotation
        );

        if (playerRigidbody != null)
        {
            playerRigidbody.linearVelocity = Vector3.zero;
            playerRigidbody.angularVelocity = Vector3.zero;
        }

        if (playerCharacterController != null)
            playerCharacterController.enabled = true;

        // Close the menu and return to gameplay.
        Resume();
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        pausePanel.SetActive(true);
    }

    public void OpenSettings()
    {
        pausePanel.SetActive(false);
        settingsMenu.SetActive(true);
    }

}
