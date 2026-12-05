using UnityEngine;
using UnityEngine.InputSystem;

public class JobPostInteraction : MonoBehaviour
{
    public GameObject interactionTip;
    public GameManager gameManager;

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
        Debug.Log("Action Key Pressed!");
        if (_lookingAt)
        {
            Debug.Log("Job accepted");
        }
    }

    public void CompleteJob()
    {
        gameManager.AddMoney(500);
    }
}
