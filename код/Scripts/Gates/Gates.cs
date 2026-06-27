using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gates : MonoBehaviour
{
    public Transform gates;
    bool isOpen;
    public bool fixedPosition = false;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        isOpen = false;
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, 2f);
        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.GetComponent<PlayerInputManager>() != null)
            {
                float interaction = hitCollider.GetComponent<PlayerInputManager>().interaction;
                if (interaction > 0f)
                {

                    isOpen = true;


                }
                if (hitCollider.GetComponent<PlayerInputManager>().secondInteraction)
                {
                    fixedPosition = !fixedPosition;
                    hitCollider.GetComponent<PlayerInputManager>().secondInteraction = false;
                }
            }
        }
        if (isOpen && !fixedPosition)
        {
            gates.localPosition = Vector3.MoveTowards(gates.localPosition, new Vector3(0f, 0f, 0.001f), 0.0002f * Time.deltaTime);
        }
        else if (!fixedPosition)
        {
            gates.localPosition = Vector3.MoveTowards(gates.localPosition, new Vector3(0, 0, -0.0100265751f), 0.1f * Time.deltaTime);
        }



    }
}
