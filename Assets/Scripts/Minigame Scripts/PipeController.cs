using GLTF.Schema;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class PipeController : MonoBehaviour
{
    private const int UP = 0;
    private const int RIGHT = 1;
    private const int DOWN = 2;
    private const int LEFT = 3;

    // an array that holds which direction water can flow through
    private bool[] outlets = new bool[4];
    
    private Canvas canvas;
    private Camera _camera;
<<<<<<<< HEAD:Assets/Scripts/Minigame Scripts/PipeController.cs
    private bool test;
    private bool gameOver = false;
========
    private GameManager _gameManager;
>>>>>>>> main:Assets/Scripts/PipeGame/PipeController.cs

    // attributes that are used to check if a path from start to end has been created
    public int[] coordinates = new int[2];
    public bool isTraversed = false;
    
    private PipeController parent;
    private PlumbingGameManager plumbingGameManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
<<<<<<<< HEAD:Assets/Scripts/Minigame Scripts/PipeController.cs
        plumbingGameManager = gameObject.GetComponentInParent<PlumbingGameManager>();
========
        boardManager = gameObject.GetComponentInParent<BoardManager>();
        _gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
>>>>>>>> main:Assets/Scripts/PipeGame/PipeController.cs
        _camera = GameObject.FindWithTag("MinigameCamera").GetComponent<Camera>();
        // scale the size of the pipes based on the size of the UI
        // canvas = GetComponentInParent<Canvas>();
        // float scale = 1 / canvas.transform.localScale.x;

        // set the outlets of the pipes based on how many they have
        // the outlets determine if two pipes are connected to each other instead of just beside each other
        if (name.Equals("Pipe Straight(Clone)"))
        {
            outlets[UP] = true;
            outlets[DOWN] = true;
        }
        else if (name.Equals("Pipe Cross(Clone)"))
        {
            outlets[LEFT] = true;
            outlets[RIGHT] = true;
            outlets[UP] = true;
            outlets[DOWN] = true;
        }
        else if (name.Equals("Pipe T(Clone)"))
        {
            outlets[LEFT] = true;
            outlets[RIGHT] = true;
            outlets[DOWN] = true;
        }
        else if (name.Equals("Pipe Elbow(Clone)"))
        {
            outlets[LEFT] = true;
            outlets[DOWN] = true;
        }
        else if (name.Equals("Pipe End(Clone)"))
        {
            return;
        }
        else
        {
            Debug.Log("Invalid pipe name");
        }

        // rotate the pipe a random number of times to shuffle the board
        for (int i = 0; i < Random.Range(0, 4); i++)
        {
            RotatePipe();
        }

    }

    // Update is called once per frame
    void Update()
    {
<<<<<<<< HEAD:Assets/Scripts/Minigame Scripts/PipeController.cs
        if (!test && !GameManager.instance.IsInPipeGame()) return;
        if (Mouse.current.leftButton.wasPressedThisFrame && !gameOver)
========
        if (!_gameManager.IsInPipeGame()) return;
        if (Mouse.current.leftButton.wasPressedThisFrame)
>>>>>>>> main:Assets/Scripts/PipeGame/PipeController.cs
        {
            Ray ray = _camera.ScreenPointToRay(Mouse.current.position.ReadValue());
            Debug.DrawRay(ray.origin, ray.direction * 100f, Color.red, 2f, false);
            if (Physics.Raycast(ray, out RaycastHit hit, 50.0f))
            {
                Debug.Log($"Hit: {hit.transform.name}");
                Debug.DrawLine(ray.origin, hit.point, Color.green, 2f);
                // If ray hit this target, rotate it
                if (hit.transform == transform)
                {
                    RotatePipe();
                    // check if a path has been completed
                    if (plumbingGameManager.TraverseTree())
                    {
                        Debug.Log("Path Complete");
                    }
                }
            }
        }
    }

    private void RotatePipe()
    {
        // Debug.Log("Rotating Pipe");
        transform.Rotate(Vector3.back, 90f);
        // change the directions that water can flow to match the rotation
        bool tmp = outlets[0];
        outlets[0] = outlets[3];
        outlets[3] = outlets[2];
        outlets[2] = outlets[1];
        outlets[1] = tmp;
    }

    // change the color of the pipe to signify that water is flowing through
    public static IEnumerator ChangeColor(PipeController pipe)
    {
        yield return new WaitForSeconds(0.5f);
        foreach(Transform child in pipe.transform)
        {
            child.GetComponent<Renderer>().material.color = Color.darkTurquoise;
        }
        // recursively call this function until the path from end to beginning is colored
        if (pipe.parent != null)
        {
            pipe.StartCoroutine(ChangeColor(pipe.parent));
        }
    }

    public void setOutlets(bool[] outlets)
    {
        this.outlets = outlets;
    }
    public bool GetOutlet(int direction)
    {
        return outlets[direction];
    }

    public void SetScale(float scale)
    {
        // Debug.Log(string.Format("In Pipe changing scale: {0:F}", scale));
        transform.localScale = new Vector3(scale, scale, scale);
    }

    public void GameOver()
    {
        this.gameOver = true;
    }
    public void setTest(bool test)
    {
        this.test = test;
    }
    public void SetParent(PipeController parent)
    {
        this.parent = parent;
    }
}
