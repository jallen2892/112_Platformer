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
        rb = GetComponent<Rigidbody>();
        StartCoroutine(RandomDelay());

    }

    // Update is called once per frame
    void Update()
    {
        Vector3 direction = new Vector3(10, 0, 0);
        rb.AddForce(direction * speed);
    }

    IEnumerator RandomDelay()
    {
        yield return new WaitForSeconds(Random.Range(1f,5f));
        Shoot();
    }

    void Shoot()
    {
        speed = Random.Range(1, 10);
        cannon.Play();
    }



}
