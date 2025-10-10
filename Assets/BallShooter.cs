using UnityEngine;
public class BallShooter : MonoBehaviour
{

    [SerializeField] private Vector3 initialVelocity = new Vector3(100f, 100f, 100f);
    private Rigidbody rb;
    void Awake() { rb = GetComponent<Rigidbody>(); }
    void Start() { rb.linearVelocity = initialVelocity; }
}