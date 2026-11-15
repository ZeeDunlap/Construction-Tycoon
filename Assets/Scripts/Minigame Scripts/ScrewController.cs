using System.Collections;
using TMPro;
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
            //Rotate();
            //partner.Rotate();
            StartCoroutine("MoveOverTime");
            partner.StartCoroutine("MoveOverTime");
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

    IEnumerator MoveOverTime()
    {
        Vector3 distance;
        Vector3 rotation;
        Vector3 startPosition = transform.position;
        float elapsedTime = 0f;
        float duration = 0.5f;

        if (up)
        {
            distance = new Vector3(0, 0, 0.5f);
            rotation = new Vector3(0, 0, -270);
            up = false;
        }
        else
        {
            distance = new Vector3(0, 0, -0.5f);
            rotation = new Vector3(0, 0, 270);
            up = true;
        }

        while (elapsedTime < duration)
        {
            transform.transform.Translate(distance * Time.deltaTime * (1/duration));
            transform.transform.Rotate(rotation * Time.deltaTime * (1/duration));

            elapsedTime += Time.deltaTime;
            yield return null; // Wait until the next frame before looping
        }

        // Snap precisely to the target at the end to correct minor rounding errors
        transform.position = startPosition + distance;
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
