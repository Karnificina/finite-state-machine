using UnityEngine;

public class CharacterFSM : MonoBehaviour
{
    private enum PlayerState { Idle, Walk, Jump }
    private PlayerState currentState = PlayerState.Idle;

    public float speed = 5f;
    public float jumpForce = 7f;

    private Rigidbody rb;
    private Animator animator; 

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>(); 
    }

    void Update()
    {
        HandleState();
    }

    void HandleState()
    {
        switch (currentState)
        {
            case PlayerState.Idle:
                IdleState();
                break;
            case PlayerState.Walk:
                WalkState();
                break;
            case PlayerState.Jump:
                JumpState();
                break;
        }
    }

    // ---------------- ESTADOS ---------------- //
    void IdleState()
    {
        animator.SetBool("isWalking", false);

        if (Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Vertical") != 0)
        {
            ChangeState(PlayerState.Walk);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            ChangeState(PlayerState.Jump);
        }
    }

    void WalkState()
    {
        animator.SetBool("isWalking", true);

        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");
        Vector3 move = new Vector3(moveX, 0, moveZ) * speed;
        rb.linearVelocity = new Vector3(move.x, rb.linearVelocity.y, move.z);

        if (moveX == 0 && moveZ == 0)
        {
            ChangeState(PlayerState.Idle);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            ChangeState(PlayerState.Jump);
        }
    }

    void JumpState()
    {
        animator.SetTrigger("Jump");

        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

        if (rb.linearVelocity.y <= 0 && IsGrounded())
        {
            ChangeState(PlayerState.Idle);
        }
    }

    // ---------------- SUPORTE ---------------- //
    void ChangeState(PlayerState newState)
    {
        currentState = newState;
        Debug.Log("Mudou para o estado: " + currentState);
    }

    bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 1.1f);
    }
}
