using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f; // forward speed
    public float turnSpeed = 5f; // sideways speed
    public float jumpForce = 7f; // jump strength
    public float fallLimitY = -2f; // Y koordinata chegarasi

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Move forward automatically
        transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);

        // Move left/right
        float horizontal = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.right * horizontal * turnSpeed * Time.deltaTime);

        // Jump
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z); // reset Y velocity
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }

        // Check if player fell off the ground
        if (transform.position.y < fallLimitY)
        {
            GameOver();
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Obstacle")
        {
            GameOver();
        }
    }

    void GameOver()
    {
        moveSpeed = 0;
        turnSpeed = 0;
        FindObjectOfType<ScoreManager>().GameOver();
        Time.timeScale = 0f; // pause game
    }
}
