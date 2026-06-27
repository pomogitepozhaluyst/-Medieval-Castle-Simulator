using UnityEngine;

public class RagdollEnabler : MonoBehaviour
{
    private Rigidbody[] boneRBs;
    private Collider[] boneColliders;
    
    void Awake()
    {
        // Находим ВСЕ дочерние Rigidbody и Collider
        Rigidbody[] allChildRBs = GetComponentsInChildren<Rigidbody>();
        Collider[] allChildColliders = GetComponentsInChildren<Collider>();
        
        // Фильтруем: оставляем только кости (не оружие, не этот объект)
        System.Collections.Generic.List<Rigidbody> boneRBsList = new System.Collections.Generic.List<Rigidbody>();
        System.Collections.Generic.List<Collider> boneCollidersList = new System.Collections.Generic.List<Collider>();
        
        foreach (Rigidbody rb in allChildRBs)
        {
            // Пропускаем: 1) этот объект, 2) оружие
            if (rb.transform == this.transform) continue;
            if (IsWeapon(rb.gameObject)) continue;
            
            boneRBsList.Add(rb);
            rb.isKinematic = true;
            rb.useGravity = false;
        }
        
        foreach (Collider col in allChildColliders)
        {
            if (col.transform == this.transform) continue;
            if (IsWeapon(col.gameObject)) continue;
            
            boneCollidersList.Add(col);
            col.enabled = false; // ВЫКЛЮЧАЕМ
        }
        
        // Сохраняем массивы
        boneRBs = boneRBsList.ToArray();
        boneColliders = boneCollidersList.ToArray();
        
    }
    bool IsWeapon(GameObject obj)
    {
        // Проверяем по тегу, слою или имени
        return obj.layer == LayerMask.NameToLayer("Weapon") ||
               obj.GetComponent<WeaponDamage>() != null ||
               obj.GetComponent<Weapon>() != null;
    }    
    public void EnableBonePhysics()
    {
        // ВКЛЮЧАЕМ обратно
        foreach (Rigidbody rb in boneRBs)
        {
            if (rb != null)
            {
                rb.isKinematic = false;
                rb.useGravity = true;
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
        }
        
        foreach (Collider col in boneColliders)
        {
            if (col != null)
            {
                col.enabled = true; // ВКЛЮЧАЕМ
            }
        }
        
        // Отключаем аниматор
        Animator anim = GetComponent<Animator>();
        if (anim != null) anim.enabled = false;
    }
}