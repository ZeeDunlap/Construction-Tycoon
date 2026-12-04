using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class HighlightOnHover : MonoBehaviour
{
    public Material highlightShader;
    
    private Camera _camera;
    private GameManager _gameManager;
    private MeshRenderer _meshRenderer;


    private void Awake()
    {
        _camera = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
        _gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        _meshRenderer = GetComponent<MeshRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (_gameManager.GetQuestManager().HasFinishedQuest("01_Build_Foundation")) return;
        Ray ray = _camera.ScreenPointToRay(Mouse.current.position.ReadValue());
        if (Physics.Raycast(ray.origin, ray.direction * 100f,  out var hit, 50.0f))
        {
            Debug.DrawRay(ray.origin, ray.direction * 100f, Color.blue, 2f, false);
            /*if (hit.collider.gameObject == gameObject)
            {
                //TODO display [Press E]
                _meshRenderer.materials[1] = highlightShader;
            } else
            {
                _meshRenderer.materials[1] = null;
            }*/
        }
    }
}
