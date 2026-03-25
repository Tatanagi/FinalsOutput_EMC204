using UnityEngine;

public class Player : MonoBehaviour
{
    private float speed = 10f;
    private float accele = 10f;
    [SerializeField] private float jumpForce = 50f;

    [Header("Camera Settings")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float cameraSmoothSpeed = 5f;

    private Vector3 offset;

    Rigidbody rb;
    Vector3 dir;

    bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (cameraTransform != null)
        {
            offset = cameraTransform.position - transform.position;
        }
    }

    void Update()
    {
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0;
        right.y = 0;

        forward.Normalize();
        right.Normalize();

        dir = forward * Input.GetAxis("Vertical") +
              right * Input.GetAxis("Horizontal");

        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            RotateCamera(-90f);
        }

        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            RotateCamera(90f);
        }

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    void LateUpdate()
    {
        HandleCamera();
    }

    private void FixedUpdate()
    {
        Moving();
    }

    void Moving()
    {
        Vector3 target = dir.normalized * speed;
        Vector3 velocity = target - rb.linearVelocity;
        velocity.y = 0;

        rb.AddForce(velocity * accele, ForceMode.Acceleration);

        if (dir.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                10f * Time.deltaTime
            );
        }
    }

    void RotateCamera(float angle)
    {
        offset = Quaternion.Euler(0, angle, 0) * offset;
    }

    void HandleCamera()
    {
        if (cameraTransform == null) return;

        Vector3 desiredPosition = transform.position + offset;

        cameraTransform.position = Vector3.Lerp(
            cameraTransform.position,
            desiredPosition,
            cameraSmoothSpeed * Time.deltaTime
        );

        cameraTransform.LookAt(transform);
    }

    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    void OnCollisionExit(Collision other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}