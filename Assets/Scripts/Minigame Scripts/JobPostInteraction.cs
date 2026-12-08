using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class JobPostInteraction : MonoBehaviour
{
    public GameManager gameManager;
    public GameObject interactionTip;
    public GameObject canvas;
    public GameObject paymentText;
    public GameObject descriptionText;
    public string jobType;

    private bool _lookingAt;
    private GameManager _gameManager;
    private int payment;
    private bool _accepted = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        payment = Random.Range(15, 50) * 10;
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
            paymentText.GetComponent<TextMeshProUGUI>().text = $"Payment: ${payment}";
            descriptionText.GetComponent<TextMeshProUGUI>().text = jobType;
        }
    }

    public void CompleteJob()
    {
        if (_accepted)
        {
            gameManager.AddMoney(payment);
            payment = Random.Range(15, 50) * 10;
            _accepted = false;
        }

    }

    public void CloseCanvas()
    {
        canvas.SetActive(false);
        _gameManager.EnablePlayerControl();
    }

    public void AcceptJob()
    {
        _accepted = true;
        CloseCanvas();
    }
}