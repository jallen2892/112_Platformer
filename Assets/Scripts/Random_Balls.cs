using System.Collections;
using UnityEngine;

public class Random_Balls : MonoBehaviour
{
    private Rigidbody rb;

    public int speed;

    public AudioSource cannon;//This code was taken to srat understanding audio

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        speed = Random.Range(1, 10);
        cannon.Play();

    }

    // Update is called once per frame
    void Update()
    {
        Vector3 direction = new Vector3(10, 0, 0);
        rb.AddForce(direction * speed);
    }

}
