using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static UnityEngine.Rendering.DebugUI;



public class Movement : MonoBehaviour
{
    public float speed = 10.0f;
    public float jumpHeight = 1.0f;

    private Rigidbody rb;
    private CharacterController characterController;

    Vector2 moveDirection;//https://discussions.unity.com/t/wasd-with-inputsystem/943982/5 
    Vector3 linearVelocity = Vector3.zero;
    bool wantJump = false;
    bool canJump = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        characterController = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        Move();
       
    }

    void Move()//https://discussions.unity.com/t/wasd-with-inputsystem/943982/5 changed multiplication to speed and variable names to be in line with my naming conventions
    {
        linearVelocity += Physics.gravity * Time.deltaTime;
        if (wantJump)
        {
            linearVelocity.y = 10;
            wantJump = false;
        }

        var moveVector2 = moveDirection * speed;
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

}
