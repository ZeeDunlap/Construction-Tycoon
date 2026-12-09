using UnityEngine;

public class CompleteQuestOnEnter : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (!gameManager.GetQuestManager().HasFinishedQuest("02_ViewBountyBoard"))
            {
                gameManager.GetQuestManager().FinishQuest("02_ViewBountyBoard");
            }
        }
    }
}
