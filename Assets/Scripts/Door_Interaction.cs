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
        condition = FindAnyObjectByType<Movement>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerStay(Collider other)
    {
        state = condition.GetDoorState;
        Debug.Log(state);

        if (other.gameObject.CompareTag("Player") && state == true)
        {
            door.SetActive(false);
            text.SetActive(false);
            
        }
 
    }

}
