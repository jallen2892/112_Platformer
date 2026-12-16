using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    //https://www.youtube.com/watch?v=lYZayXViTN8 This tutorial was followed to create the health bar and initialise it correctly
    public float health;
    public float max_health;
    public float width;
    public float height;

    [SerializeField]
    private RectTransform healthBar;


    public void SetMaxHealth(float maxHealth)//Function to set the max health of the bar
    {
        max_health = maxHealth;
    }

    public void SetHealth(float updatedhealth)//Function to update the health so the health bar stays accurate
    {
        health = updatedhealth;

        float newWidth = (health / max_health) * width;

        healthBar.sizeDelta = new Vector2(newWidth, height);
    }

}
