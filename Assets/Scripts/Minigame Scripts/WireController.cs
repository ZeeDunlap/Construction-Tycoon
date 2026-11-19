using System.Collections.Generic;
using UnityEngine;

public class WireController : MonoBehaviour
{
    private string color;
    private bool pathComplete;
    private List<GameObject> path = new List<GameObject>();
    private List<int[,]> possiblePaths = new List<int[,]>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        path.Add(gameObject);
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
    public string GetColor()
    {
        return color;
    }
    public GameObject GetLastWire()
    {
        if (path.Count == 0)
        {
            return null;
        }
        else
        {
            return path[path.Count - 1];
        }
    }
    public List<int[,]> GetPossiblePaths()
    {
        return possiblePaths;
    }

    public void AddPossiblePath(int[,] path)
    {
        possiblePaths.Add(path);
    }
    public void AddToPath(GameObject gameObject)
    {
        path.Add(gameObject);
    }
    public void Completepath()
    {
        pathComplete = true;
    }
    // method to remove a path if a it is not completed
    public void ErasePath()
    {
        if (!pathComplete)
        {
            foreach (GameObject wire in path)
            {
                if (wire == gameObject)
                {
                    continue;
                }
                Destroy(wire);
            }
            path = new List<GameObject>();
            path.Add(gameObject);
        }
    }
    // method to reset the path when the player clicks the starting wire
    // of a completed path
    public void ResetPath()
    {
        pathComplete = false;
        ErasePath();
    }
}
