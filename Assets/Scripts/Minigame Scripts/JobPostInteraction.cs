using UnityEngine;
using UnityEngine.InputSystem;

public class JobPostInteraction : MonoBehaviour
{
    public GameObject interactionTip;
    public GameManager gameManager;
    public string jobType;

    private bool _lookingAt;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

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
            Debug.Log("Job accepted");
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
}
