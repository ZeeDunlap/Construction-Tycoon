using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;
using UnityGLTF.Interactivity.VisualScripting.Export;
using static UnityEngine.Audio.ProcessorInstance;

public class WireGameManager : MonoBehaviour
{
    public bool test;
    public int offset = 5;
    public float spacing = .25f;
    public GameObject screw;
    public GameObject wire;
    private BoxCollider box;
    public GameObject completeButton;

    private static int boardSize = 5;
    private float cellSize = 0.13f;
    private string[] colors = { "gold", "silver", "green" };
    private Vector3[] coordinates = new Vector3[boardSize * boardSize];
    private GameObject[,] board = new GameObject[boardSize, boardSize];
    private ScrewController[] screws = new ScrewController[6];


    void OnEnable()
    {
        // fill the coordinates array with all possible coordinates
        int index = 0; 
        for (int row = 0; row < boardSize; row++)
        {
            for (int col = 0; col < boardSize; col++)
            {
                coordinates[index++] = new Vector3((row - boardSize/2) * spacing, (col - boardSize/2) * spacing, offset) + transform.position;
            }
        }
        Shuffle<Vector3>(coordinates);

        StartGame();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void StartGame()
    {
        int index = 0;
        foreach (string color in colors)
        {
            ScrewController screw1 = Instantiate(screw, coordinates[index], screw.transform.rotation, GetComponent<Transform>()).GetComponent<ScrewController>();
            screw1.SetColor(color);
            screw1.transform.localScale = new Vector3(cellSize, cellSize, cellSize);
            screws[index++] = screw1;

            ScrewController screw2 = Instantiate(screw, coordinates[index], screw.transform.rotation, GetComponent<Transform>()).GetComponent<ScrewController>();
            screw2.SetColor(color);
            screw2.transform.localScale = new Vector3(cellSize, cellSize, cellSize);
            screw2.Rotate();
            screws[index++] = screw2;

            screw1.SetPartner(screw2);
            screw2.SetPartner(screw1);
        }

        foreach (ScrewController screw in screws)
        {
            foreach (Transform child in screw.transform)
            {
                if (screw.GetColor() == "gold")
                {
                    child.GetComponent<Renderer>().material.color = Color.gold;
                }
                else if (screw.GetColor() == "silver")
                {
                    child.GetComponent<Renderer>().material.color = Color.silver;
                }
                else if (screw.GetColor() == "green")
                {
                    child.GetComponent<Renderer>().material.color = Color.darkOliveGreen;
                }
            }
        }

    }

    public void Shuffle<T>(IList<T> list)
    {
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = Random.Range(0, n);
            T value = list[k];
            list[k] = list[n];
            list[n] = value;
        }
    }
}
