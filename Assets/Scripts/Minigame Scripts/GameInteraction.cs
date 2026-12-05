
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GameInteraction : MonoBehaviour
{
    public GameObject interactionTip;
    public Camera gameCamera;
    public PlayerInput input;
    public JobPostInteraction jobPost;
    public GameObject completeButton;

    //private Canvas _hud;
    private Canvas _GameHud;
    private GameManager _gameManager;
    private bool _lookingAt;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        _GameHud = gameObject.GetComponentInChildren<Canvas>();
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
            _gameManager.SetIsInGame(true);
            input.camera.enabled = false;
            gameCamera.enabled = true;
            interactionTip.SetActive(false);
            gameObject.GetComponent<BoxCollider>().enabled = false;
            _GameHud.enabled = true;
        }
    }

    public void OnComplete()
    {
        gameObject.GetComponent<BoxCollider>().enabled = true;
        gameCamera.enabled = false;
        input.camera.enabled = true;
        _GameHud.enabled = false;
        _gameManager.SetIsInGame(false);
        _gameManager.EnablePlayerControl();
        jobPost.CompleteJob();
        completeButton.SetActive(false);
    }
}
