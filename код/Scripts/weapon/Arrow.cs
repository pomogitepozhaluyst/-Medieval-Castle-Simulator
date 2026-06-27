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
    public float penetrationDepth = 0.2f; // На сколько метров наконечник уйдет внутрь цели

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    /*void FixedUpdate()
    {
        // Если стрела еще летит и не воткнулась — доворачиваем её по траектории
        if (isActive && !hasHit && rb.linearVelocity.sqrMagnitude > 0.1f)
        {
            transform.rotation = Quaternion.LookRotation(rb.linearVelocity);
        }
    }*/
    void Start()
    {
        previousPosition = transform.position;
    }

    void FixedUpdate()
    {
        if (!isActive || hasHit) return;

        // 1. Поворот по траектории полета
        if (rb.linearVelocity.sqrMagnitude > 0.1f)
        {
            transform.rotation = Quaternion.LookRotation(rb.linearVelocity);
        }

        // 2. Проверка столкновения с помощью Raycast между прошлым и текущим кадром
        CheckCollisionViaRaycast();

        previousPosition = transform.position;
    }

    private void CheckCollisionViaRaycast()
    {
        Vector3 currentPosition = transform.position;
        Vector3 direction = currentPosition - previousPosition;
        float distance = direction.magnitude;

        if (distance > 0f)
        {
            RaycastHit hit;
            // Кидаем луч из предыдущей позиции в текущую
            if (Physics.Raycast(previousPosition, direction, out hit, distance))
            {
                // Проверяем, не попали ли мы в самого стрелка
                if (hit.collider.gameObject == parentHuman || hit.transform.IsChildOf(parentHuman.transform))
                {
                    return; // Игнорируем своего создателя
                }

                EvaluateHit(hit);
            }
        }
    }

private void EvaluateHit(RaycastHit hit)
{
    hasHit = true;
    rb.isKinematic = true;
    rb.linearVelocity = Vector3.zero;
    
    var col = GetComponent<Collider>();
    if (col != null) col.enabled = false;

    if (parentHuman != null)
    {
        var targetParams = hit.collider.GetComponentInParent<Parameters>();
        if (targetParams != null)
        {
            targetParams.TakeDamage(damage * bowPower);
        }
    }

    // РАСЧЕТ ПОЗИЦИИ: 
    // Ставим стрелу в точку удара и двигаем НАЗАД на длину стрелы минус глубина втыкания
    // (Подбери penetrationDepth в инспекторе, чтобы торчало как надо)
    Vector3 stickPosition = hit.point - transform.forward * penetrationDepth;
    
    transform.position = stickPosition;
    transform.SetParent(hit.transform);
}

/*
void OnCollisionEnter(Collision collision)
{
    if (hasHit || !isActive) return;

    var targetParams = collision.gameObject.GetComponentInParent<Parameters>();

    if (targetParams != null && targetParams.gameObject != parentHuman)
    {
        targetParams.TakeDamage(rb.linearVelocity.magnitude * damage * bowPower);
    }
    else if(targetParams != null && targetParams.gameObject == parentHuman){
        return;
    }
    //transform.GetComponent<Collider>().isTrigger = true;

    hasHit = true;
    rb.isKinematic = true;
    GetComponent<Collider>().enabled = false;
    transform.SetParent(collision.transform);
}*/
}