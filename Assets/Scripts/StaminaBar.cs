using UnityEngine;
using UnityEngine.UI;

public class StaminaBar : MonoBehaviour
{
    public float stamina;
    public int total_stamina;
    public float width;
    public float height;

    [SerializeField]
    private RectTransform staminaBar;


    public void SetTotalStamina(int totalStamina)//Function to set the max stamina of the bar
    {
        total_stamina = totalStamina;
    }

    public void SetStamina(float updatedStamina)//Function to update the stamina so the stamina bar stays accurate
    {
        stamina = updatedStamina;

        float newWidth = (stamina / total_stamina) * width;

        staminaBar.sizeDelta = new Vector2(newWidth, height);
    }
}
