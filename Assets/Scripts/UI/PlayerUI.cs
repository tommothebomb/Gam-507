using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Libby/Jordan Script \\
public class PlayerUI : MonoBehaviour
{
    [SerializeField] PlayerStats stats;
    [SerializeField] TMP_Text scrapCounter;
    [SerializeField] Slider healthSlider;
    [SerializeField] Image healthColour;
    [SerializeField] int numScrapInLevel;


    // probably not the most efficient way to do this but I dont have time to work out how events work
    private void Update()
    {
        healthSlider.value = stats.currentHealth / stats.maxHealth;
        scrapCounter.text = "Scrap: " + stats.currentScrap + " / " + numScrapInLevel;

        // change colour of health bar
        if (healthSlider.value <= 0.25f) healthColour.color = Color.red;
        else if (healthSlider.value <= 0.5f) healthColour.color = Color.orange;
        else if (healthSlider.value <= 0.75f) healthColour.color = Color.yellow;
        else healthColour.color = Color.green;
    }
}
