using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    public float speed = 10.0f;
    public float jumpHeight = 10.0f;

    private float movementX;
    private float movementY;
    private float movementZ;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnMove(InputValue movementvalue)
    {
        Vector3 movementVector = movementvalue.Get<Vector3>();
       
        movementX = movementVector.x;
        movementY = movementVector.y;
        movementZ = movementVector.z;
    }

}
