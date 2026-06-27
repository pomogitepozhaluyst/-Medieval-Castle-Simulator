using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeleeWeapon :  Weapon
{
/*
    void Update()
    {
        if (parameters.isInStatePerfectBlock && parameters.lookAt.GetComponent<Parameters>().currentWeapon.isAttack)
        {
            float min = 999f;
            foreach (var i in parameters.lookAt.GetComponent<Parameters>().currentWeapon.end)
            {
                Vector3 v = i.position;
                foreach (var j in parameters.bodyParts)
                {
                    Vector3 u = j.position;
                    float dist = Vector3.Distance(v, u);
                    if (min > dist)
                    {
                        min = dist;
                    }
                }
            }
            parameters.blockSpeed = 2f * parameters.lookAt.GetComponent<Parameters>().animator.GetFloat("attackSpeed") + 2f / (min + 0.05f);
            parameters.animator.SetFloat("blockSpeed", parameters.blockSpeed);
        }
        else if (parameters.isInStatePerfectBlock)
        {
            float min = 999f;
            foreach (var i in parameters.lookAt.GetComponent<Parameters>().currentWeapon.end)
            {
                Vector3 v = i.position;
                foreach (var j in parameters.bodyParts)
                {
                    Vector3 u = j.position;
                    float dist = Vector3.Distance(v, u);
                    if (min > dist)
                    {
                        min = dist;
                    }
                }
            }
            if (parameters.lookAt.GetComponent<Parameters>().weaponPosition == 0)
            {
                parameters.blockSpeed = parameters.lookAt.GetComponent<Parameters>().animator.GetFloat("attackSpeed") / (min + 0.3f);
             }
            else
            {
                parameters.blockSpeed = parameters.lookAt.GetComponent<Parameters>().animator.GetFloat("attackSpeed") / (min + 0.1f);
            }
            parameters.animator.SetFloat("blockSpeed", parameters.blockSpeed);
        }
    }*/
    /*
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == 7 && isAttack && other.gameObject.GetComponent<Parameters>().isInStatePerfectBlock)
        {
            Debug.Log("gg");


        }
        if (other.gameObject.layer == 8 && other.gameObject.GetComponent<Weapon>().isAttack && parameters.isInStatePerfectBlock)
        {
            Debug.Log("2");

            isAttack = false;
            if (parameters.lookAt.GetComponent<Parameters>().weaponPosition == 2)
            {
                parameters.lookAt.GetComponent<Parameters>().weaponPosition = 1;
            }
            else if (parameters.lookAt.GetComponent<Parameters>().weaponPosition == 1)
            {
                parameters.lookAt.GetComponent<Parameters>().weaponPosition = 3;
            }
            parameters.lookAt.GetComponent<Parameters>().animator.SetInteger("attackPosition", parameters.lookAt.GetComponent<Parameters>().weaponPosition);
            parameters.weaponPosition = (parameters.lookAt.GetComponent<Parameters>().weaponPosition + 2) % 4;
            parameters.animator.SetInteger("attackPosition", parameters.weaponPosition);

            //other.gameObject.GetComponent<Weapon>().parameters.animator.SetInteger("attackedFromDirection", 1);
            other.gameObject.GetComponent<Weapon>().parameters.animator.SetTrigger("attackBlocked");
            other.gameObject.GetComponent<Weapon>().parameters.isNeedMoveToEnemy = false;
            other.gameObject.GetComponent<Weapon>().isAttack = false;
            other.gameObject.GetComponent<Weapon>().parameters.isInStatePerfectBlock = false;
            other.gameObject.GetComponent<Weapon>().parameters.isNeedMoveToBlock = false;
            other.gameObject.GetComponent<Weapon>().parameters.movementLock = false;
        }

            
            
            
        
}*/
/*
    void OnTriggerStay(Collider other)
        {
        if (other.gameObject.layer == 7 && isAttack && other.gameObject.GetComponent<Parameters>().isInStatePerfectBlock)
        {
            Debug.Log("gg");
        }

        if (other.gameObject.layer == 8 && other.gameObject.GetComponent<Weapon>().isAttack && parameters.isInStatePerfectBlock)
        {
            Debug.Log("1");
            isAttack = false;
            if (parameters.lookAt.GetComponent<Parameters>().weaponPosition == 2)
            {
                parameters.lookAt.GetComponent<Parameters>().weaponPosition = 1;
            }
            else if (parameters.lookAt.GetComponent<Parameters>().weaponPosition == 1)
            {
                parameters.lookAt.GetComponent<Parameters>().weaponPosition = 3;
            }

            parameters.lookAt.GetComponent<Parameters>().animator.SetInteger("attackPosition", parameters.lookAt.GetComponent<Parameters>().weaponPosition);
            parameters.weaponPosition = (parameters.lookAt.GetComponent<Parameters>().weaponPosition + 2) % 4;
            parameters.animator.SetInteger("attackPosition", parameters.weaponPosition);

            other.gameObject.GetComponent<Weapon>().parameters.animator.SetTrigger("attackBlocked");
            other.gameObject.GetComponent<Weapon>().parameters.isNeedMoveToEnemy = false;
            other.gameObject.GetComponent<Weapon>().parameters.isNeedMoveToBlock = false;
            other.gameObject.GetComponent<Weapon>().isAttack = false;
            other.gameObject.GetComponent<Weapon>().parameters.isInStatePerfectBlock = false;
            other.gameObject.GetComponent<Weapon>().parameters.movementLock = false;
            parameters.lookAt.GetComponent<Parameters>().weaponBlocked = 1f;
        }

        if (other.gameObject.layer == 8 && isAttack && other.gameObject.GetComponent<Weapon>().parameters.isInStatePerfectBlock)
        {
            Debug.Log("3");

            isAttack = false;
            if (parameters.weaponPosition == 2)
            {
                parameters.weaponPosition = 1;
            }
            else if (parameters.weaponPosition == 1)
            {
                parameters.weaponPosition = 3;
            }
            parameters.animator.SetInteger("attackPosition", parameters.weaponPosition);
            parameters.lookAt.GetComponent<Parameters>().weaponPosition = (parameters.weaponPosition + 2) % 4;
            parameters.lookAt.GetComponent<Parameters>().animator.SetInteger("attackPosition", (parameters.weaponPosition + 2) % 4);

            parameters.animator.SetTrigger("attackBlocked");
            other.gameObject.GetComponent<Weapon>().parameters.isNeedMoveToEnemy = false;
            other.gameObject.GetComponent<Weapon>().parameters.isNeedMoveToBlock = false;
            isAttack = false;
            other.gameObject.GetComponent<Weapon>().parameters.isInStatePerfectBlock = false;
            parameters.movementLock = false;
            parameters.weaponBlocked = 1f;
        }

        else if (other.gameObject.layer == 7 && isAttack && other.gameObject != parameters.gameObject)
        {

            isAttack = false;
            other.gameObject.GetComponent<Parameters>().isNeedMoveToEnemy = false;
            other.gameObject.GetComponent<Parameters>().animator.SetInteger("attackedFromDirection", parameters.weaponPosition);
            other.gameObject.GetComponent<Parameters>().animator.SetTrigger("isAttacked");
            other.gameObject.GetComponent<Parameters>().isInStatePerfectBlock = false;
            other.gameObject.GetComponent<Parameters>().isNeedMoveToBlock = false;
            other.gameObject.GetComponent<Parameters>().movementLock = false;


        }

        }*/
        
/*
    public BoxCollider collider;
    void FixedUpdate()
    {
        
        Vector3 worldCenter = collider.transform.TransformPoint(collider.center);
        Vector3 worldHalfExtents = Vector3.Scale(collider.size, collider.transform.lossyScale);
         Collider[] hitColliders = Physics.OverlapBox(worldCenter, worldHalfExtents / 2, transform.rotation, m_LayerMask);
        int i = 0;
        // Check when there is a new collider coming into contact with the box
        while (i < hitColliders.Length)
        {
            if (hitColliders[i].gameObject != transform.gameObject)
            {
                // Output all of the collider names
                Debug.Log("Hit : " + hitColliders[i].name + i);
                // Increase the number of Colliders in the array
            }
            i++;
        }
    }

    public LayerMask m_LayerMask;
    void MyCollisions()
    {
        // Use the OverlapBox to detect if there are any other colliders within this box area.
        // Use the GameObject's center, half the size (as a radius), and rotation. This creates an invisible box around your GameObject.
        Vector3 worldCenter = collider.transform.TransformPoint(collider.center);
        Vector3 worldHalfExtents = Vector3.Scale(collider.size, collider.transform.lossyScale);
        Collider[] hitColliders = Physics.OverlapBox(worldCenter, worldHalfExtents , transform.rotation, m_LayerMask);
        int i = 0;
        // Check when there is a new collider coming into contact with the box
        while (i < hitColliders.Length)
        {
            // Output all of the collider names
            Debug.Log("Hit : " + hitColliders[i].name + i);
            // Increase the number of Colliders in the array
            i++;
        }
    }

    public Vector3 center;
    public Vector3 size;
    void OnDrawGizmos() {
        Vector3 worldCenter = collider.transform.TransformPoint(collider.center);
        Vector3 worldHalfExtents = Vector3.Scale(collider.size, collider.transform.lossyScale);
        Matrix4x4 rotationMatrix = Matrix4x4.TRS(worldCenter, transform.rotation, worldHalfExtents);
        Gizmos.matrix = rotationMatrix;	
        Gizmos.color = Color.red;
        // Check that it is being run in Play Mode, so it doesn't try to draw this in Editor mode
                    Gizmos.DrawWireCube(Vector3.zero, Vector3.one);

    }*/
}
