using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed = 7f;

    public float jumpForce = 7f;

    private Rigidbody2D rb;

    public Transform groundCheck;

    public LayerMask groundLayer;

    private bool isGrounded;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        float move = Input.GetAxisRaw("Horizontal");

        transform.position += Vector3.right * move * speed * Time.deltaTime;

        // Nếu đi sang phải thì nhìn sang phải
        if (move > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }

        // Nếu đi sang trái thì nhìn sang trái
        if (move < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }

        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            0.2f,
            groundLayer
        );

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            // Giữ vận tốc ngang hiện tại
            // và thay đổi vận tốc theo trục Y để nhảy
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }
}
