using UnityEngine;
using UnityEngine.InputSystem;

public class ScrewController : MonoBehaviour
{
    private int[] coordinates = new int[2];
    private string color;
    private bool up = true;
    private bool canBeToggled = true;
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

    }

    // toggle this screw pair
    public void Toggle()
    {
        if (canBeToggled)
        {
            Rotate();
            partner.Rotate();
        }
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
    public ScrewController GetPartner()
    {
        return this.partner;
    }
    public bool CanBeToggled()
    {
        return this.canBeToggled;
    }

    public void SetCoordinates(int row, int column)
    {
        this.coordinates[0] = row;
        this.coordinates[1] = column;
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
    public void SetCanBeToggled(bool canBeToggled)
    {
        this.canBeToggled = canBeToggled;
    }

    public bool MatchesWire(WireController wire)
    {
        if (color == "gold" && wire.GetColor() == "black")
        {
            canBeToggled = false;
            return true;
        }
        if (color == "silver" && wire.GetColor() == "white")
        {
            canBeToggled = false;
            return true;
        }
        if (color == "green" && wire.GetColor() == "copper")
        {
            canBeToggled = false;
            return true;
        }
        return false;
    } 
}
