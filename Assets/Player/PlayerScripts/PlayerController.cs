using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.ProBuilder;

public class PlayerController : MonoBehaviour
{

    [Header("Movement Settings")]
    [SerializeField] private float speed = 16f;
    [SerializeField] private float jumpForce = 8f;
    [SerializeField] private float gravity = 22f;
    [SerializeField] private float initialFallVelocity = -2f;
    [SerializeField] private float addCap = 2f;
    [SerializeField] private bool allowRamping = true;

    [Header("Ground Settings")]
    [SerializeField] private float groundAccel = 6f;
    [SerializeField] private float maxGroundSpeed = 5f;
    [SerializeField] private float groundFriction = 4f;

    [Header("Air Settings")]
    [SerializeField] private float airAccel = 10f;
    [SerializeField] private float maxAirSpeed = 4f;

    [Header("References")]
    [SerializeField] private Transform camTransform;
    [SerializeField] private CharacterController characterController;
    [SerializeField] private Collider playerCollider;

    [Header("Input")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private InputActionReference sprintAction;

    [Header("Other")]
    [SerializeField] private TextMeshProUGUI textMeshProUGUI;
    [SerializeField] private LayerMask groundLayer;

    //Velocity Variables
    private Vector2 moveInput;
    public Vector3 currentVelocity;
    private Vector3 secondVelocity;
    private Vector3 addVelocity;
    private Vector3 finalVelocity;
    private float verticalVelocity;

    //Ground Logic
    private Vector3 groundNormal;
    private Vector3 groundProject;
    private bool wasGrounded;
    private bool isGrounded;
    private bool onSlope;

    //Other
    private float skinWidth = 0.015f;


    void OnEnable()
    {
        moveAction.action.performed += StoreMovementInput;
        moveAction.action.canceled += StoreMovementInput;

        jumpAction.action.performed += JumpInput;

    }
    void OnDisable()
    {
        moveAction.action.performed -= StoreMovementInput;
        moveAction.action.canceled -= StoreMovementInput;

        jumpAction.action.performed -= JumpInput;
    }

    void Awake()
    {
        skinWidth = characterController.skinWidth;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        //CheckGround();
        isGrounded = characterController.isGrounded;

        HandleGravity();
        HandleMovement();
    }

    void FixedUpdate()
    {
        //textMeshProUGUI.text = Mathf.RoundToInt(characterController.velocity.magnitude).ToString();
        textMeshProUGUI.text = ($"{Mathf.RoundToInt(verticalVelocity)}, {Mathf.RoundToInt(new Vector3(characterController.velocity.x, 0f, characterController.velocity.z).magnitude)}");
    }

    void StoreMovementInput(InputAction.CallbackContext context)
    {
        //Raw move input
        moveInput = context.ReadValue<Vector2>();
    }

    void JumpInput(InputAction.CallbackContext context)
    {
        //Jump check
        if (isGrounded)
        {
            verticalVelocity = jumpForce;
        }
    }

    void HandleGravity()
    {
        //Constantly pull the player continously when falling without jumping
        if (isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = initialFallVelocity;
        }
        else
        {
            //when not grounded, (Jumping) pull the player down
            verticalVelocity -= gravity * 1.05f * Time.deltaTime;
        }
    }

    void HandleMovement()
    {
        //Get direction Vector/Arrow, Clamp it under 1 to prevent faster strafing, and then apply speed
        Vector3 directionUnclamped = Quaternion.Euler(0f, camTransform.eulerAngles.y, 0f) * new Vector3(moveInput.x, 0, moveInput.y);
        Vector3 direction = directionUnclamped.normalized; // makes it 1

        

        //instead of slowly moving towards targetvelocity automatically, you add speed instead until you reach that.
        if (isGrounded)
        {
            currentVelocity = GroundAccelerate(direction, currentVelocity);
            secondVelocity = GroundAccelerate(direction, secondVelocity);

        }
        else
        {
            currentVelocity = AirAccelerate(direction, currentVelocity);
            secondVelocity = AirAccelerate(direction, secondVelocity);

        }

        //Rampping
        Rampping();

        //Collisions
        CollisionResponse();

        //Make Final Velocity
        finalVelocity = currentVelocity;
        finalVelocity.y = verticalVelocity;

        //Apply Velocity
        characterController.Move((finalVelocity) * Time.deltaTime);

        wasGrounded = isGrounded;



        //Debugging
        Debug.DrawRay(transform.position, currentVelocity, Color.pink);
        //Debug.DrawRay(transform.position, finalMove, Color.blue);
        //Debug.DrawRay(transform.position, transform.forward * 10f, Color.yellow);

        //Debug.Log($"{wasGrounded}, {isGrounded}, {onSlope}");
        //Debug.Log($"{currentVelocity}, {addVelocity}, {finalMove}");
        //Debug.Log($"{currentVelocity}, {secondVelocity}, {addVelocity}");
    }

    private void Rampping()
    {
        float currentSpeed = currentVelocity.magnitude;

        RaycastHit hit;
        if (Physics.Raycast(transform.position, Vector3.down, out hit))
        {

            groundNormal = hit.normal;
            groundProject = Vector3.ProjectOnPlane(currentVelocity, groundNormal).normalized * currentSpeed;
            currentVelocity = groundProject;

            float angle = Vector3.Angle(Vector3.up, groundNormal);

            //checks if we are not only just leaving the ground, but also just leaving a slope
            if (allowRamping && wasGrounded && !isGrounded && angle > 1f)
            {
                if (currentVelocity.y <= 0) verticalVelocity = currentVelocity.y;
                if (currentVelocity.y > 0) verticalVelocity = currentVelocity.y + jumpForce;
                //Debug.Log("slopejump");
            }
            
        }

        Debug.DrawRay(transform.position, groundProject, Color.azure);

    }

    private void CollisionResponse()
    {
        //Collision Response
        Vector3 normalVelocity = secondVelocity;
        Vector3 residualVelocity = currentVelocity - secondVelocity;

        Vector3 frameMove = normalVelocity * Time.deltaTime;
        float distance = frameMove.magnitude + skinWidth;

        RaycastHit hit;

        //cast to the direction moving
        if (Physics.SphereCast(transform.position, playerCollider.bounds.extents.x, normalVelocity.normalized, out hit, distance))
        {

            Vector3 leftoverVelocity = normalVelocity.normalized * (hit.distance - skinWidth); //distance to wall in velocity
            Vector3 cutVelocity = normalVelocity - leftoverVelocity;
            Vector3 projectedVelocity = Vector3.ProjectOnPlane(cutVelocity, hit.normal);

            normalVelocity = (leftoverVelocity + projectedVelocity);

            residualVelocity = Vector3.Reflect(addVelocity, hit.normal);
            if (residualVelocity != Vector3.zero)
            {
                normalVelocity = Vector3.Reflect(normalVelocity, hit.normal);
            }


            //Debug.DrawRay(transform.position, hit.point, Color.white);
            //Debug.Log($"fm: {frameMove}, lv: {leftoverVelocity}, cv: {cutVelocity}, pj: {projectedVelocity}, Cv: {currentVelocity}");
            //Debug.Log("hit");
            //Debug.Log(hit.collider);

            Debug.DrawRay(transform.position, normalVelocity, Color.orange);
            Debug.DrawRay(transform.position, residualVelocity, Color.purple);
            secondVelocity = normalVelocity;
            currentVelocity = normalVelocity + residualVelocity;
            addVelocity = residualVelocity;
        }

    }



    Vector3 AirAccelerate(Vector3 direction, Vector3 currentVelocity)
        {
            float wishSpeed = direction.magnitude * speed;
            maxAirSpeed = wishSpeed;
            if (wishSpeed > addCap) wishSpeed = addCap;

            float currentSpeed = Vector3.Dot(currentVelocity, direction); //direction = wishV
            float addSpeed = wishSpeed - currentSpeed; //returns how much speed is left allowed, also wont add if result is negative
            if (addSpeed > 0f) //if there is still room to add speed
            {
                float accel = maxAirSpeed * airAccel * Time.deltaTime;
                if (accel > addSpeed) accel = addSpeed;
                accel = Mathf.Min(addSpeed, accel); //apply the smaller change if any
                currentVelocity += direction * accel; //add to velocity
        }
            //Debug.Log("air");
            return currentVelocity;


            //Debug.Log($"CurrentVelocity: {currentSpeed}, {currentVelocity}, {finalMove}");
        }



    Vector3 GroundAccelerate(Vector3 direction, Vector3 currentVelocity)
    {

        float wishSpeed = direction.magnitude * speed;
        maxGroundSpeed = wishSpeed;
        if (wishSpeed > addCap) wishSpeed = addCap;

        float currentSpeed = Vector3.Dot(currentVelocity, direction); //direction = wishV
        float addSpeed = maxGroundSpeed - currentSpeed; //returns how much speed is left allowed, also wont add if result is negative
        if (addSpeed > 0f) //if there is still room to add speed
        {
            float accel = maxGroundSpeed * groundAccel * Time.deltaTime;
            if (accel > addSpeed) accel = addSpeed;
            accel = Mathf.Min(addSpeed, accel); //apply the smaller change if any
            currentVelocity += direction * accel; //add to velocity
        }

        Vector3 friction = currentVelocity * groundFriction * Time.deltaTime;
        currentVelocity -= friction;

        //Debug.Log("ground");
        return currentVelocity;



        //Debug.Log($"CurrentVelocity: {currentSpeed}, {currentVelocity}, {finalMove}");
    }



    public void AddImpulse(Vector3 direction, float force)
    {
        addVelocity = direction * force;
        currentVelocity += new Vector3(addVelocity.x, 0f, addVelocity.z);
        if (!isGrounded) verticalVelocity += addVelocity.y;



        //Debug.Log(addVelocity);
    }

    public void AddImpulse3(Vector3 direction, float force)
    {
        Vector3 addVelocity = (direction * force);
        currentVelocity += new Vector3(addVelocity.x, 0f, addVelocity.z);
        if (!isGrounded) verticalVelocity += addVelocity.y;



        //Debug.Log(addVelocity);
    }

    /*
     *     private void GroundCheck()
    {
        float distance = playerCollider.bounds.extents.y;

        RaycastHit hit;
        isGrounded = Physics.SphereCast(playerCollider.bounds.center, playerCollider.bounds.extents.x, Vector3.down, out hit, distance, groundLayer);

        groundNormal = hit.normal;
        float angle = Vector3.Angle(Vector3.up, groundNormal);

        if (isGrounded)
        {
            isGrounded = angle < 50f;
            onSlope = angle > 0f && isGrounded;
        }
        else
        {
            onSlope = false;
            groundNormal = Vector3.up;
        }


        private void CheckGround()
    {
        RaycastHit hit;
        isGrounded = Physics.SphereCast(transform.position, playerCollider.bounds.extents.y, Vector3.down, out hit, 0.2f);
        float angle = Vector3.Angle(Vector3.up, hit.normal);

        if (isGrounded)
        {
            //check if we are on a slope and or ground
            isGrounded = angle < 60f;
            onSlope = angle > 0f;
        }

        //if not on slope, make the ground vector up mimicing the normal of a flat surface
        onSlope = false;
        groundNormal = Vector3.up;
    }

    }*/
}
