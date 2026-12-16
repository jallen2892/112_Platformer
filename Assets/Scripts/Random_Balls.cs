using System.Collections;
using UnityEngine;

public class Random_Balls : MonoBehaviour
{
    private Rigidbody rb;

    private int speed;

    public AudioSource cannon;//This code was taken to start understanding audio

   

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Attaching rigid bodies and allowing the first batch of balls to start moving
        rb = GetComponent<Rigidbody>();

        if (tag == "Ball Start")
        {
            StartCoroutine(RandomDelay());
        }
       
    }



    // Update is called once per frame
    void Update()
    {
        //Moving the balls 
        Vector3 direction = new Vector3(10, 0, 0);
        rb.AddForce(direction * speed);

    }

    public void StartMiddleBalls()
    {
        //Function for the second set of balls to move once the door has been activated
        StartCoroutine(RandomDelay());
    }


    IEnumerator RandomDelay()
    {
        //Random delay to give the balls a random start time
        yield return new WaitForSeconds(Random.Range(1f,5f));
        Shoot();
    }

    void Shoot()
    {
        //Function to give them their speed and play the sound effect
        speed = Random.Range(1, 10);
        cannon.Play();
        
    }



}
