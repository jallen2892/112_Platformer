using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static UnityEngine.Rendering.DebugUI;

public class Movement : MonoBehaviour
{
    public float speed = 0.5f;
    public float jumpHeight = 1.0f;

    public bool isJumping;

    public Rigidbody rb;




    Vector2 moveDirection;//https://discussions.unity.com/t/wasd-with-inputsystem/943982/5 

    public event Action OnJumpButtonPressed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
  
    }

    // Update is called once per frame
    void Update()
    {
        Move();
        Jump();
    }

    void Move()//https://discussions.unity.com/t/wasd-with-inputsystem/943982/5 changed multiplication to speed and variable names to be in line with my naming conventions
    {
        var moveVector2 = moveDirection * speed;
        transform.Translate(moveVector2.x, 0, moveVector2.y);
    }

    void OnMove(InputValue movementValue)
    {
        moveDirection = movementValue.Get<Vector2>();
    }

    void Jump()
    {
  
    }
    void OnJump(InputValue jumpValue)
    {
        if (jumpValue.isPressed)
        {

        }
    }

    void Jumping()
    {
        isJumping = true;
    }
       
}
