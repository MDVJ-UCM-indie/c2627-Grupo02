using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class ClickMovement : MonoBehaviour
{
    public enum MovementMode
    {
        ClickToMove_3D,
        ClickToMove_2D,
        // WASD_NOT_IMPLEMENTED
        // commit prueba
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

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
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
    }
}