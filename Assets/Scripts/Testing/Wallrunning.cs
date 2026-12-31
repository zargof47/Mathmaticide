using UnityEngine;

public class Wallrunning : MonoBehaviour
{
    public LayerMask whatIsWall;
    public LayerMask whatIsGround;
    public float wallRunForce;
    public float maxWallRunTime;
    private float wallRunTimer;

    public float wallCheckDistance;
    public float minJumpHeight;
    private RaycastHit leftWallHit;
    private RaycastHit rightWallHit;
    public bool wallLeft;
    public bool wallRight;

    private float horizontalInput;
    private float verticalInput;

    public Transform orientation;
    public PlayerController playerController;
    
    void Update()
    {
        CheckForWall();
        StateMachine();
    }
    private void CheckForWall()
    {
        wallRight = Physics.Raycast(transform.position, orientation.right, out rightWallHit, wallCheckDistance, whatIsWall);
        wallLeft = Physics.Raycast(transform.position, -orientation.right, out leftWallHit, wallCheckDistance, whatIsWall);

    }

    private bool AboveGround()
    {
        return !Physics.Raycast(transform.position, Vector3.down, minJumpHeight, whatIsGround);
    }

    private void StateMachine()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");


        if ((wallLeft ||  wallRight) && verticalInput > 0 && AboveGround())
        {
            wallRunningMovement();
        }
    }

    private void wallRunningMovement()
    {
        Vector3 wallNormal = wallRight ? rightWallHit.normal : leftWallHit.normal;  //if on right, use right hit normal

        Vector3 wallForward = Vector3.Cross(wallNormal, transform.up);

        playerController.AddImpulse3(wallForward, wallRunForce);

        //Debug.Log("wallrun");

    }
}
