using UnityEngine;

public class WeaponDamage : MonoBehaviour
{
    public GameObject sparkVFX;
    private Weapon myWeapon;
    public Parameters myParams;
    public CapsuleCollider weaponCollider;

    private float lastHitTime = 0f;
    private const float HIT_COOLDOWN = 1f;
    private Collider lastHitCollider = null;

    void Start()
    {

        myWeapon = GetComponent<Weapon>();
        myParams = GetComponentInParent<Parameters>();
        weaponCollider = GetComponent<CapsuleCollider>();
    }

    void Update()
    {
        
        if (myParams == null || !myParams.isAttacking)
        {
            lastHitCollider = null;
            return;
        }

        CheckCollisions();
    }

    void CheckCollisions()
    {
        Physics.SyncTransforms();
        Vector3 p1, p2;
        float r;
        GetCapsulePoints(out p1, out p2, out r);

        
        
        int mask = LayerMask.GetMask("Human", "Weapon");
        Collider[] hits = Physics.OverlapCapsule(p1, p2, r, mask, QueryTriggerInteraction.Collide);

        foreach (var col in hits)
        {
            
            if (IsValidHit(col))
            {
                
                Vector3 contactPoint = col.ClosestPoint((p1 + p2) * 0.5f);
                ProcessHit(col, contactPoint);
                break; 
            }
        }
    }

bool IsValidHit(Collider other)
{
    if (other == weaponCollider) return false;


if (other == lastHitCollider && Time.time - lastHitTime < HIT_COOLDOWN)
    return false; 


    
    Parameters targetParams = other.GetComponentInParent<Parameters>();

    
    if (targetParams != null && targetParams == myParams) return false;

    
    if (other == lastHitCollider && Time.time - lastHitTime < HIT_COOLDOWN)
        return false;

    return true;
}
    void ProcessHit(Collider other, Vector3 hitPoint)
    {





        if (other.gameObject.layer == LayerMask.NameToLayer("Weapon"))
        {
            Debug.Log("МЕЧ ОБ МЕЧ!");
            if (sparkVFX != null)
            {
                Instantiate(sparkVFX, hitPoint, Quaternion.identity);
            }

                    lastHitTime = Time.time;
                    lastHitCollider = other;
            
        }
        else  if (other.gameObject.layer == LayerMask.NameToLayer("Human"))
        {

            lastHitTime = Time.time;
            lastHitCollider = other;
            Parameters targetParams = other.GetComponentInParent<Parameters>();
            if (targetParams != null && !targetParams.isPerfectBlocking)
            {
                targetParams.TakeDamage(myWeapon.baseDamage, myParams.animator.GetFloat("windUpDirection"));
            }
        }
    }

void GetCapsulePoints(out Vector3 point1, out Vector3 point2, out float radius)
{
    if (weaponCollider == null)
    {
        point1 = transform.position;
        point2 = transform.position;
        radius = 0;
        return;
    }

    
    Vector3 direction;
    switch (weaponCollider.direction)
    {
        case 0: direction = Vector3.right; break; 
        case 1: direction = Vector3.up; break;    
        default: direction = Vector3.forward; break; 
    }

    
    
    float worldAxisScale = 0f;
    if (weaponCollider.direction == 0) worldAxisScale = transform.lossyScale.x;
    else if (weaponCollider.direction == 1) worldAxisScale = transform.lossyScale.y;
    else worldAxisScale = transform.lossyScale.z;

    
    radius = weaponCollider.radius * Mathf.Max(
        (weaponCollider.direction == 0) ? transform.lossyScale.y : transform.lossyScale.x,
        (weaponCollider.direction == 2) ? transform.lossyScale.y : transform.lossyScale.z
    );

    
    float scaledHalfHeight = (weaponCollider.height * worldAxisScale) * 0.5f;

    
    
    Vector3 capOffset = direction * Mathf.Max(0, (scaledHalfHeight - radius));

    Vector3 localCenter = weaponCollider.center;

    
    point1 = transform.TransformPoint(localCenter + capOffset);
    point2 = transform.TransformPoint(localCenter - capOffset);
}


private void OnDrawGizmos()
{
    weaponCollider = GetComponent<CapsuleCollider>(); 
    if (weaponCollider == null) return;

    Vector3 p1, p2;
    float r;
    
    GetCapsulePoints(out p1, out p2, out r);

    
    Gizmos.color = Color.yellow;
    Gizmos.DrawWireSphere(p1, r);
    Gizmos.DrawWireSphere(p2, r);
    Gizmos.DrawLine(p1, p2);

    
    Gizmos.color = Color.blue;
    Gizmos.DrawRay(transform.position, transform.forward * 0.5f);
}
}