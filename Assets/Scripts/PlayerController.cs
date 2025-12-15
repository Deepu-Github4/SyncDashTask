using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public static PlayerController instance;

    [Header("Jump Settings")]
    public float jumpForce = 7.5f;          
    public float fallMultiplier = 2.5f;     
    public float lowJumpMultiplier = 2f;   

    private Rigidbody rb;
    public bool gameStart = false;

    public static System.Action<bool> OnPlayerJump;

    void Start()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);

        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (!gameStart) return;

        if (IsJumpInput() && IsGrounded())
        {
            Jump();
            OnPlayerJump?.Invoke(true);
        }
    }

    void FixedUpdate()
    {
        // Faster fall = snappier jump
        if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity += Vector3.up * Physics.gravity.y * (fallMultiplier - 1) * Time.fixedDeltaTime;
        }
        // Shorter jump when tap is released
        else if (rb.linearVelocity.y > 0 && !IsJumpHeld())
        {
            rb.linearVelocity += Vector3.up * Physics.gravity.y * (lowJumpMultiplier - 1) * Time.fixedDeltaTime;
        }
    }

    void Jump()
    {
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z); // reset Y
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    bool IsJumpInput()
    {
        return Input.GetMouseButtonDown(0)
            || Input.GetKeyDown(KeyCode.Space)
            || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began);
    }

    bool IsJumpHeld()
    {
        return Input.GetMouseButton(0) || Input.GetKey(KeyCode.Space);
    }

    bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 1.1f);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            MenuScript.instance.GameOver();
        }
    }
}
