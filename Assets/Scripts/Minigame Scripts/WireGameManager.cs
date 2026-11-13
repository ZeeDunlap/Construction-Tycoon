using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Rendering.DebugUI.Table;

public class WireGameManager : MonoBehaviour
{
    public bool test;
    public GameObject screw;
    public GameObject wire;
    public GameObject completeButton;
    public GameObject obstacle;

    private bool gameOver = false;
    private int pathsCompleted = 0;
    private int offset = 0;
    private float spacing;
    private static int boardSize = 5;
    private float cellSize;
    private string[] screwColors = { "gold", "silver", "green" };
    private string[] wireColors = { "black", "white", "copper" };
    private List<int[]> screwCoordinates = new List<int[]>();
    private Vector3[] wireCoordinates = new Vector3[boardSize * 2];
    private GameObject[,] board = new GameObject[boardSize, boardSize];
    private ScrewController[] screws = new ScrewController[6];
    private WireController[] wires = new WireController[3];
    private GameObject[] obstacles = new GameObject[3];
    private BoxCollider box;
    private Camera _camera;
    private GameObject activeWire;
    private GameManager _gameManager;

    void OnEnable()
    {

    }

    private void Start()
    {
        _camera = GameObject.FindWithTag("MinigameCamera").GetComponent<Camera>();
        if (!test)
        {
            _gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        }
        box = GetComponent<BoxCollider>();

        float boxSize = Mathf.Min(box.size.x, box.size.y);
        spacing = boxSize / boardSize;
        cellSize = spacing / 2.0f;

        // fill the screwCoordinates array with all possible coordinates of the inside of the board
        int index = 0;
        for (int row = 0; row < boardSize; row++)
        {
            for (int col = 0; col < boardSize; col++)
            {
                screwCoordinates.Add(new int[] { row, col });
            }
        }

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

        StartGame();
    }

    // Update is called once per frame
    void Update()
    {
        if (!test && !_gameManager.IsInPipeGame() || gameOver) return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = _camera.ScreenPointToRay(Mouse.current.position.ReadValue());
            Debug.DrawRay(ray.origin, ray.direction * 100f, Color.red, 2f, false);
            if (Physics.Raycast(ray, out RaycastHit hit, 50.0f))
            {
                Debug.DrawLine(ray.origin, hit.point, Color.green, 2f);
                // check if a wire has been clicked
                if (hit.transform.name == "Wire(Clone)" && activeWire == null)
                {
                    activeWire = hit.transform.gameObject;

                    // disconnect the wire from the screw
                    // allow the screw to be toggled again
                    foreach (ScrewController screw in screws)
                    {
                        if (!screw.GetComponent<ScrewController>().CanBeToggled() &&
                            screw.GetComponent<ScrewController>().MatchesWire(activeWire.GetComponent<WireController>()))
                        {
                            screw.GetComponent<ScrewController>().SetCanBeToggled(true);
                            pathsCompleted--;
                        }
                    }
                    activeWire.GetComponent<WireController>().ResetPath();
                }
                // check if a screw has been clicked
                // if the lowered screw is beneath a wire, the pair can not be toggled
                else if (hit.transform.name == "Screw(Clone)" &&
                    board[hit.transform.GetComponent<ScrewController>().GetPartner().GetCoordinates()[0],
                    hit.transform.GetComponent<ScrewController>().GetPartner().GetCoordinates()[1]].transform.childCount == 0)
                {
                    hit.transform.GetComponent<ScrewController>().Toggle();
                }
            }

        }
        // set the active wire to null if the mouse button is released
        else if (Mouse.current.leftButton.wasReleasedThisFrame && activeWire != null)
        {
            activeWire.GetComponent<WireController>().ErasePath();
            activeWire = null;
        }
        // drag the wires using the mouse
        else if (Mouse.current.leftButton.isPressed)
        {
            Ray ray = _camera.ScreenPointToRay(Mouse.current.position.ReadValue());
            Debug.DrawRay(ray.origin, ray.direction * 100f, Color.red, 2f, false);
            if (Physics.Raycast(ray, out RaycastHit hit, 50.0f) && activeWire != null)
            {
                Debug.DrawLine(ray.origin, hit.point, Color.green, 2f);
                WireController activeWireController = activeWire.GetComponent<WireController>();

                // if the space is empty, place a wire
                if (hit.transform.name == "EmptySpace(Clone)")
                {
                    if (hit.transform.childCount == 0)
                    {
                        PlaceWire(hit.transform.gameObject, activeWire);
                    }
                    else
                    {
                        return;
                    }
                }
                // if the space is a screw, check if the wire matches the screw
                else if (hit.transform.name == "Screw(Clone)" && hit.transform.GetComponent<ScrewController>().MatchesWire(activeWireController))
                {
                    ScrewController screw = hit.transform.GetComponent<ScrewController>();
                    // if the wire and screw match, complete the path

                    PlaceWire(board[screw.GetCoordinates()[0], screw.GetCoordinates()[1]], activeWire);
                    activeWireController.Completepath();

                    // check if this was the last wire
                    pathsCompleted++;
                    if (pathsCompleted == wires.Length)
                    {
                        gameOver = true;
                        completeButton.SetActive(true);
                    }
                    activeWire = null;
                }

                // if the space is anything except a wire that is the same color or a wire terminal, erase the path
                else if ((hit.transform.gameObject == activeWireController.GetLastWire()) == false && (hit.transform.name != "Wire(Clone)"))
                {
                    activeWireController.ErasePath();
                    activeWire = null;
                }


            }
        }
    }

    public void RestartGame()
    {
        gameOver = false;
        completeButton.SetActive(false);
        pathsCompleted = 0;

        foreach (ScrewController screw in screws)
        {
            Destroy(screw.gameObject);
        }
        foreach (WireController wire in wires)
        {
            Destroy(wire.gameObject);
        }
        foreach (GameObject empty in board)
        {
            Destroy(empty);
        }
        foreach (GameObject obstacle in obstacles)
        {
            Destroy(obstacle);
        }

        StartGame();

    }

    private void StartGame()
    {
        Shuffle<int[]>(screwCoordinates);
        Shuffle<Vector3>(wireCoordinates);


        // place the six screws
        int coordinateIndex = 0;
        int index = 0;
        foreach (string color in screwColors)
        {
            // add a screw pair
            for (int i = 0; i < 2; i++)
            {
                int row = screwCoordinates[coordinateIndex][0];
                int column = screwCoordinates[coordinateIndex++][1];
                Vector3 coordinates = new Vector3((column - boardSize / 2) * spacing, (row - boardSize / 2) * spacing, offset) + transform.position;
                ScrewController s = Instantiate(screw, coordinates, screw.transform.rotation, GetComponent<Transform>()).GetComponent<ScrewController>();
                s.SetColor(color);
                s.transform.localScale = new Vector3(cellSize, cellSize, cellSize);
                s.SetCoordinates(row, column);
                screws[index++] = s;
            }
            screws[index - 1].SetPartner(screws[index - 2]);
            screws[index - 2].SetPartner(screws[index - 1]);
            screws[index - 2].Rotate();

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


        // place three obstacles
        index = 0;
        for (int j = 0; j < obstacles.Length; j++)
        {
            // prevent obstacles from spawning in front of a wire terminal
            bool again = true;
            while (again)
            {
                foreach (WireController wire in wires)
                {
                    if (wire.transform.position.y == (screwCoordinates[coordinateIndex][0] - boardSize / 2) * spacing &&
                        (screwCoordinates[coordinateIndex][1] == 0 || screwCoordinates[coordinateIndex][1] == boardSize - 1))
                    {
                        coordinateIndex++;
                        again = true;
                        break;
                    }
                    else
                    {
                        again = false;
                    }
                }
            }
            int row = screwCoordinates[coordinateIndex][0];
            int column = screwCoordinates[coordinateIndex][1];
            Vector3 coordinates = new Vector3((column - boardSize / 2) * spacing, (row - boardSize / 2) * spacing, offset) + transform.position;
            obstacles[index] = Instantiate(obstacle, coordinates, obstacle.transform.rotation, GetComponent<Transform>());
            obstacles[index++].transform.localScale = new Vector3(cellSize * 1.5f, cellSize * 1.5f, cellSize * 1.5f);
            coordinateIndex++;
        }

        // fill the empty spaces in the board with empty objects
        GameObject emptySpace = new GameObject("EmptySpace");
        for (int row = 0; row < boardSize; row++)
        {
            for (int col = 0; col < boardSize; col++)
            {
                GameObject temp = Instantiate(emptySpace, new Vector3((col - boardSize / 2) * spacing, (row - boardSize / 2) * spacing, offset) + transform.position, new Quaternion(0, 0, 0, 0), GetComponent<Transform>());
                temp.transform.localScale = new Vector3(cellSize, cellSize, cellSize);
                board[row, col] = temp;
                board[row, col].AddComponent<BoxCollider>().transform.localScale = new Vector3(spacing, spacing, spacing / 4);
            }
        }
        Destroy(emptySpace);

    }

    private void PlaceWire(GameObject cell, GameObject activeWire)
    {
        GameObject wire = Instantiate(activeWire, cell.transform);
        wire.transform.localScale = new Vector3(2, .5f, .5f);
        wire.transform.localPosition = Vector3.zero;

        WireController wireController = activeWire.GetComponent<WireController>();

        // check which direction the wire should face
        // and offset it so that it goes from the center of one cell to the center of the next cell
        if (Mathf.Abs(wire.transform.position.x - wireController.GetLastWire().transform.position.x) > spacing)
        {
            if (wire.transform.position.x < wireController.GetLastWire().transform.position.x)
            {
                wire.transform.localPosition += new Vector3(spacing * 2.25f, 0, 0);
            }
            else if (wire.transform.position.x > wireController.GetLastWire().transform.position.x)
            {
                wire.transform.localPosition += new Vector3(-spacing * 2.25f, 0, 0);
            }
        }
        else if (wire.transform.position.y == wireController.GetLastWire().transform.position.y)
        {
            if (wire.transform.position.x < wireController.GetLastWire().transform.position.x)
            {
                wire.transform.localPosition += new Vector3(spacing * 2.25f, 0, 0);
            }
            else if (wire.transform.position.x > wireController.GetLastWire().transform.position.x)
            {
                wire.transform.localPosition += new Vector3(-spacing * 2.25f, 0, 0);
            }
        }
        else
        {
            if (wire.transform.position.y < wireController.GetLastWire().transform.position.y)
            {
                wire.transform.localPosition += new Vector3(0, spacing * 2.25f, 0);
                wire.transform.Rotate(new Vector3(90, 0, 0));
            }
            else if (wire.transform.position.y > wireController.GetLastWire().transform.position.y)
            {
                wire.transform.localPosition += new Vector3(0, -spacing * 2.25f, 0);
                wire.transform.Rotate(new Vector3(90, 0, 0));
            }
        }


        wireController.AddToPath(wire);
    }

    private bool IsSolavable()
    {
        return true;
    }

    public void Shuffle<T>(IList<T> list)
    {
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = UnityEngine.Random.Range(0, n);
            T value = list[k];
            list[k] = list[n];
            list[n] = value;
        }
    }
}
