using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static UnityEngine.Rendering.DebugUI;



public class Movement : MonoBehaviour
{
    public float speed = 5.0f;

    private CharacterController characterController;

    Vector2 moveDirection;//https://discussions.unity.com/t/wasd-with-inputsystem/943982/5 
    Vector3 linearVelocity = Vector3.zero;
    bool wantJump = false;

    bool dashing = false;

    float dashSpeed = 1;

    public bool door = false;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterController = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        Move();
       
    }

    void Move()//https://discussions.unity.com/t/wasd-with-inputsystem/943982/5 changed multiplication to speed and variable names to be in line with my naming conventions
    {
        linearVelocity += Physics.gravity * Time.deltaTime * 2;
        if (wantJump)
        {
            linearVelocity.y = 20;
            wantJump = false;
        }

        var moveVector2 = moveDirection * speed * dashSpeed;
        Vector3 targetSpeed = new Vector3(moveVector2.x, 0.0f, moveVector2.y) * speed;


        linearVelocity.x = targetSpeed.x;
        linearVelocity.z = targetSpeed.z;
        characterController.Move(linearVelocity * Time.deltaTime);
        
    }

    void OnMove(InputValue movementValue)
    {
        moveDirection = movementValue.Get<Vector2>();
    }
    void OnJump()
    {
         wantJump = true;
    }

    void OnDash()
    {
        dashing = true;
        Debug.Log("Dashing was initiated");
        dashSpeed = 3;
        StartCoroutine(DashOneSec());
    }

    void OnInteract()
    {
        door = true;
        Debug.Log("Door = true");
        StartCoroutine(DoorHalfSec());
    }


    public bool GetDoorState { get { return door; } }

    IEnumerator DashOneSec()
    {
        yield return new WaitForSeconds(1);
        Debug.Log($"Waited for a second");
        dashSpeed = 1;
        dashing = false;
    }

    IEnumerator DoorHalfSec()
    {
        yield return new WaitForSeconds(0.5f);
        door = false;
        Debug.Log("Door = false");
    }

}
