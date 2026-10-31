using UnityEngine;

public class WireController : MonoBehaviour
{
    private string color;
    private bool gameOver = false;
    private bool test = true;
    private Camera _camera;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void SetColor(string color)
    {
        this.color = color;
        if (color == "black")
        {
            GetComponent<Renderer>().material.color = Color.black;
            GetComponent<Renderer>().material.SetFloat("_Smoothness", 0);
        }
        else if (color == "white")
        {
            GetComponent<Renderer>().material.color = Color.white;
            GetComponent<Renderer>().material.SetFloat("_Smoothness", 0);
        }
    }
}
