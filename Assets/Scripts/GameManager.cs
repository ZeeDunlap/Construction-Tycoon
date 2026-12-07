
using Management;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public InputActionAsset inputActionAsset;
    
    private QuestManager _questManager = new();
    private PlayerData _playerData;

    private GameObject _pauseMenu;
    private GameObject _Hud;
    private GameObject _moneyHud;
    private GameObject _experienceHud;
    
    private bool _playerActive = true;
    private bool _isPaused = false;
    private bool _inGame = false;
    private int money = 0;
    
    
    
    public void Awake()
    {
        _pauseMenu = GameObject.Find("PauseCanvas");
        _Hud = GameObject.Find("HUD");
        _moneyHud = GameObject.Find("CurrencyPanel");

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
        AddMoney(12450);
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

    public void AddMoney(int amount)
    {
        money += amount;
        _moneyHud.GetComponentInChildren<TextMeshProUGUI>().text = $"CURRENCY\n{money:C0}";
    }

    public static GameManager Instance { get; private set; }

}
