using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Audio.ProcessorInstance;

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

        // if the color is copper, the wire does no need to be changed
        if (color == "copper")
        {
            return;
        }

        // set c to black by default
        Color c = Color.black;

        // if the color is white, set c to white
        if (color == "white")
        {
            c = Color.white;
        }

        foreach (Transform child in GetComponent<WireController>().transform)
        {
            child.GetComponent<Renderer>().material.color = c;
            child.GetComponent<Renderer>().material.SetFloat("_Smoothness", 0);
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
