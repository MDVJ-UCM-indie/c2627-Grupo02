using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(SphereCollider))]
public class ClickMovement : MonoBehaviour
{
    public enum MovementMode
    {
        ClickToMove_3D,
        ClickToMove_2D,
        // WASD_NOT_IMPLEMENTED
    }

    [SerializeField] private float walkSpeed = 1.0f;
    [SerializeField] private float runSpeed = 2.0f;
    private float velocity;

    [Header("Mode Selection")] [SerializeField]
    private MovementMode currentMode = MovementMode.ClickToMove_3D;

    [Header("Input Actions")] 
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference runAction;

    [Header("LayerMasks")] [SerializeField]
    private LayerMask MascaraCapa;

    private RaycastHit hit;
    private Vector3 nextPosition;    
    private Camera mainCamera;
    private CharacterController _controller;
    private GameObject interactable;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
        mainCamera = Camera.main;
        velocity = walkSpeed;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        nextPosition = transform.position;
    }

    void OnEnable()
    {
        moveAction.action.Enable();
        moveAction.action.performed += LeftClick;
        
        runAction.action.Enable();
        runAction.action.performed += RightClick;
    }

    private void OnDisable()
    {
        moveAction.action.performed -= LeftClick;
        
        runAction.action.performed -= RightClick;
    }

    void MoveTo()
    {
        Vector2 posicion = Mouse.current.position.ReadValue();
        Ray rayo = mainCamera.ScreenPointToRay(posicion);

        if (Physics.Raycast(rayo, out hit, 100, MascaraCapa))
        {
            if (LayerMask.LayerToName(hit.collider.gameObject.layer) == "Interactuable")
            {
                interactable = hit.collider.gameObject;
                print("going towards "+interactable.name);
            }
            else
            {
                interactable = null;
            }

            switch (currentMode)
            {
                case MovementMode.ClickToMove_3D:
                    nextPosition.x = hit.point.x;
                    nextPosition.z = hit.point.z;
                    break;
                case MovementMode.ClickToMove_2D:
                    nextPosition.x = hit.point.x;
                    break;
            }
        }
    }
    

    void LeftClick(InputAction.CallbackContext ctx)
    {
        if (GameManager.PersistentGameManager.blockInteraction) return;
        velocity = walkSpeed;
        MoveTo();
    }

    void RightClick(InputAction.CallbackContext ctx)
    {
        if (GameManager.PersistentGameManager.blockInteraction) return;
        velocity = runSpeed;
        MoveTo();
    }
    
    // Update is called once per frame
    void Update()
    {
        //Movimiento continuo
        Vector2 v = new Vector2(nextPosition.x - transform.position.x, nextPosition.z - transform.position.z);
        if (v.magnitude > 0.1f)
        {
            Vector3 moveTowards = Vector3.MoveTowards(transform.position, nextPosition, velocity * Time.deltaTime);
            _controller.Move(moveTowards - transform.position);
        }
    }
    
    private void OnTriggerStay(Collider other)
    {
        if (interactable != null)
        {
            Interactable colision = other.GetComponentInParent<Interactable>();
            if (colision!=null && interactable == other.gameObject)
            {
            Debug.Log("met " + colision.gameObject.name);
                colision.Interact();
                interactable = null;
                
            }
        }
    }

    public void Teleport(Vector3 destination)
    {
        _controller.enabled = false;
        transform.position = destination;
        nextPosition = destination;
        _controller.enabled = true;
    }
}