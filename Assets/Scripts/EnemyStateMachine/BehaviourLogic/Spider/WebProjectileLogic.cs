using UnityEngine;

// Libby/Jordan Script \\
public class WebProjectileLogic : MonoBehaviour
{
    [Header("Set By State")]
    public EnemyBase enemyBase;
    [Header("Set In Inspector")]
    [SerializeField] Rigidbody rb;
    [SerializeField] float webSpeed;
    [SerializeField] float lifetime;
    float timer;


    private void Start()
    {
        timer = 0;
        rb.linearVelocity = Vector3.zero;
    }

    private void Update()
    {
        rb.linearVelocity = transform.forward * webSpeed;

        timer += Time.deltaTime;
        if (timer >= lifetime) FadeWebThenSetInactive();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            enemyBase.playerStuckWeb.SetActive(true);
            PlayerMovement pm = enemyBase.player.GetComponent<PlayerMovement>();
            pm.isSticky = true;
            pm.enabled = false;
            enemyBase.player.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
            enemyBase.stateMachine.ChangeState(enemyBase.attackState);
            FadeWebThenSetInactive();
        }
    }

    void FadeWebThenSetInactive()
    {
        // fade web to transparent
        gameObject.SetActive(false);
    }
}
