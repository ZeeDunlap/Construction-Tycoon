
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
    private bool _lookingAt;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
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
        interactionTip.SetActive(false);
        _lookingAt = false;
    }

    public void OnActionPressed(InputAction.CallbackContext context)
    {
        Debug.Log("Action Key Pressed!");
        if (_lookingAt)
        {
            Cursor.lockState = CursorLockMode.None;
            GameManager.instance.DisablePlayerControl();
            GameManager.instance.SetIsInPipeGame(true);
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
        GameManager.instance.SetIsInPipeGame(false);
        GameManager.instance.EnablePlayerControl();
        _hud.enabled = true;
    }
}
