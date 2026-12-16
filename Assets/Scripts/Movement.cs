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



    float dashSpeed = 1;

    public bool door = false;

    private StaminaBar ui;

    private float stamina = 100;

    private int total_stamina = 100;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        

        //Setting up the variables for the UI amd assigning character controller
        characterController = GetComponent<CharacterController>();
        ui = FindAnyObjectByType<StaminaBar>();
        ui.SetTotalStamina(total_stamina);
        ui.SetStamina(stamina);
    }

    // Update is called once per frame
    void Update()
    {
        Move();
    }

    void Move()
    {
        //Applying gravity
        linearVelocity += Time.deltaTime * 2 * Physics.gravity;

        if (stamina < 100)//Increasing stamina and assigning to the UI
        {
            stamina += 5 * Time.deltaTime;
            ui.SetStamina(stamina);
        }
        

        if (wantJump && stamina >=25)//Allowing jumps
        {
            stamina -= 25;
           
            linearVelocity.y = 20;
            wantJump = false;
        }


        //https://discussions.unity.com/t/wasd-with-inputsystem/943982/5 changed multiplication to speed and variable names to be in line with my naming conventions next 2 lines
        var moveVector2 = moveDirection * speed * dashSpeed;
        Vector3 targetSpeed = new Vector3(moveVector2.x, 0.0f, moveVector2.y) * speed;

        //Moving the character
        linearVelocity.x = targetSpeed.x;
        linearVelocity.z = targetSpeed.z;
        characterController.Move(linearVelocity * Time.deltaTime);
        
    }

    void OnMove(InputValue movementValue)
    {
        //Getting move direction
        moveDirection = movementValue.Get<Vector2>();
    }
    void OnJump()
    {
        //Setting that the player wants to jump
         wantJump = true;
    }

    void OnDash()
    {
        //Dashing and starting the delay
        dashSpeed = 3;
        StartCoroutine(DashOneSec());
    }

    void OnInteract()
    {
        //Setting interact to true for 1/2 second
        door = true;
        StartCoroutine(DoorHalfSec());
    }


    public bool GetDoorState { get { return door; } }//Getter for the door

    IEnumerator DashOneSec()
    {
        //Return dash speed to normal
        yield return new WaitForSeconds(1);
        dashSpeed = 1;
    }

    IEnumerator DoorHalfSec()
    {
        //Disabling interact after 1/2 second
        yield return new WaitForSeconds(0.5f);
        door = false;
    }


}
