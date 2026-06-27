using UnityEngine;
using UnityEngine.Animations.Rigging;

public class NeckControllerRigging : MonoBehaviour
{
    public Transform enemy;
    public MultiAimConstraint neckAimConstraint;
    
    void Start()
    {
        if (neckAimConstraint != null)
        {
            // Создаем цель
            GameObject aimTarget = new GameObject("NeckAimTarget");
            aimTarget.transform.position = transform.position + transform.forward * 2f;
            
            // Настраиваем источник
            var sources = new WeightedTransformArray();
            sources.Add(new WeightedTransform(aimTarget.transform, 1f));
            neckAimConstraint.data.sourceObjects = sources;
            
            // Настраиваем ограничения по Y
            Vector3 axisMask = new Vector3(0, 1, 0); // Только ось Y
            neckAimConstraint.data.aimAxis = MultiAimConstraintData.Axis.Y;
            
            // Устанавливаем ограничения угла (в градусах)
            neckAimConstraint.data.limits = new Vector2(-60f, 60f);
        }
    }
    
    void LateUpdate()
    {
        if (enemy != null && neckAimConstraint != null)
        {
            // Получаем текущую цель
            var aimTarget = neckAimConstraint.data.sourceObjects[0].transform;
            
            if (aimTarget != null)
            {
                // Плавно двигаем цель к противнику
                aimTarget.position = Vector3.Lerp(
                    aimTarget.position,
                    enemy.position,
                    3f * Time.deltaTime
                );
            }
        }
    }
}