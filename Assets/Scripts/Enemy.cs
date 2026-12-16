using UnityEngine;
using System.Collections;


public class Enemy_Health : MonoBehaviour
{

    private float enemy_health;
    private float enemy_damage;

    private bool triggered;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Assigning variables 
        enemy_health = 30f;
        enemy_damage = 5f;
        triggered = false;
    }

    // Update is called once per frame
    void Update()
    {
        //Checks if the enemy should be dead and deletes if true
        if (enemy_health <= 0)
        {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        //Damages enemy on collision with player
        if (other.gameObject.CompareTag("Player"))
        {
            enemy_health = enemy_health - 15;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        //Deals damage to the player when colliding with enemy and gives a 1/2 second wait between damaging
        if (other.gameObject.CompareTag("Player") && triggered == false)
        {
            triggered = true;
            Health health = other.GetComponent<Health>();
            StartCoroutine(HalfSec());
            if (health != null)
                health.Damage(enemy_damage);
            else
                Debug.LogError("Player has no health component.");


        }

        
    }

    IEnumerator HalfSec()
    {
        //1/2 second delay
        yield return new WaitForSeconds(0.5f);
        triggered = false;
    }

}