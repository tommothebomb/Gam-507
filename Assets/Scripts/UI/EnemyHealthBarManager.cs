using UnityEngine;
using UnityEngine.UI;

// Libby/Jordan Script \\
public class EnemyHealthBarManager : MonoBehaviour
{
    public EnemyBase enemyBase;
    [SerializeField] Slider healthBar;
    [SerializeField] GameObject fillArea;


    private void OnEnable()
    {
        Debug.Log("healthbar enabled");
        healthBar.value = enemyBase.currentHealth / enemyBase.MaxHealth;
        fillArea.SetActive(true); 
    }

    private void Update()
    {
        healthBar.value = enemyBase.currentHealth / enemyBase.MaxHealth;

        if (healthBar.value <= 0) fillArea.SetActive(false);
    }
}
