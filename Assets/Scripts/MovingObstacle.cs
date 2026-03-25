using UnityEngine;

public class MovingObstacle : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 5f;
    public float moveDistance = 10f;

    private Vector3 startPosition;
    private bool movingRight = true;

    [Header("Push Settings")]
    public float pushForce = 10f;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        float direction = movingRight ? 1f : -1f;

        transform.Translate(Vector3.right * direction * speed * Time.deltaTime);

        if (Vector3.Distance(startPosition, transform.position) >= moveDistance)
        {
            movingRight = !movingRight;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody playerRb = collision.gameObject.GetComponent<Rigidbody>();
            if (playerRb != null)
            {
                Vector3 pushDir = (collision.transform.position - transform.position).normalized;
                pushDir.y = 0;
                playerRb.AddForce(pushDir * pushForce, ForceMode.Impulse);
            }
        }
    }
}