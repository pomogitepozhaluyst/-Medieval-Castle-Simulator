/*using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fightWheel : MonoBehaviour
{
    public Transform cam;
    private float inDist;
    void Start()
    {
        inDist = Vector3.Distance(transform.position, cam.position);
    }

    // Update is called once per frame
    void LateUpdate()
    {

        //transform.localScale = Vector3.one * Vector3.Distance(transform.position, cam.position) / inDist;

        transform.LookAt(cam.transform.position);

    }
}*/
