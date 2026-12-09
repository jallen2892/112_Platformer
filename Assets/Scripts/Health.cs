using UnityEngine;



using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;

public class Health : MonoBehaviour
{

    public float health = 100f;
    public int maxHealth = 100;

<<<<<<< Updated upstream
=======
    private bool triggered = false;
>>>>>>> Stashed changes


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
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
<<<<<<< Updated upstream
=======


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("OutOfWorld"))
        {
            health = 0;
        }

        if (other.gameObject.CompareTag("Ball") && triggered == false)
        {
            triggered = true;

            other.gameObject.tag.Equals("");

            other.gameObject.SetActive(false);

            health = health - 30.0f;

            Debug.Log(health);

            StartCoroutine(OneSec());
            triggered = false;
        }


        
    } 

    IEnumerator OneSec()
    {
        yield return new WaitForSeconds(1);
        Debug.Log("Waited");
    }
>>>>>>> Stashed changes
}
