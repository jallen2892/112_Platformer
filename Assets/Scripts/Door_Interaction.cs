using UnityEngine;

public class Door_Interaction : MonoBehaviour
{

    public GameObject door;
    public GameObject text;

    Movement condition;

    bool state;

    Random_Balls start;



    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        condition = FindAnyObjectByType<Movement>();
        start = FindAnyObjectByType<Random_Balls>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerStay(Collider other)
    {
        state = condition.GetDoorState;

        if (other.gameObject.CompareTag("Player") && state == true)
        {
            GameObject[] balls = GameObject.FindGameObjectsWithTag("Ball Middle");

            foreach (GameObject Ball in balls)
            {
                Ball.GetComponent<Random_Balls>().StartMiddleBalls();
            }
            door.SetActive(false);
            text.SetActive(false);
            gameObject.SetActive(false);
            
        }
 
    }

}
