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
        // Если не атакуем - ничего не считаем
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

        // Используем Overlap для обнаружения того, что ВНУТРИ меча прямо сейчас
        // LayerMask: лучше убедись, что маска захватывает нужные слои
        int mask = LayerMask.GetMask("Human", "Weapon");
        Collider[] hits = Physics.OverlapCapsule(p1, p2, r, mask, QueryTriggerInteraction.Collide);

        foreach (var col in hits)
        {
            
            if (IsValidHit(col))
            {
                // Находим ближайшую точку для искр
                Vector3 contactPoint = col.ClosestPoint((p1 + p2) * 0.5f);
                ProcessHit(col, contactPoint);
                break; // Ударяем только одну цель за кадр (или убери break для мульти-хита)
            }
        }
    }

bool IsValidHit(Collider other)
{
    if (other == weaponCollider) return false;

// 10.51 - 10.5 < 0.1  =>  РЕЗУЛЬТАТ: TRUE
if (other == lastHitCollider && Time.time - lastHitTime < HIT_COOLDOWN)
    return false; // ЗДЕСЬ МЫ ОГРАНИЧИВАЕМ. Код выходит из функции ПРЯМО ТУТ.


    // 1. Ищем Parameters в родителях того, во что попали
    Parameters targetParams = other.GetComponentInParent<Parameters>();

    // 2. Если мы попали в кого-то, у кого ТЕ ЖЕ параметры, что и у атакующего — это мы сами
    if (targetParams != null && targetParams == myParams) return false;

    // 3. Кулдаун (на время тестов можно закомментировать)
    if (other == lastHitCollider && Time.time - lastHitTime < HIT_COOLDOWN)
        return false;

    return true;
}
    void ProcessHit(Collider other, Vector3 hitPoint)
    {



//Debug.Log($"<color=green>ЕСТЬ КОНТАКТ!</color> Объект: {other.name}");

        if (other.gameObject.layer == LayerMask.NameToLayer("Weapon"))
        {
            Debug.Log("МЕЧ ОБ МЕЧ!");
            if (sparkVFX != null)
            {
                Instantiate(sparkVFX, hitPoint, Quaternion.identity);
            }

                    lastHitTime = Time.time;
                    lastHitCollider = other;
            //UnityEditor.EditorApplication.isPaused = true;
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

    // 1. Определяем ось коллайдера из инспектора (избегаем хардкода)
    Vector3 direction;
    switch (weaponCollider.direction)
    {
        case 0: direction = Vector3.right; break; // X
        case 1: direction = Vector3.up; break;    // Y
        default: direction = Vector3.forward; break; // Z
    }

    // 2. Рассчитываем масштаб (worldScale) вдоль этой оси
    // lossyScale учитывает масштаб всех родителей в иерархии костей
    float worldAxisScale = 0f;
    if (weaponCollider.direction == 0) worldAxisScale = transform.lossyScale.x;
    else if (weaponCollider.direction == 1) worldAxisScale = transform.lossyScale.y;
    else worldAxisScale = transform.lossyScale.z;

    // Расчет радиуса в мировых координатах (берем максимальный масштаб по другим осям)
    radius = weaponCollider.radius * Mathf.Max(
        (weaponCollider.direction == 0) ? transform.lossyScale.y : transform.lossyScale.x,
        (weaponCollider.direction == 2) ? transform.lossyScale.y : transform.lossyScale.z
    );

    // 3. Считаем длину с учетом мирового масштаба
    float scaledHalfHeight = (weaponCollider.height * worldAxisScale) * 0.5f;

    // Точки p1 и p2 — это центры полусфер на концах коллайдера
    // Важно: мы вычитаем радиус из длины!
    Vector3 capOffset = direction * Mathf.Max(0, (scaledHalfHeight - radius));

    Vector3 localCenter = weaponCollider.center;

    // Переводим локальные точки в мировое пространство
    point1 = transform.TransformPoint(localCenter + capOffset);
    point2 = transform.TransformPoint(localCenter - capOffset);
}

// ОБНОВЛЕННЫЙ ВИЗУАЛЬНЫЙ ДЕБАГ
private void OnDrawGizmos()
{
    weaponCollider = GetComponent<CapsuleCollider>(); // Обеспечим ссылку в редакторе
    if (weaponCollider == null) return;

    Vector3 p1, p2;
    float r;
    // Вызываем нашу исправленную математику
    GetCapsulePoints(out p1, out p2, out r);

    // Рисуем коллайдер, как его видит физический движок (желтым)
    Gizmos.color = Color.yellow;
    Gizmos.DrawWireSphere(p1, r);
    Gizmos.DrawWireSphere(p2, r);
    Gizmos.DrawLine(p1, p2);

    // Рисуем вектор 'вперед' самого меча (синим), чтобы видеть куда он смотрит
    Gizmos.color = Color.blue;
    Gizmos.DrawRay(transform.position, transform.forward * 0.5f);
}
}