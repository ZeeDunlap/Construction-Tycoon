using Management;
using UnityEngine;

public class FoundationFiller : MonoBehaviour
{
    public bool isBuilding = false;
    public float heightChange;
    private float _defaultHeight;
    private BoxCollider _collider;
    private QuestManager _questManager;
    private InteractionHandler _interactionHandler;
    
    [SerializeField] GameObject InteractionHint;


    private void Awake()
    {
        _defaultHeight = transform.position.y;
        _collider = GetComponent<BoxCollider>();
        _questManager = GameObject.Find("GameManager").GetComponent<GameManager>().GetQuestManager();
        _interactionHandler = GetComponent<InteractionHandler>();
        /*_interactionHint = GameObject.FindAnyObjectByType<>("BuildInteractionTip");*/
    }

    public void ShowTooltip()
    {
        Debug.Log("Showing Tooltip for Foundation");
        InteractionHint.SetActive(true);
    }

    public void HideTooltip()
    {
        InteractionHint.SetActive(false);
    }

    public void StartBuild()
    {
        isBuilding = true;
    }

    public void PauseBuild()
    {
        isBuilding = false;
    }

    private void OnCompleted()
    {
        _interactionHandler.DisableHoverTrigger();
        Debug.Log("Completed Foundation");
        _questManager.FinishQuest("01_BuildFoundation");
    }

    private void Update()
    {
        if (transform.position.y <= _defaultHeight + heightChange)
        {
            if (isBuilding)
            {
                transform.position += heightChange * Time.deltaTime * Vector3.up;
                _collider.center -= heightChange * Time.deltaTime * Vector3.up;
            }
        }
        else
        {
            // Disable This Script when completed
            enabled = false;
            OnCompleted();
        }
    }
}
