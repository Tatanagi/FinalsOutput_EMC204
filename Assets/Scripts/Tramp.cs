using UnityEngine;

public class Tramp : MonoBehaviour
{
    [SerializeField] float force = 50f;
    private Rigidbody rb;

    void Update()
    {
        rb = GetComponent<Rigidbody>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            rb.AddForce(Vector3.up * force, ForceMode.Impulse);
        }
    }
}
