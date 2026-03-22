using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Scripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

[RequireComponent(typeof(CharacterController))]
public class ThirdPersonController : MonoBehaviour
{
    [Header("Movement")] [SerializeField] private float movementSpeed;
    [SerializeField] private float movementSmoothFactor = 0.3f;
    [SerializeField] private float crouchSpeedModif = 0.5f;

    [Header("Camera")] 
    [SerializeField] private float rotationVelocity;
    [SerializeField] private float rotationSmoothFactor = 3;

    [Header("Ground Detection")]
    [SerializeField] private Transform feet;
    [SerializeField] private float detectionRadius;
    [SerializeField] private LayerMask whatIsGround;
    
    private CharacterController controller;

    private Animator anim;

    private Vector2 inputVector;
    private Vector3 horizontalMovement;
    private Vector3 verticalMovement;
    private Vector3 totalMovement;

    private Camera cam;
    private PlayerInput input;

    private float currentSpeed;
    private float targetSpeed;
    private float speedVelocity;

    private bool isGrounded;
    private bool isCrouched = false;
    public bool canMove = true;
    public bool canRotate = true;
    private float originalMovementSpeed;
    private float initialHeight;
    [SerializeField] private float gravityScale;
    private Vector3 initialControllerCenter;
    
    [Header("Interaction")]
    [SerializeField] private Transform interactionPoint;
    [SerializeField] private float interactionRadius;


    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        cam = Camera.main;

        anim = GetComponentInChildren<Animator>();
        input = GetComponent<PlayerInput>();

        Cursor.lockState = CursorLockMode.Locked;
    }

    private void OnEnable()
    {
        input.actions["Crouch"].started += CrouchStarted;
        input.actions["Moving"].performed += UpdateMovement; //mantiene el valor del vector
        input.actions["Moving"].canceled += UpdateMovement;
        input.actions["Interact"].started += Interact;
    }


    private void OnDisable()
    {
        input.actions["Crouch"].started -= CrouchStarted;
        input.actions["Moving"].performed -= UpdateMovement;
        input.actions["Moving"].canceled -= UpdateMovement;
        input.actions["Interact"].started -= Interact;
    }
    private void Interact(InputAction.CallbackContext obj)
    {
        Debug.Log("Im interacting");

        Collider[] collisions = Physics.OverlapSphere(interactionPoint.position, interactionRadius);
        foreach (var collider in collisions) //recorro el array
        {
            if (collider != null && collider.TryGetComponent<IInteractuable>(out IInteractuable col))
            {
                col.Interact();
            }
        }
        InteractAnimation();
    }

    private void UpdateMovement(InputAction.CallbackContext obj)
    {
        inputVector = obj.ReadValue<Vector2>();
    }
    
    private void CrouchStarted(InputAction.CallbackContext obj)
    {
        if (!isCrouched)
        {
            Crouch();
        }
        else
        {
            UnCrouch();
        }
    }
    private void UnCrouch()
    {
        anim.SetTrigger("StandUp");
        originalMovementSpeed = movementSpeed;
        float clipTime = anim.GetCurrentAnimatorClipInfo(0).Length;

        controller.height = initialHeight;
        controller.center = initialControllerCenter;
        
        isCrouched = false;
        Debug.Log("Me levanto");
    }
    private void Crouch()
    {
        //se reduzca el collider -- para no ser detectado
        anim.SetTrigger("Crouch");
        originalMovementSpeed = movementSpeed;

        initialHeight = controller.height;
        initialControllerCenter = controller.center;
        controller.height = (controller.height - controller.height*0.5f);
        controller.center = new Vector3(0, 0.38f, 0);
        
        float clipTime = anim.GetCurrentAnimatorClipInfo(0).Length;
        Debug.Log(clipTime);
        
        isCrouched = true;
        Debug.Log("Me agacho");
    }

    private IEnumerator WaitAnimation(float clipTime)
    {
        canMove = false;
        yield return new WaitForSeconds(clipTime - (0.25f * clipTime)); //espero a la animacion
        canMove = true;
    }

    private void Update()
    {
        MoveAndRotate();
        GroundCheck(); 
        ApplyGravity();
    }

    private void InteractAnimation()
    {
        if (isCrouched) {UnCrouch();}
        float clipTime = anim.GetCurrentAnimatorClipInfo(0).Length;
        
        anim.SetTrigger("Interact");
        StartCoroutine(WaitAnimation(clipTime));
    }
    private void ApplyGravity()
    {
        if (isGrounded && verticalMovement.y < 0) //si esta en el suelo y vas en bajada -- asegurarme de que tocamos bien el suelo
        {
            verticalMovement.y = -2f; 
        }
        else
        {
            verticalMovement.y += gravityScale * Time.deltaTime; //cuando estoy en el aire se me aplica la gravedad
        }
    }
    private void GroundCheck()
    {
        if (Physics.CheckSphere(feet.position, detectionRadius, whatIsGround)) //crea un radio para mirar si estas tocando suelo
        {
            isGrounded = true;
        }
        else
        {
            isGrounded = false;
        }
    }
    private void MoveAndRotate()
    {
        targetSpeed = movementSpeed * inputVector.magnitude;
        currentSpeed = Mathf.SmoothDamp(currentSpeed, targetSpeed, ref speedVelocity, movementSmoothFactor);

        if (inputVector.sqrMagnitude > 0)
        {
            float angleToRotate =
                Mathf.Atan2(inputVector.x, inputVector.y) * Mathf.Rad2Deg + cam.transform.eulerAngles.y;
            horizontalMovement = (Quaternion.Euler(0, angleToRotate, 0) * Vector3.forward) * movementSpeed;

            float smoothAngle = Mathf.SmoothDampAngle(transform.eulerAngles.y, angleToRotate, ref rotationVelocity,
                rotationSmoothFactor);
            
            transform.rotation = Quaternion.Euler(0, smoothAngle, 0);
        }
        else
        {
            horizontalMovement = Vector3.zero;
        }
        

        if (isCrouched)
        {
            anim.SetFloat("CrouchedBlend", currentSpeed/movementSpeed);
            totalMovement = (horizontalMovement + verticalMovement) *crouchSpeedModif;
        }
        else
        {
            anim.SetFloat("Blend", currentSpeed/movementSpeed);
            totalMovement = horizontalMovement + verticalMovement;
        }

        if (canMove)
        {
            controller.Move(totalMovement * Time.deltaTime);
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.DrawSphere(feet.position, detectionRadius);
        Gizmos.DrawSphere(interactionPoint.position, interactionRadius);
    }
}
