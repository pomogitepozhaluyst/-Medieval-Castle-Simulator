using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class rock : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }


    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            //VFXController.Instance.spawn_dust_cloud(transform.position);
            //collision.gameObject.GetComponent<DestroyedPieceController>().cause_damage(GetComponent<Rigidbody>().velocity * 10 * GetComponent<Rigidbody>().mass);
        }
    }

}
