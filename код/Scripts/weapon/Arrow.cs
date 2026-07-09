using UnityEngine;

public class Arrow : MonoBehaviour
{
    private Rigidbody rb;
    private bool hasHit = false;
    
    public bool isActive;

    public float damage;
    public float bowPower;
    public GameObject parentHuman;
    private Vector3 previousPosition;
    public float penetrationDepth = 0.2f; 

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    
}