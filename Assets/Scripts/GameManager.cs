
using Management;
using UnityEngine;
using UnityEngine.InputSystem;
using Cursor = UnityEngine.Cursor;

public class GameManager : MonoBehaviour
{
    public InputActionAsset inputActionAsset;
    public GameObject settingsMenu;
    public GameObject pauseMenu;
    public Canvas phoneMenu;

    private QuestManager _questManager;
    private PlayerData _playerData;
    
    private GameObject _Hud;
    private GameObject _moneyHud;
    private GameObject _experienceHud;
    
    private bool _playerActive = true;
    private bool _isPaused; // false
    private bool _inGame; // false
    private bool _inSettings; // false
    private bool _inMainMenu = true;
    private bool _isPhoneOpened = false;
    
    public void Awake()
    {
        _questManager = new();
        _Hud = GameObject.Find("HUD");
        _Hud.SetActive(false);
        
        inputActionAsset.FindAction("Pause").performed += OnPause;
        inputActionAsset.FindAction("Open Phone").performed += (callback) =>
        {
            if (_isPhoneOpened)
            {
                ClosePhoneMenu();
            }
            else
            {
                OpenPhoneMenu();
            }
        };
        DisablePlayerControl();
    }

    public void OpenSettings()
    {
        _inSettings = true;
        Debug.Log("Opening Settings");
        settingsMenu.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsMenu.SetActive(false);
        _inSettings = false;
    }

    public void OpenPhoneMenu()
    {
        phoneMenu.transform.GetChild(0).position -= new Vector3(0, 600, 0);
        phoneMenu.gameObject.SetActive(true);
        phoneMenu.transform.GetChild(0).position += new Vector3(0, 600, 0);
        _isPhoneOpened = true;
        Debug.Log("Opening Phone Menu");
    }

    public void ClosePhoneMenu()
    {
        phoneMenu.transform.position -= new Vector3(0, 600, 0);
        phoneMenu.gameObject.SetActive(false);
        _isPhoneOpened = false;
        Debug.Log("Closing Phone Menu");
    }
    

    public void StartGame()
    {
        // Loading Screen
        
        // Check if there is a active save
        
        // if there is load it
        
        // else create a new save and use it
        _inMainMenu = false;
        EnablePlayerControl();
        _Hud.SetActive(true);
        _questManager.StartQuest("01_BuildFoundation");
    }

    private void OnPause(InputAction.CallbackContext obj)
    {
        if (_inSettings)
        {
            CloseSettings();
            return;
        }
        if (_inMainMenu)
        {
            return;
        }
        PauseGame();
    }

    public void ResumeGame()
    {
        if (_isPaused)
        {
            PauseGame();
        }
    }

    private void PauseGame()
    {
        _isPaused = !_isPaused;
        if(_isPaused || _inGame)
        {
            DisablePlayerControl();
        }
        else
        {
            EnablePlayerControl();
        }
        pauseMenu.SetActive(_isPaused);
        Cursor.lockState = _isPaused || _inGame ? CursorLockMode.None : CursorLockMode.Locked;
    }

    public QuestManager GetQuestManager()
    {
        return _questManager;
    }
    
    public void DisablePlayerControl(bool disableHud = true)
    {
        _playerActive = false;
        if(disableHud) _Hud.SetActive(false);
    }

    public void EnablePlayerControl()
    {
        Cursor.lockState = CursorLockMode.Locked;
        _playerActive = true;
        _Hud.SetActive(true);
    }

    public void SetIsInGame(bool inGame)
    {
        _inGame = inGame;
    }

    public bool IsInGame()
    {
        return _inGame;
    }

    public bool IsPlayerControllable()
    {
        return _playerActive;
    }

}
