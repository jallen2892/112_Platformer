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

    public void SetMaxHealth(float maxHealth)
    {
        max_health = maxHealth;
    }

    public void SetHealth(float health)
    {
        float newWidth = (health / max_health) * width;

        healthBar.sizeDelta = new Vector2(newWidth, height);
    }

}
