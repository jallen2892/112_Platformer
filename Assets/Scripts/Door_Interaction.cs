using UnityEngine;

public class Door_Interaction : MonoBehaviour
{

    public GameObject door;
    public GameObject text;

    Movement condition;

    bool state;

   



    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Allowing access to see if e was pressed
        condition = FindAnyObjectByType<Movement>();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerStay(Collider other)
    {
        state = condition.GetDoorState;//Variable that updates if e is pressed

        if (other.gameObject.CompareTag("Player") && state == true)//checks if e is pressed and the pllayer is in the collision
        {
            //Puts all the middle balls in an array to loop through and call each one to start moving
            GameObject[] balls = GameObject.FindGameObjectsWithTag("Ball Middle");

            foreach (GameObject Ball in balls)
            {
                Ball.GetComponent<Random_Balls>().StartMiddleBalls();
            }

            //Deactivate visibility of door, text and collision
            door.SetActive(false);
            text.SetActive(false);
            gameObject.SetActive(false);
            
        }
 
    }

}
