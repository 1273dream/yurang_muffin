using UnityEngine;

public class SidePlayerMovement : MonoBehaviour
{
    public float speed = 4f;
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float x = 0f;

        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
            x = -1f;

        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
            x = 1f;

        Vector3 velocity = rb.linearVelocity;
        velocity.x = x * speed;
        rb.linearVelocity = velocity;
    }
}