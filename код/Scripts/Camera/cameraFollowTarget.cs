using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

public class CameraFollowTarget : MonoBehaviour
{


    public Transform cameraFollowTarget;
    public float xRotation;
    public float yRotation;
    private PlayerInputManager input;
    public bool arrow;

    public Transform movementOrientationFollower;
    public Transform movementOrientation;

    
    void Start()
    {
        input = GetComponent<PlayerInputManager>();
    }

 void Update()
 {
    movementOrientationFollower.eulerAngles = new Vector3(0f, movementOrientation.eulerAngles.y, 0f);
 }

 private void LateUpdate()
    {
        
        
    }

    void CameraRotation()
    {
        xRotation += input.look.y;
        yRotation += input.look.x;


        
            
            xRotation = Mathf.Clamp(xRotation, -150, 150);
            Quaternion rotation = Quaternion.Euler(-xRotation/3, yRotation/3, 0);
            
           

    }
}
