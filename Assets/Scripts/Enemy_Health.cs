using UnityEngine;
using System.Collections;

public class Enemy_Health : MonoBehaviour
{

    public float enemy_health;
    public float enemy_damage;

    Health player = new Health();


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemy_health = 30f;
        enemy_damage = 5f;
        Debug.Log(player.health);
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
        if (other.gameObject.CompareTag("Player"))
        {
            HalfSec();
            player.health = player.health - enemy_damage;
            Debug.Log($"{player.health} is the player health");

        }
    }

    IEnumerator HalfSec()
    {
        yield return new WaitForSeconds(0.5f);
        Debug.Log($"Waited for half a second");
    }

}
