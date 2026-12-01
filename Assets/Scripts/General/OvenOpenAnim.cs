using UnityEngine;

public class OvenOpenAnim : MonoBehaviour
{
    [SerializeField] Animator anim;
    bool ovenOpen = false;


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player") && !ovenOpen)
        {
            anim.SetTrigger("OpenOven");
        }
    }
}
