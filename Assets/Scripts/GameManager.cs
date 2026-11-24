
using Management;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private QuestManager _questManager = new QuestManager();
    private PlayerData _playerData;
    private bool _playerActive = true;
    private bool _inGame = false;
    
    
    public void Awake()
    {
        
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
    
}
