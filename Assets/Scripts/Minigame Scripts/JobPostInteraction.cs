using TMPro;
using Unity.Mathematics;
using UnityEngine;

public class JobPostInteraction : MonoBehaviour
{
    public HUDController hudController;
    public GameObject interactionTip;
    public GameObject canvas;
    public GameObject paymentText;
    public GameObject descriptionText;
    public string jobType;

    
    private GameManager _gameManager;
    private int payment;
    private bool _lookingAt;
    private bool _accepted = false;
    private string jobDescription;
    private string[] jobDescriptions;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        payment = UnityEngine.Random.Range(15, 50) * 10;
        if (jobType == "Pipe")
        {
            jobDescriptions = new string[]
            {
                "Install a new sink.",
                "Replace a dripping faucet.",
                "Replace a leaking pipe under the sink.",
                "Install a new showerhead.",
                "Replace the leaking bathtub drain."
            };
        }
        else if (jobType == "Wire")
        {
            jobDescriptions = new string[]
            {
                "Install a new light fixture.",
                "Replace a broken outlet.",
                "Repair a bare wire.",
                "Install a new ceiling fan.",
                "Replace a damaged electrical panel."
            };
        }
        else
        {
            Debug.Log("invalid job type");
            jobDescriptions = new string[] { jobType };
        }
        jobDescription = jobDescriptions[UnityEngine.Random.Range(0, jobDescriptions.Length)];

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
            descriptionText.GetComponent<TextMeshProUGUI>().text = jobDescription;
        }
    }

    public void CompleteJob()
    {
        if (_accepted)
        {
            if (!_gameManager.GetQuestManager().HasFinishedQuest("04_CompletedJob"))
            {
                _gameManager.GetQuestManager().FinishQuest("04_CompletedJob");
            }
            hudController.AddMoney(payment);
            hudController.AddXP(payment / 10);
            // The amount of money received for the next job is increased depending on the player's level
            payment = (int)(UnityEngine.Random.Range(15, 50) * math.pow(1.25, hudController.level - 1)) * 10;
            jobDescription = jobDescriptions[UnityEngine.Random.Range(0, jobDescriptions.Length)];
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
        if (!_gameManager.GetQuestManager().HasFinishedQuest("03_SelectAJob"))
        {
            _gameManager.GetQuestManager().FinishQuest("03_SelectAJob");
        }
        _accepted = true;
        CloseCanvas();
    }
}