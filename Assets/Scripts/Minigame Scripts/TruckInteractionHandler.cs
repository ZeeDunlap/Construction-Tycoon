using UnityEngine;
using UnityEngine.SceneManagement;

public class TruckInteractionHandler : MonoBehaviour
{
    public GameObject interactionTip;
    public bool atHangar = false;

    private float x;
    private float z;
    private GameObject player;
    private CharacterController playerCharacterController;
    private bool _lookingAt;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindWithTag("Player");
        playerCharacterController = player.GetComponent<CharacterController>();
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
            if (atHangar)
            {
                //SceneManager.LoadScene("Main");
                //return;
                x = 140f;
                z = 155f;
                atHangar = false;
            }
            else
            {
                //SceneManager.LoadScene("MiniGames");
                //return;
                x = 440f;
                z = 160f;
                atHangar = true;
            }

            // Temporarily disable the CharacterController for teleporting.
            if (playerCharacterController != null)
            {
                playerCharacterController.enabled = false;
            }

            player.transform.position = new Vector3(x, player.transform.position.y, z + 2);
            interactionTip.SetActive(false);

            if (playerCharacterController != null)
            {
                playerCharacterController.enabled = true;
            }

            // move the truck
            if(atHangar)
            {
                transform.position = new Vector3(x, transform.position.y, z);
            }
            else
                transform.position = new Vector3(x, transform.position.y, z + 5);
        }
    }
}
