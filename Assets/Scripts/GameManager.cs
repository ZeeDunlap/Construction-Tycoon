
using Management;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private QuestManager _questManager = new QuestManager();
    private PlayerData _playerData;
    private bool _playerActive = true;
    private bool _inGame = false;


    private void Awake()
    {
        // Check if an instance already exists
        if (Instance != null && Instance != this)
        {
            // Destroy the new duplicate and stop executing
            Destroy(gameObject);
            return;
        }

        // Set this as the active instance and keep it alive
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public QuestManager GetQuestManager()
    {
        return _questManager;
    }
    
    public void DisablePlayerControl()
    {
        _playerActive = false;
    }

    public void EnablePlayerControl()
    {
        Cursor.lockState = CursorLockMode.Locked;
        _playerActive = true;
    }

    public void SetIsInGame(bool inPipeGame)
    {
        _inGame = inPipeGame;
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
