using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputManager : MonoBehaviour
{
    public Vector2 move;
    public Vector2 look;
    public Vector2 lookOld;
    public Vector2 lookNew;
    public bool jump;
    public bool sprint;
    public bool attack;
    public bool block;
    public float bowShotPrepare;
    public float interaction;
    public bool firstInteraction;
    public bool secondInteraction;
    public bool activeBuildingMode;
    public bool rotateObject;
    public bool rotateCamera;


public float scrollValue;

public Vector2 mousePosition;

public void OnMousePosition(InputValue value)
{
    // Это значение будет обновляться каждый раз, когда мышь шевелится
    mousePosition = value.Get<Vector2>();
}
public void OnScroll(InputValue value)
{
    // Получаем вектор прокрутки
    Vector2 scrollVector = value.Get<Vector2>();
    
    // В новой системе значения обычно кратны 120 (например, 120 или -120)
    // Чтобы получить поведение как у старого GetAxis, значение нужно нормализовать
    scrollValue = scrollVector.y / 120f; 
}

    void OnMove(InputValue value)
    {
        move = value.Get<Vector2>();
    }


    void OnLook(InputValue value)
    {
        //Debug.Log(value.Get<Vector2>());
        look = value.Get<Vector2>();


    }


    void OnJump(InputValue value)
    {
        jump = value.isPressed;
    }
    void OnAttack(InputValue value)
    {
        attack = value.isPressed;
    }

    void OnSprint(InputValue value)
    {
        sprint = value.isPressed;
    }

    void OnBlock(InputValue value)
    {
        block = value.isPressed;
    }
    void OnBow(InputValue value)
    {
        bowShotPrepare = value.Get<float>();
    }

    void OnRotateCamera(InputValue value)
    {
        rotateCamera =value.isPressed;
    }


    void OnRotateObject(InputValue value)
    {
        rotateObject = value.isPressed;
    }
    void OnInteraction(InputValue value)
    {
        interaction = value.Get<float>();
    }
    void OnFirstInteraction(InputValue value)
    {
        firstInteraction = value.isPressed;
    }
    void OnSecondInteraction(InputValue value)
    {
        secondInteraction = value.isPressed;
    }

    public bool lockOnPressed;

    public void OnLockOn(InputValue value)
    {
        lockOnPressed = value.isPressed;
    }


    public void OnActiveBuildingMode(InputValue value)
    {
        activeBuildingMode = value.isPressed;
    }
    void LateUpdate()
    {
        secondInteraction = false;
        firstInteraction = false;
        //look = lookNew - lookOld;
        //lookOld = lookNew;
    }

    void Update()
    {

    }
}
