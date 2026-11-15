using System;
using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerController : MonoBehaviour
{

    [SerializeField] private float speed;
    [SerializeField] private InputActionReference moveActionReference;
    private Rigidbody rigidbody;
    private Vector3 movementDirection;
  

   void Start()
    {
        rigidbody = GetComponent<Rigidbody>();
    }

  
    private void OnEnable()
    {
        moveActionReference.action.Enable();
    }

    private void OnDisable()
    {
        moveActionReference.action.Disable();
    }
    void Update()
    {
        HandleInput();
    }

    private void FixedUpdate()
    {
        HandleMovement();
    }
    private void HandleInput()
    {
        Vector2 movementInput = moveActionReference.action.ReadValue<Vector2>();
        Vector3 cameraForward = Camera.main.transform.forward;
        cameraForward.y = 0;
        Vector3 forwardPush = cameraForward * movementInput.y;
        Vector3 cameraRight = Camera.main.transform.right;
        cameraRight.y = 0;
        Vector3 rightPush = cameraRight * movementInput.x;
        movementDirection = forwardPush + rightPush;
    }

    private void HandleMovement()
    {
        Vector3 targetVelocity = movementDirection * speed;
        rigidbody.linearVelocity = new Vector3(targetVelocity.x, rigidbody.linearVelocity.y, targetVelocity.z);
    }
}

