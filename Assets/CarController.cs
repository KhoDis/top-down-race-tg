using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarController : MonoBehaviour
{
    [Header("CarSettings")]
    public float driftFactor = 0.95f;
    public float accelerationFactor = 30f;
    public float turnFactor = 3f;
    public float maxSpeed = 20f;

    float accelerationInput = 0f;
    float steeringInput = 0f;

    float rotationAngle = 0f;

    float velocityVsUp = 0f;

    Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void FixedUpdate()
    {
        ApplyEngineForce();
        ApplySteering();
        KillOrthogonalVelocity();
    }

    void ApplyEngineForce()
    {
        velocityVsUp = Vector2.Dot(rb.velocity, transform.up);
        if (velocityVsUp > maxSpeed && accelerationInput > 0) {
            return;
        }

        if (velocityVsUp < -maxSpeed * 0.5f && accelerationInput < 0) {
            return;
        }

        if (rb.velocity.sqrMagnitude > maxSpeed * maxSpeed) {
            rb.velocity = rb.velocity.normalized * maxSpeed;
        }

        if (velocityVsUp > 0) {
            rb.drag = 3.0f;
        } else {
            rb.drag = 0f;
        }

        if (accelerationInput == 0) {
            rb.drag = Mathf.Lerp(rb.drag, 3.0f, Time.fixedDeltaTime * 3);
        } else {
            rb.drag = 0f;
        }
        Vector2 force = transform.up * accelerationInput * accelerationFactor;
        rb.AddForce(force, ForceMode2D.Force);
    }

    void ApplySteering()
    {
        float minSpeedBeforeTurning = rb.velocity.magnitude / 8;
        minSpeedBeforeTurning = Mathf.Clamp01(minSpeedBeforeTurning);
        rotationAngle -= steeringInput * turnFactor * minSpeedBeforeTurning;
        rb.MoveRotation(rotationAngle);
    }

    void KillOrthogonalVelocity()
    {
        Vector2 forwardVelocity = transform.up * Vector2.Dot(rb.velocity, transform.up);
        Vector2 rightVelocity = transform.right * Vector2.Dot(rb.velocity, transform.right);
        rb.velocity = forwardVelocity + rightVelocity * driftFactor;
    }

    public void SetInputVector(Vector2 inputVector)
    {
        accelerationInput = inputVector.y;
        steeringInput = inputVector.x;
    }
}
