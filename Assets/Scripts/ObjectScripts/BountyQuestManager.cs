using UnityEngine;

public class BountyQuestManager : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject questArrow;

    public void Update()
    {
        if (gameManager.GetQuestManager().IsActiveQuest("02_ViewBountyBoard"))
        {
            questArrow.SetActive(true);
        }
        else
        {
            questArrow.SetActive(false);
        }
    }
}
