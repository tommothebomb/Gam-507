using UnityEngine.SceneManagement;
using UnityEngine;
using TMPro;

// Libby/Jordan Script \\
public class CheckEnoughScrap : MonoBehaviour
{
    [SerializeField] PlayerStats stats;
    [SerializeField] int numScrapInLevel;
    [SerializeField] GameObject tooltipObj;
    [SerializeField] TMP_Text tooltipText;
    bool loadNextLevel = false;
    float timer = 3;


    private void Update()
    {
        if (loadNextLevel)
        {
            timer -= Time.deltaTime;
            if (timer >= 0) tooltipText.text = "Going to bedroom in:\n" + timer.ToString("0");
            else SceneManager.LoadScene("bedroom scene");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            tooltipObj.SetActive(true);

            if (stats.currentScrap >= numScrapInLevel) loadNextLevel = true;
            else tooltipText.text = "Scrap: " + stats.currentScrap + "/" + numScrapInLevel;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        tooltipObj.SetActive(false);
    }
}
