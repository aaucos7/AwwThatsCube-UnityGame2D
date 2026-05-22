using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // This is a reference to the Rigidbody component called "rb"
    public Rigidbody rb;
    // 2000f = "f" turns 2000 from (default) double type -> float (double is not automatically cast to float)
    // 2000 is just a default value arranged by coders. U can adjust to any values later in inspector 
    public float forwardForce = 2000f;
    public float sidewaysForce = 500f;

    // Update is called once per frame
    // Updated -> FixedUpdate = for calculating physics
    void FixedUpdate()
    {
        // Add a forward force
        rb.AddForce(0, 0, forwardForce * Time.deltaTime); // Add a force of 2000 on the z-axis
        // Set up Game Key for users
        // GetKey = Keep running continuously while holding the key.
        if (Input.GetKey("d"))
        {
            rb.AddForce(sidewaysForce * Time.deltaTime, 0, 0, ForceMode.VelocityChange);
        }

        if (Input.GetKey("a"))
        {
            rb.AddForce(-sidewaysForce * Time.deltaTime, 0, 0, ForceMode.VelocityChange);
        }

        if (rb.position.y < -1f)
        {
             FindObjectOfType<GameManager>().EndGame();
        }
    }

}

