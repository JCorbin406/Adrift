using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Slider slider;
    public Image fillImage;

    public void updateHealthBar(float currentValue, float maxValue)
    {
        float healthValue = currentValue / maxValue;
        slider.value = healthValue;

        if (healthValue > 0.5f)
        {
            fillImage.color = Color.green;
        }

        else if (healthValue <= 0.5f && healthValue > 0.2f)
        {
            fillImage.color = Color.yellow;
        }

        else if (healthValue <= 0.2f)
        {
            fillImage.color = Color.red;
        }
    }
}
