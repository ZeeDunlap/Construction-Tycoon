using UnityEngine;
using UnityEngine.InputSystem;

public class ScrewController : MonoBehaviour
{
    private int[] coordinates = new int[2];
    private string color;
    private bool test = true;
    private bool up = true;
    private bool gameOver = false;
    private ScrewController partner;
    private Camera _camera;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _camera = GameObject.FindWithTag("MinigameCamera").GetComponent<Camera>();

    }

    // Update is called once per frame
    void Update()
    {
        if (!test && !GameManager.instance.IsInPipeGame()) return;
        if (Mouse.current.leftButton.wasPressedThisFrame && !gameOver)
        {
            Ray ray = _camera.ScreenPointToRay(Mouse.current.position.ReadValue());
            Debug.DrawRay(ray.origin, ray.direction * 100f, Color.red, 2f, false);
            if (Physics.Raycast(ray, out RaycastHit hit, 50.0f))
            {
                
                Debug.DrawLine(ray.origin, hit.point, Color.green, 2f);
                Debug.Log($"Hit: {hit.transform.name}");
                // If ray hit this target, toggle the screw pair
                if (hit.transform == transform)
                {
                    Toggle();
                }
            }
        }

    }

    // toggle this screw pair
    public void Toggle()
    {
        Rotate();
        partner.Rotate();
    }

    // raise/lower and rotate this screw
    public void Rotate()
    {
        if (up)
        {
            transform.Rotate(new Vector3(0, 0, -90));
            transform.Translate(new Vector3(0, 0, 0.5f));
            up = false;
        }
        else
        {
            transform.Rotate(new Vector3(0, 0, 90));
            transform.Translate(new Vector3(0, 0, -0.5f));
            up = true;
        }
    }

    public int[] GetCoordinates()
    {
        return this.coordinates;
    }
    public string GetColor()
    {
        return this.color;
    }

    public void SetCoordinates(int[] coordinates)
    {
        this.coordinates = coordinates;
    }
    public void SetColor(string color)
    {
        this.color = color;
        // change the colors of the screws
        foreach (Transform child in transform)
        {
            if (color == "gold")
            {
                child.GetComponent<Renderer>().material.color = Color.gold;
            }
            else if (color == "silver")
            {
                child.GetComponent<Renderer>().material.color = Color.silver;
            }
            else if (color == "green")
            {
                child.GetComponent<Renderer>().material.color = Color.darkOliveGreen;
            }
        }
    }
    public void SetPartner(ScrewController partner)
    {
        this.partner = partner;
    }

    public bool MatchesWire(WireController wire)
    {
        if (color == "gold" && wire.GetColor() == "black")
        {
            return true;
        }
        if (color == "silver" && wire.GetColor() == "white")
        {
            return true;
        }
        if (color == "green" && wire.GetColor() == "copper")
        {
            return true;
        }
        return false;
    } 
}
