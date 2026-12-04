using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class InteractionHandler : MonoBehaviour
{
    public GameObject player;
    public UnityEvent OnHit, OnCancel; 
    public bool RequirePlayerInput = false;

    private InputAction _interactionAction;
    private BoxCollider _collider;
    private Camera _camera;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private RaycastHit _raycastHit;

    void Awake()
    {
        _interactionAction = GameObject.Find("Player").GetComponent<PlayerInput>().actions.FindAction("Interact");
    }
    
    void Start()
    {
        _collider = GetComponent<BoxCollider>();
        _camera = player.GetComponent<PlayerInput>().camera;
    }

    // Update is called once per frame
    void Update()
    {
        Ray ray = _camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if(Physics.Raycast(ray,out _raycastHit, 5.0f))
        {
            Debug.DrawLine(ray.origin, _raycastHit.point, Color.green, 5f);
            // Debug.Log("GameObject is: " + hit.collider.tag);
            if (_raycastHit.collider.Equals(_collider))
            {
                if (_interactionAction.WasPressedThisFrame() || !RequirePlayerInput)
                {
                    OnHit.Invoke();   
                } else if (RequirePlayerInput && _interactionAction.WasReleasedThisFrame())
                {
                    OnCancel.Invoke();
                }
            }
            else
            {
                OnCancel.Invoke();
            }
        } else
        {
            OnCancel.Invoke();
        }
    }

    public bool IsCurrentLookingAt()
    {
        return _raycastHit.collider.Equals(_collider);
    }
    
    
    
    
}
