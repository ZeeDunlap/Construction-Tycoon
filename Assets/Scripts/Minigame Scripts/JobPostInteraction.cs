using UnityEngine;
using UnityEngine.InputSystem;

public class JobPostInteraction : MonoBehaviour
{
    public GameObject interactionTip;
    public GameObject canvas;
    public GameManager gameManager;
    public string jobType;

    private bool _lookingAt;
    private GameManager _gameManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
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
        if (_lookingAt)
        {
            Cursor.lockState = CursorLockMode.None;
            _gameManager.DisablePlayerControl();
            canvas.SetActive(true);
        }
    }

    public void CompleteJob()
    {
        int payment;
        if (jobType == "Pipe") {
            payment = 200;
        }
        else
        {
            payment = 250;
        }
        gameManager.AddMoney(payment);
    }

    public void CloseCanvas()
    {
        canvas.SetActive(false);
        _gameManager.EnablePlayerControl();
    }
}
