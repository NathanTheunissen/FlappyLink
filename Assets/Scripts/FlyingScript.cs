using Unity.VisualScripting;
using UnityEngine;

public class FlyingScript : MonoBehaviour
{
    public float MaximumVerticalSpeed = 2f;

    private Rigidbody2D rbPlayer;
    private Rigidbody2D rb;
    void Start()
    {
        rbPlayer = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {

        if (Input.GetKey(KeyCode.Space))
        {
            rbPlayer.linearVelocityY = 2.0f;
        }
        if (rb.linearVelocityY > MaximumVerticalSpeed)
        {
            rb.linearVelocityY = MaximumVerticalSpeed;
        }
    }
}
