
using Management;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private QuestManager _questManager = new QuestManager();
    private PlayerData _playerData;
    private bool _playerActive = true;
    private bool _inPipeGame = false;
    
    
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

    public void SetIsInPipeGame(bool inPipeGame)
    {
        _inPipeGame = inPipeGame;
    }

    public bool IsInPipeGame()
    {
        return _inPipeGame;
    }

    public bool IsPlayerControllable()
    {
        return _playerActive;
    }
    
}
