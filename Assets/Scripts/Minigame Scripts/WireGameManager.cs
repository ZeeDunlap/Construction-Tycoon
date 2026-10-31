using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;
using UnityGLTF.Interactivity.VisualScripting.Export;
using static UnityEngine.Audio.ProcessorInstance;
using static UnityEngine.Rendering.DebugUI.Table;

public class WireGameManager : MonoBehaviour
{
    public bool test;
    public int offset = 5;
    public float spacing = .25f;
    public GameObject screw;
    public GameObject wire;
    public GameObject completeButton;

    private static int boardSize = 5;
    private float cellSize = 0.13f;
    private string[] screwColors = { "gold", "silver", "green" };
    private string[] wireColors = { "black", "white", "copper" };
    private Vector3[] screwCoordinates = new Vector3[boardSize * boardSize];
    private Vector3[] wireCoordinates = new Vector3[boardSize * 2];
    private GameObject[,] board = new GameObject[boardSize, boardSize];
    private ScrewController[] screws = new ScrewController[6];
    private WireController[] wires = new WireController[3];
    private BoxCollider box;
    private Camera _camera;

    void OnEnable()
    {
        // fill the screwCoordinates array with all possible coordinates of the inside of the board
        int index = 0; 
        for (int row = 0; row < boardSize; row++)
        {
            for (int col = 0; col < boardSize; col++)
            {
                screwCoordinates[index++] = new Vector3((col - boardSize/2) * spacing, (row - boardSize/2) * spacing, offset) + transform.position;
            }
        }
        Shuffle<Vector3>(screwCoordinates);

        // fill the wireCoordinates array with the coordinates that are to the left and right sides of the board
        index = 0;
        for (int row = 0; row < boardSize; row++)
        {
            wireCoordinates[index++] = new Vector3((-1 - boardSize / 2) * spacing, (row - boardSize / 2) * spacing, offset) + transform.position;
        }
        for (int row = 0; row < boardSize; row++)
        {
            wireCoordinates[index++] = new Vector3((1 + boardSize / 2) * spacing, (row - boardSize / 2) * spacing, offset) + transform.position;
        }
        Shuffle<Vector3>(wireCoordinates);
    }

    private void Start()
    {
        _camera = GameObject.FindWithTag("MinigameCamera").GetComponent<Camera>();

        StartGame();
    }

    // Update is called once per frame
    void Update()
    {
        if (!test && !GameManager.instance.IsInPipeGame()) return;

    }

    private void StartGame()
    {
        // place the six screws
        int index = 0;
        foreach (string color in screwColors)
        {
            ScrewController screw1 = Instantiate(screw, screwCoordinates[index], screw.transform.rotation, GetComponent<Transform>()).GetComponent<ScrewController>();
            screw1.SetColor(color);
            screw1.transform.localScale = new Vector3(cellSize, cellSize, cellSize);
            screws[index++] = screw1;

            ScrewController screw2 = Instantiate(screw, screwCoordinates[index], screw.transform.rotation, GetComponent<Transform>()).GetComponent<ScrewController>();
            screw2.SetColor(color);
            screw2.transform.localScale = new Vector3(cellSize, cellSize, cellSize);
            screw2.Rotate();
            screws[index++] = screw2;

            screw1.SetPartner(screw2);
            screw2.SetPartner(screw1);
        }

        // place the wires
        index = 0;
        foreach (string color in wireColors)
        {
            WireController wire1 = Instantiate(wire, wireCoordinates[index], wire.transform.rotation, GetComponent<Transform>()).GetComponent<WireController>();
            wire1.SetColor(color);
            wire1.transform.localScale = new Vector3(cellSize, cellSize, cellSize);
            wires[index++] = wire1;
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
