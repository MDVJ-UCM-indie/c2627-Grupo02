using System;
using Unity.VisualScripting;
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

    [SerializeField] private float velocity = 1.0f;

    [Header("Mode Selection")] [SerializeField]
    private MovementMode currentMode = MovementMode.ClickToMove_3D;

    [Header("Input Actions")] [SerializeField]
    private InputActionReference moveAction;

    [Header("LayerMasks")] [SerializeField]
    private LayerMask MascaraCapa;

    private RaycastHit hit;
    private Vector3 nextPosition;
    private Camera mainCamera;
    private CharacterController _controller;
    private SphereCollider _sphereCollider;
    private GameObject interactable;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _sphereCollider = GetComponent<SphereCollider>();
        mainCamera = Camera.main;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        nextPosition = transform.position;
    }

    void OnEnable()
    {
        moveAction.action.Enable();
        moveAction.action.performed += MoveClick;
    }

    private void OnDisable()
    {
        moveAction.action.performed -= MoveClick;
    }

    void MoveClick(InputAction.CallbackContext ctx)
    {
        Vector2 posicion = Mouse.current.position.ReadValue();
        Ray rayo = mainCamera.ScreenPointToRay(posicion);

        if (Physics.Raycast(rayo, out hit, 100, MascaraCapa))
        {
            //nose como obtener la mascara para hacer el print
            
            // hit.collider.gameObject.layer; da el numero de la capa para saber que hacer con ella
            // LayerMask.LayerToName(hit.collider.gameObject.layer); da el nombre de la capa
            if (LayerMask.LayerToName(hit.collider.gameObject.layer) == "Interactuable")
            {
                interactable = hit.collider.gameObject;
                print("Interactuable");
                // hit.collider.gameObject.transform.position += 1;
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
                // case MovementMode.WASD_NOT_IMPLEMENTED:
                //     return;
                //     break;
            }
        }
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

        // if (interactable)
        // {
        //     // OnTriggerEnter
        // }
    }

    private void OnTriggerEnter(Collider other)
    {
        // print(other.gameObject.name);
        Interactable colision = other.GetComponent<Interactable>(); 
        if (colision)
        {
            colision.Interact();
        }
    }
}