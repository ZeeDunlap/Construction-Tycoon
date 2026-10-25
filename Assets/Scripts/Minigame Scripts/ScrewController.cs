using UnityEngine;

public class ScrewController : MonoBehaviour
{
    private int[] coordinates = new int[2];
    private string color;
    private bool test = true;
    private bool up = true;
    private ScrewController partner;   

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!test && !GameManager.instance.IsInPipeGame()) return;
        
    }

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
        //partner.Rotate();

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
    }
    public void SetPartner(ScrewController partner)
    {
        this.partner = partner;
    }
}
