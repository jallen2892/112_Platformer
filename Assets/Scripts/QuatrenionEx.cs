using UnityEngine;
using UnityEngine.InputSystem;
public class QuatrenionEx : MonoBehaviour
{
    public Transform camera_Follow;
    float Yaw;
    float Pitch;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void LateUpdate()
    {
 
    }

    void OnLook(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();
        Yaw += input.x;
        Pitch += input.y;

       // Debug.Log($"Yaw: {Yaw}, Pitch:{Pitch}");
    }
}
