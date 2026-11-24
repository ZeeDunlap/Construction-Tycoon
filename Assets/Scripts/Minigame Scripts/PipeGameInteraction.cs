
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PipeGameInteraction : MonoBehaviour
{
    public GameObject interactionTip;
    public Camera gameCamera;
    public PlayerInput input;
    
    private Canvas _hud;
    private Canvas _pipeGameHud;
    private GameManager _gameManager;
    private bool _lookingAt;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        _hud = GameObject.FindWithTag("HUD").GetComponent<Canvas>();
        _pipeGameHud = gameObject.GetComponentInChildren<Canvas>();
    }

    public void OnHit()
    {
        interactionTip.SetActive(true);
        _lookingAt = true;
    }

    public void OnCancel()
    {
        if (_lookingAt)
        {
            interactionTip.SetActive(false);
            _lookingAt = false;
        }

    }

    public void OnActionPressed()
    {
        Debug.Log("Action Key Pressed!");
        if (_lookingAt)
        {
            Cursor.lockState = CursorLockMode.None;
            _gameManager.DisablePlayerControl();
            _gameManager.SetIsInPipeGame(true);
            input.camera.enabled = false;
            gameCamera.enabled = true;
            interactionTip.SetActive(false);
            gameObject.GetComponent<BoxCollider>().enabled = false;
            _hud.enabled = false;
            _pipeGameHud.enabled = true;
        }
    }

    public void OnComplete()
    {
        gameObject.GetComponent<BoxCollider>().enabled = true;
        gameCamera.enabled = false;
        input.camera.enabled = true;
        _pipeGameHud.enabled = false;
        _gameManager.SetIsInPipeGame(false);
        _gameManager.EnablePlayerControl();
        _hud.enabled = true;
    }
}
