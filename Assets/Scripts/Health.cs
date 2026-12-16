using UnityEngine;
using UnityEngine.SceneManagement;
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
        //Setting up the variables for the UI
        ui = FindAnyObjectByType<HealthBar>();
        ui.SetMaxHealth(maxHealth);
        ui.SetHealth(health);
    }

    // Update is called once per frame
    void Update()
    {
        //Kills player if health is below 0 and ensures health is never greater thean max health
        if (health <= 0)
        {
            health = maxHealth;
            SceneManager.LoadScene("MainScene");
        }
        if (health > maxHealth)
        {
            health = maxHealth;
            ui.SetHealth(health);
        }
    }

    //Getter for health so other scripts can accessing it
    public float CurrentHealth { get { return health; } }

    //Damage function that is accessible by other scripts and also affects the UI
    public void Damage(float damage)
    {
        health -= damage;
        ui.SetHealth(health);
    }


    private void OnTriggerEnter(Collider other)
    {

        //Checks if the player has been hit by the balls and if they can take damage
        if ((other.gameObject.CompareTag("Ball Start") && triggered == false) || (other.gameObject.CompareTag("Ball Middle") && triggered == false))
        {
            triggered = true;

            other.gameObject.tag.Equals("");//Deletes the tag

            other.gameObject.SetActive(false);//Deletes the object

            Damage(30);//Does 30 damage

            StartCoroutine(OneSec());//Delays a second
        }

        //Kills the player if falling out of the world
        if (other.gameObject.CompareTag("OutOfWorld"))
        {
            Damage(health);//This code makes me happy as it kills exactly each time
        }


    } 

    IEnumerator OneSec()
    {
        //Delay of a second and allows the player to be damaged again
        yield return new WaitForSeconds(1);
        triggered = false;
    }
}
