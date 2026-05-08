using UnityEngine;

public class DonutTrigger : MonoBehaviour
{
    [HideInInspector] public bool passed = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !passed)
        {
            passed = true;
            
            //GameManager.Instance.CheckAllPassed();
        }
    }
}
