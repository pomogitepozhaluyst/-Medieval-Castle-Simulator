using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gravity : MonoBehaviour
{
    
    void Start()
    {
        Physics.gravity = new Vector3(0f, -98.1f, 0f);
    }

    
    void Update()
    {
        
    }
}
