
using Management;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public InputActionAsset inputActionAsset;
    
    private QuestManager _questManager;
    private PlayerData _playerData;

    private GameObject _pauseMenu;
    private GameObject _Hud;
    private GameObject _moneyHud;
    private GameObject _experienceHud;
    
    private bool _playerActive = true;
    private bool _isPaused = false;
    private bool _inGame = false;
    
    
    
    public void Awake()
    {
        _pauseMenu = GameObject.Find("PauseMenu");
        _Hud = GameObject.Find("HUD");
        _questManager = new QuestManager();
        
        _pauseMenu.SetActive(false);
        _Hud.SetActive(false);
        inputActionAsset.FindAction("Pause").performed += OnPause;
        DisablePlayerControl();
    }

    public void StartGame()
    {
        // Loading Screen
        
        // Check if there is a active save
        
        // if there is load it
        
        // else create a new save and use it
        EnablePlayerControl();
        _Hud.SetActive(true);
        _questManager.StartQuest("01_BuildFoundation");
    }

    private void OnPause(InputAction.CallbackContext obj)
    {
        PauseGame();
    }

    public void PauseGame()
    {
        _isPaused = !_isPaused;
        if(_isPaused)
        {
            DisablePlayerControl();
        }
        else
        {
            EnablePlayerControl();
        }
        _pauseMenu.SetActive(_isPaused);
        Cursor.lockState = _isPaused ? CursorLockMode.None : CursorLockMode.Locked;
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

    public static GameManager Instance { get; private set; }

}
