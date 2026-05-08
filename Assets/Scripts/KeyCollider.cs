using System;
using UnityEngine;

public class KeyCollider : MonoBehaviour
{
    private CanvasController canvasController;
    private void Start()
    {
        canvasController = FindObjectOfType<CanvasController>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
           PlayerMove.keyNumber++;
           if(canvasController!=null)
               canvasController.UpdateKeys();
           Destroy(gameObject);
        }
    }
}
