using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class WireGameManager : MonoBehaviour
{
    public bool test;
    public GameObject screw;
    public GameObject wire;
    public GameObject completeButton;
    public GameObject obstacle;
    public Camera camera;

    private bool gameOver = false;
    private int pathsCompleted = 0;
    private int offset = 0;
    private float spacing;
    private static int boardSize = 5;
    private static int numberOfObstacles = (int)(boardSize / 1.5 + .5);
    private float cellSize;
    private string[] screwColors = { "gold", "silver", "green" };
    private string[] wireColors = { "black", "white", "copper" };
    private List<int[]> screwCoordinates = new List<int[]>();
    private Vector3[] wireCoordinates = new Vector3[boardSize * 2];
    private GameObject[,] board = new GameObject[boardSize, boardSize];
    private ScrewController[] screws = new ScrewController[6];
    private WireController[] wires = new WireController[3];
    private GameObject[] obstacles = new GameObject[numberOfObstacles];
    private BoxCollider box;
    private GameObject activeWire;
    private GameManager _gameManager;

    private void Start()
    {
        //_camera = GameObject.FindWithTag("MinigameCamera").GetComponent<Camera>();
        if (!test)
        {
            _gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        }
        box = GetComponent<BoxCollider>();

        float boxSize = Mathf.Min(box.size.x, box.size.y);
        spacing = boxSize / boardSize;
        cellSize = spacing / 2.0f;

        // fill the wireCoordinates array with the coordinates that are to the left and right sides of the board
        int index = 0;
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
        if (!test && !_gameManager.IsInGame() || gameOver) return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = camera.ScreenPointToRay(Mouse.current.position.ReadValue());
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
            Ray ray = camera.ScreenPointToRay(Mouse.current.position.ReadValue());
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
                    screw.SetCanBeToggled(false);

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
        screwCoordinates = new List<int[]>();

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
        // fill the screwCoordinates array with all possible coordinates of the inside of the board
        int index = 0;
        for (int row = 0; row < boardSize; row++)
        {
            for (int col = 0; col < boardSize; col++)
            {
                screwCoordinates.Add(new int[] { row, col });
            }
        }

        Shuffle<int[]>(screwCoordinates);
        Shuffle<Vector3>(wireCoordinates);

        // place the wires
        index = 0;
        foreach (string color in wireColors)
        {
            WireController wire1 = Instantiate(wire, wireCoordinates[index], wire.transform.rotation, GetComponent<Transform>()).GetComponent<WireController>();
            wire1.SetColor(color);
            wire1.transform.localScale = new Vector3(cellSize, cellSize, cellSize);
            wires[index++] = wire1;
        }

        // prevent obstacles or screws from spawning in front of a wire terminal
        index = 0;
        int coordinateIndex;
        List<int[]> blockedCoordinates = new List<int[]>();
        foreach (WireController wire in wires)
        {
            coordinateIndex = 0;
            foreach (int[] coordinate in screwCoordinates)
            {
                int row = (int)((wire.transform.position.y - transform.position.y) / spacing + boardSize / 2 + .05);
                if (row == coordinate[0] &&
                ((coordinate[1] == 0 && wire.transform.localPosition.x < 0) ||
                (coordinate[1] == boardSize - 1 && wire.transform.localPosition.x > 0)))
                {
                    blockedCoordinates.Add(coordinate);
                }
                coordinateIndex++;
            }
        }
        for (int i = 0; i < blockedCoordinates.Count; i++)
        {
            screwCoordinates.Remove(blockedCoordinates[i]);
        }

        // place three obstacles
        index = 0;
        coordinateIndex = 0;
        for (int j = 0; j < obstacles.Length; j++)
        {
            int row = screwCoordinates[coordinateIndex][0];
            int column = screwCoordinates[coordinateIndex][1];
            Vector3 coordinates = new Vector3((column - boardSize / 2) * spacing, (row - boardSize / 2) * spacing, offset) + transform.position;
            obstacles[index] = Instantiate(obstacle, coordinates, obstacle.transform.rotation, GetComponent<Transform>());
            obstacles[index++].transform.localScale = new Vector3(cellSize * 1.5f, cellSize * 1.5f, cellSize * 1.5f);
            coordinateIndex++;
        }

        // place the six screws
        index = 0;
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

        if(!IsSolvable()) 
        {
            RestartGame();
        }

    }

    private void PlaceWire(GameObject cell, GameObject activeWire)
    {
        GameObject wire = Instantiate(activeWire, cell.transform);
        wire.transform.localScale = new Vector3(.5f, .5f, 2f);
        wire.transform.localPosition = Vector3.zero;

        WireController wireController = activeWire.GetComponent<WireController>();

        // check which direction the wire should face
        // and offset it so that it goes from the center of one cell to the center of the next cell
        if (Mathf.Abs(wire.transform.position.x - wireController.GetLastWire().transform.position.x) >= spacing)
        {
            if (wire.transform.position.x < wireController.GetLastWire().transform.position.x)
            {
                wire.transform.localPosition += new Vector3(spacing * 1.6f, 0, 0);
            }
            else if (wire.transform.position.x > wireController.GetLastWire().transform.position.x)
            {
                wire.transform.localPosition += new Vector3(-spacing * 1.6f, 0, 0);
            }
        }
        else if (wire.transform.position.y == wireController.GetLastWire().transform.position.y)
        {
            if (wire.transform.position.x < wireController.GetLastWire().transform.position.x)
            {
                wire.transform.localPosition += new Vector3(spacing * 1.6f, 0, 0);
            }
            else if (wire.transform.position.x > wireController.GetLastWire().transform.position.x)
            {
                wire.transform.localPosition += new Vector3(-spacing * 1.6f, 0, 0);
            }
        }
        else
        {
            if (wire.transform.position.y < wireController.GetLastWire().transform.position.y)
            {
                wire.transform.localPosition += new Vector3(0, spacing * 1.6f, 0);
                wire.transform.Rotate(new Vector3(0, 0, 90));
            }
            else if (wire.transform.position.y > wireController.GetLastWire().transform.position.y)
            {
                wire.transform.localPosition += new Vector3(0, -spacing * 1.6f, 0);
                wire.transform.Rotate(new Vector3(0, 0, 90));
            }
        }


        wireController.AddToPath(wire);
    }

    private bool IsSolvable()
    {
        List<List<List<int[]>>> allPaths = new List<List<List<int[]>>>();
        foreach (WireController wire in wires)
        {
            allPaths.Add(FindPaths(wire));
        }

        bool valid = true;
        // search for a solution with no overlapping paths
        foreach (List<int[]> path1 in allPaths[0])
        {
            int x = 0;
            foreach (int[] coordinate1 in path1)
            {
                for (int i = x; i < allPaths[1].Count; i++)
                {
                    valid = true;
                    List<int[]> path2 = allPaths[1][i];
                    int y = 0;
                    foreach (int[] coordinate2 in path2)
                    {   
                        if ((coordinate1[0] == coordinate2[0]) && (coordinate1[1] == coordinate2[1]))
                        {
                            valid = false;
                            x++;
                            break;
                        }
                        for (int j = y; j < allPaths[2].Count; j++)
                        {
                            List<int[]> path3 = allPaths[2][j];
                            valid = true;
                            foreach (int[] coordinate3 in path3)
                            {
                                if ((coordinate1[0] == coordinate3[0]) && (coordinate1[1] == coordinate3[1]) ||
                                    (coordinate2[0] == coordinate3[0]) && (coordinate2[1] == coordinate3[1]))
                                {
                                    valid = false;
                                    y++;
                                    break;
                                }
                            }
                            if (valid)
                            {
                                 break;
                            }
                        }


                    }
                    if (valid)
                    {
                        break;
                    }

                }
            }
            if (valid)
            {
                return true;
            }

        }

        return valid;
    }

    private List<List<int[]>> FindPaths(WireController wire)
    {
        int[,] targets = new int[2, 2];
        foreach (ScrewController screw in screws)
        {
            if (screw.MatchesWire(wire))
            {
                targets[0, 0] = screw.GetCoordinates()[0];
                targets[0, 1] = screw.GetCoordinates()[1];
                targets[1, 0] = screw.GetPartner().GetCoordinates()[0];
                targets[1, 1] = screw.GetPartner().GetCoordinates()[1];
                break;
            }
        }

        int[] currentPosition = new int[2];
        if (wire.transform.localPosition.x < 0)
        {
            currentPosition[1] = 0;
        }
        else
        {
            currentPosition[1] = boardSize - 1;
        }
        currentPosition[0] = (int)(((wire.transform.position.y - transform.position.y) / spacing) + boardSize / 2);

        List<int[]> explored = new List<int[]>();
        List<List<int[]>> possiblePaths = new List<List<int[]>>();
        TraverseTree(currentPosition, explored, targets, possiblePaths);
        possiblePaths.Sort((x, y) => x.Count.CompareTo(y.Count));
        return possiblePaths;
    }

    private bool IsBlocked(int[] coordinates)
    {
        // check if the position is outside of the board
        if (coordinates[0] < 0 || coordinates[0] >= boardSize
            || coordinates[1] < 0 || coordinates[1] >= boardSize)
        {
            return true;
        }
        // check if this is the position of an obstacle
        for (int i = 0; i < numberOfObstacles; i++)
        {
            if (screwCoordinates[i][0] == coordinates[0] && screwCoordinates[i][1] == coordinates[1])
            {
                return true;
            }
        }
        return false;
    }

    private bool IsGoal(int[] position, int[,] targets)
    {
        if ((position[0] == targets[0, 0] && position[1] == targets[0, 1]) ||
            (position[0] == targets[1, 0] && position[1] == targets[1, 1]))
        {
            return true;
        }
        else return false;
    }

    public void TraverseTree(int[] coordinates, List<int[]> explored, int[,] targets, List<List<int[]>> paths)
    {
        List<int[]> frontier = new List<int[]>();
        explored.Add(coordinates);

        // check if the current position is a goal
        if (IsGoal(coordinates, targets))
        {
            paths.Add(new List<int[]>(explored));
            return;
        }

        // check above
        int[] above = new int[] { coordinates[0] + 1, coordinates[1] };
        if (IsGoal(above, targets) || !IsBlocked(above))
        {
            bool traversed = false;
            foreach (int[] exploredCoordinate in explored)
            {
                if (exploredCoordinate[0] == above[0] && exploredCoordinate[1] == above[1])
                {
                    traversed = true;
                    break;
                }
            }
            if (!traversed)
            {
                frontier.Add(new int[] { coordinates[0] + 1, coordinates[1] });
            }
        }
        // check right
        int[] right = new int[] { coordinates[0], coordinates[1] + 1 };
        if (IsGoal(right, targets) || !IsBlocked(right))
        {
            bool traversed = false;
            foreach (int[] exploredCoordinate in explored)
            {
                if (exploredCoordinate[0] == right[0] && exploredCoordinate[1] == right[1])
                {
                    traversed = true;
                    break;
                }
            }
            if (!traversed)
            {
                frontier.Add(new int[] { coordinates[0], coordinates[1] + 1 });
            }
        }
        // check below
        int[] below = new int[] { coordinates[0] - 1, coordinates[1] };
        if (IsGoal(below, targets) || !IsBlocked(below))
        {
            bool traversed = false;
            foreach (int[] exploredCoordinate in explored)
            {
                if (exploredCoordinate[0] == below[0] && exploredCoordinate[1] == below[1])
                {
                    traversed = true;
                    break;
                }
            }
            if (!traversed)
            {
                frontier.Add(new int[] { coordinates[0] - 1, coordinates[1] });
            }
        }
        // check left
        int[] left = new int[] { coordinates[0], coordinates[1] - 1 };
        if (IsGoal(left, targets) || !IsBlocked(left))
        {
            bool traversed = false;
            foreach (int[] exploredCoordinate in explored)
            {
                if (exploredCoordinate[0] == left[0] && exploredCoordinate[1] == left[1])
                {
                    traversed = true;
                    break;
                }
            }
            if (!traversed)
            {
                frontier.Add(new int[] { coordinates[0], coordinates[1] - 1 });
            }
        }
        while (frontier.Count > 0)
        {
            TraverseTree(frontier[0], DeepCopy(explored), targets, paths);
            frontier.RemoveAt(0);
        }
        explored.Clear();
        return;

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

    public List<int[]> DeepCopy(List<int[]> a)
    {
        List<int[]> copy = new List<int[]>();
        foreach (int[] i in a)
        {
            int[] t = new int[i.Length];
            int index = 0;
            foreach (int j in i)
            {
                t[index++] = j;
            }
            copy.Add(t);
        }
        return copy;
    }
}
