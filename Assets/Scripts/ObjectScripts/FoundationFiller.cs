using Management;
using UnityEngine;

public class FoundationFiller : MonoBehaviour
{
    public bool isBuilding = false;
    public bool completed = false;
    public float heightChange;
    private float _defaultHeight;
    private BoxCollider _collider;
    private QuestManager _questManager;


    private void Awake()
    {
        _defaultHeight = transform.position.y;
        _collider = GetComponent<BoxCollider>();
        _questManager = GameObject.Find("GameManager").GetComponent<GameManager>().GetQuestManager();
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
            if (!completed)
            {
                completed = true;
                OnCompleted();
            }
        }
    }
}
