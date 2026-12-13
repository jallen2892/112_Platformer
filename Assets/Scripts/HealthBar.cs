using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{

    public float health;
    public float max_health;
    public float width;
    public float height;

    [SerializeField]
    private RectTransform healthBar;

    private void Start()
    {
        health = 100;
        //healthBar = GetComponent<RectTransform>();
    }

    public void SetMaxHealth(float maxHealth)
    {
        max_health = maxHealth;
        Debug.Log($"Max health has been set{max_health}");
    }

    public void SetHealth(float updatedhealth)
    {
        health = updatedhealth;

        float newWidth = (health / max_health) * width;

        healthBar.sizeDelta = new Vector2(newWidth, height);
    }

}
