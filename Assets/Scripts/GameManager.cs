
using Saving;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance = null;
    private static Quests _quests;
    private bool _playerActive = true;
    private bool _inPipeGame = false;

    public void Start()
    {
        // if (instance) throw new Exception("Two Game Managers are not allowed!");
        instance = this;
        _quests = new Quests();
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
