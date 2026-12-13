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
        Debug.Log($"Max health has been attempted to be set{maxHealth}");
    }

    // Update is called once per frame
    void Update()
    {
        if (health <= 0)
        {
            Debug.Log("Dead");
            health = maxHealth;
            SceneManager.LoadScene("MainScene");
        }
        if (health > maxHealth)
        {
            health = maxHealth;
            Debug.Log("Cheater");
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
        if (other.gameObject.CompareTag("Ball") && triggered == false)
        {
            triggered = true;

            other.gameObject.tag.Equals("");

            other.gameObject.SetActive(false);

            health = health - 30.0f;

            ui.SetHealth((float)health);

            Debug.Log("This: " + gameObject.name + ", Other: " + other.name +", Health: " + health);

            StartCoroutine(OneSec());
        }

        if (other.gameObject.CompareTag("OutOfWorld"))
        {
            health = 0;
            ui.SetHealth((float)health);
        }


    } 

    IEnumerator OneSec()
    {
        yield return new WaitForSeconds(1);
        Debug.Log("Waited");
        triggered = false;
    }
}
