using UnityEngine;

public class ShowGrabTooltip : MonoBehaviour
{
    [SerializeField] GameObject eTooltip;


    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player")) eTooltip.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player")) eTooltip.SetActive(false);
    }
}
