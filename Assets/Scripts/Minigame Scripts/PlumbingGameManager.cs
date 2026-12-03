using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class PlumbingGameManager : MonoBehaviour
{
    private const int UP = 0, RIGHT = 1, DOWN = 2, LEFT = 3;
    
    private static int boardSize = 5;
    private GameObject[,] board = new GameObject[boardSize, boardSize];
    private List<PipeController> frontier;
    private GameObject startPipe;
    private GameObject endPipe;
    private float cellSize;

    public Camera camera;
    private BoxCollider box;
    public GameObject completeButton;
    public List<GameObject> pipes;
    public bool test;
    public int offset = 5;
    public float spacing = 2f;


    private void OnEnable()
    {
        box = GetComponent<BoxCollider>();
        float availableWidth = box.size.x;
        float availableHeight = box.size.y;
        cellSize = Mathf.Min(
            availableWidth / boardSize,
            availableHeight / boardSize
        );
        cellSize = 0.13f;
        startGame();
    }

    // method to find the adjacent pipes that can be expanded
    private void ExploreFrontier(PipeController pipe)
    {
        int row = pipe.coordinates[0];
        int column = pipe.coordinates[1];

        // if this pipe has an outlet on the top, check the pipe to the top
        if (pipe.GetOutlet(UP) && row + 1 < boardSize)
        {
            PipeController topPipe = board[row + 1, column].GetComponent<PipeController>();
            // check if the pipe to the top has already been traversed
            // and if it has an outlet on the bottom
            if (!topPipe.isTraversed && topPipe.GetOutlet(DOWN))
            {
                //pipes are inserted into the front of the frontier to create a first in last out list
                topPipe.SetParent(pipe);
                frontier.Insert(0, topPipe);
            }
        }

        // if this pipe has an outlet on the right, check the pipe to the right
        if (pipe.GetOutlet(RIGHT) && column + 1 < boardSize)
        {
            PipeController rightPipe = board[row, column + 1].GetComponent<PipeController>();
            // check if the pipe to the right has already been traversed
            // and if it has an outlet on the left
            if (!rightPipe.isTraversed && rightPipe.GetOutlet(LEFT))
            {
                //pipes are inserted into the front of the frontier to create a first in last out list
                rightPipe.SetParent(pipe);
                frontier.Insert(0, rightPipe);
            }
        }

        // if this pipe has an outlet on the bottom, check the pipe to the bottom
        if (pipe.GetOutlet(DOWN) && row - 1 >= 0)
        {
            PipeController bottomPipe = board[row - 1, column].GetComponent<PipeController>();
            // check if the pipe to the bottom has already been traversed
            // and if it has an outlet on the top
            if (!bottomPipe.isTraversed && bottomPipe.GetOutlet(UP))
            {
                //pipes are inserted into the front of the frontier to create a first in last out list
                bottomPipe.SetParent(pipe);
                frontier.Insert(0, bottomPipe);
            }
        }

        // if this pipe has an outlet on the left, check the pipe to the left
        if (pipe.GetOutlet(LEFT) && column - 1 >= 0)
        {
            PipeController leftPipe = board[row, column - 1].GetComponent<PipeController>();
            // check if the pipe to the left has already been traversed
            // and if it has an outlet on the right
            if (!leftPipe.isTraversed && leftPipe.GetOutlet(RIGHT))
            {
                //pipes are inserted into the front of the frontier to create a first in last out list
                leftPipe.SetParent(pipe);
                frontier.Insert(0, leftPipe);
            }
        }

        return;
    }

    public bool TraverseTree(PipeController pipe)
    {
        PipeController endController = endPipe.GetComponent<PipeController>();
        // mark the pipe as traversed
        pipe.isTraversed = true;

        // take all instances of this pipe out of the frontier
        while (frontier.Contains(pipe))
        {
            frontier.Remove(pipe);
        }

        // find the adjacent, expandable pipes
        ExploreFrontier(pipe);

        // check if this pipe is next to the goal
        if (pipe.GetOutlet(LEFT) && pipe.coordinates[1] == 0 &&
            pipe.coordinates[0] == endController.coordinates[0])
        {
            completeButton.SetActive(true);
            endController.SetParent(pipe);
            StartCoroutine(PipeController.ChangeColor(endController));
            return true;
        }
        // check if there are pipes in the frontier
        else if (frontier.Count > 0)
        {
            // explore the next pipe in the frontier
            // recursively call TraverseTree() until you reach a dead end
            if (TraverseTree(frontier[0]))
            {
                foreach (GameObject node in board)
                {
                    node.GetComponent<PipeController>().GameOver();
                }
                return true;
            }
        }
        // set isTraversed to false so this pipe will
        // be explored the next time a pipe is rotated

        pipe.isTraversed = false;
        return false;
    }

    // overload for TraverseTree() which allows the pipes to call the function
    // without having a reference to the start pipe
    public bool TraverseTree()
    {
        return TraverseTree(startPipe.GetComponent<PipeController>());
    }

    public void RestartGame()
    {
        // destroy all of the pipes to clear the game
        foreach (GameObject pipe in board)
        {
            Destroy(pipe);
            completeButton.SetActive(false);
        }
        Destroy(startPipe);
        Destroy(endPipe);

        startGame();
    }

    public void startGame()
    {
        frontier = new List<PipeController>();
        
        // put the start at a random location on the right
        int randRow = Random.Range(0, boardSize);
        startPipe = Instantiate(pipes[pipes.Count - 1],
            new Vector3((boardSize)/2f * spacing, (randRow - boardSize / 2f) * spacing, offset) + transform.position,
            Quaternion.Euler(0, 0, -90), GetComponent<Transform>());
        PipeController startPipeController = startPipe.GetComponent<PipeController>();
        startPipeController.setTest(test);
        startPipeController.SetScale(cellSize);
        startPipeController.coordinates[0] = randRow;
        startPipeController.coordinates[1] = boardSize;
        startPipeController.setOutlets(new bool[] { false, false, false, true });

        // put the end at a random location on the left
        randRow = Random.Range(0, boardSize);
        endPipe = Instantiate(pipes[pipes.Count - 1],
            new Vector3(((-boardSize - 2)) / 2f * spacing, (randRow - boardSize / 2f) * spacing, offset) + transform.position,
            Quaternion.Euler(0, 0, 90), GetComponent<Transform>());
        PipeController endPipeController = endPipe.GetComponent<PipeController>();
        endPipeController.setTest(test);
        endPipeController.SetScale(cellSize);
        endPipeController.coordinates[0] = randRow;
        endPipeController.coordinates[1] = -1;
        endPipeController.setOutlets(new bool[] { false, true, false, false });
        
        // fill the board with random pipes
        GameObject pipe;
        for (int row = 0; row < boardSize; row++)
        {
            for (int column = 0; column < boardSize; column++)
            {
                Vector3 coordinates = new Vector3((column - boardSize / 2f) * spacing, (row - boardSize / 2f) * spacing, offset);
                pipe = Instantiate(pipes[Random.Range(0, pipes.Count - 1)],
                    coordinates + transform.position,
                    Quaternion.identity, GetComponent<Transform>());
                PipeController pipeController = pipe.GetComponent<PipeController>();
                pipeController.setTest(test);
                pipeController.SetScale(cellSize);
                pipeController.coordinates[0] = row;
                pipeController.coordinates[1] = column;
                pipeController.SetCamera(camera);
                board[row, column] = pipe;
            }
        }
    }
}
