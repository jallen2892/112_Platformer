using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;
using System.Runtime.CompilerServices;
using System.Collections;


public class Health : MonoBehaviour
{

    private float health = 100f;
    public int maxHealth = 100;

    private HealthBar ui;


    private bool triggered = false;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ui = FindAnyObjectByType<HealthBar>();
        ui.SetMaxHealth(maxHealth);
        ui.SetHealth(health);
    }

    // Update is called once per frame
    void Update()
    {
        if (health <= 0)
        {
            health = maxHealth;
            SceneManager.LoadScene("MainScene");
        }
        if (health > maxHealth)
        {
            health = maxHealth;
        }
    }

    public float CurrentHealth { get { return health; } }

    public void Damage(float damage)
    {
        health -= damage;
        ui.SetHealth(health);
    }


    private void OnTriggerEnter(Collider other)
    {
        if ((other.gameObject.CompareTag("Ball Start") && triggered == false) || (other.gameObject.CompareTag("Ball Middle") && triggered == false))
        {
            triggered = true;

            other.gameObject.tag.Equals("");

            other.gameObject.SetActive(false);

            Damage(30);

            StartCoroutine(OneSec());
        }

        if (other.gameObject.CompareTag("OutOfWorld"))
        {
            Damage(health);
        }


    } 

    IEnumerator OneSec()
    {
        yield return new WaitForSeconds(1);
        triggered = false;
    }
}
