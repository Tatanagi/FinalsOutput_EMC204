using UnityEngine;

public class SpringJoint : MonoBehaviour
{
    [SerializeField] float force = 10f;
    [SerializeField] Transform anchor;

    private Rigidbody rb;
    private LineRenderer Line;

    void Start()
    {
        Line = GetComponent<LineRenderer>();
        rb = GetComponent<Rigidbody>();
        Line.positionCount = 2;
    }

    void Update()
    {
        Line.SetPosition(0, anchor.position);
        Line.SetPosition(1, transform.position);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector3.forward * force, ForceMode.Impulse);
        }
    }
}