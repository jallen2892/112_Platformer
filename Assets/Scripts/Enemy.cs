using UnityEngine;
using System.Collections;
using UnityEditor.EventSystems;

public class Enemy_Health : MonoBehaviour
{

    private float enemy_health;
    private float enemy_damage;

    private bool triggered;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemy_health = 30f;
        enemy_damage = 5f;
        triggered = false;
    }

    // Update is called once per frame
    void Update()
    {
        
        if (enemy_health <= 0)
        {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            enemy_health = enemy_health - 15;
            Debug.Log($"{enemy_health} is enemy health");
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("Player") && triggered == false)
        {
            triggered = true;
            Health health = other.GetComponent<Health>();
            StartCoroutine(HalfSec());
            if (health != null)
                health.Damage(enemy_damage);
            else
                Debug.LogError("Player has no health component.");

            Debug.Log($"{health?.CurrentHealth} is the player health");

        }

        
    }

    IEnumerator HalfSec()
    {
        yield return new WaitForSeconds(0.5f);
        Debug.Log($"Waited for half a second");
        triggered = false;
    }

}