using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gravity : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Physics.gravity = new Vector3(0f, -98.1f, 0f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
