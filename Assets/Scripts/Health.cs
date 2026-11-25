using UnityEngine;



using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;

public class Health : MonoBehaviour
{

    public float health = 100f;
    public int maxHealth = 100;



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
}
