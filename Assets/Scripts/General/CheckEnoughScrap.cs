using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

// Libby/Jordan Script \\
public class CheckEnoughScrap : MonoBehaviour
{
    /*[SerializeField] PlayerStats stats;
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
    }*/

    bool canProgress = false;
    [SerializeField] PlayerStats stats;
    [SerializeField] int scrapCountInLevel;
    [SerializeField] GameObject ventCanvas;

    void Start()
    {
        ventCanvas.SetActive(false);
    }

    void Update()
    {
        if (stats.currentScrap == scrapCountInLevel)
        {
            canProgress = true;
        }
    }

    void OnTriggerEnter(Collider other)
    {   
        if (other.CompareTag("Player") && canProgress)
        {
            ventCanvas.SetActive(true);
            Debug.Log("Canvas On");
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (Keyboard.current.fKey.wasPressedThisFrame && canProgress)
            {
                SceneManager.LoadScene(2);
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ventCanvas.SetActive(false);
        }
    }

}
