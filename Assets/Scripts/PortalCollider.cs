using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PortalCollider : MonoBehaviour
{
    [SerializeField] private Canvas winCanvas;
    [SerializeField] private TextMeshProUGUI textWin;
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Player") && PlayerMove.keyNumber == 4)
        {
            textWin.text = "You won in " + CanvasController.gameTime + " seconds.";
            winCanvas.gameObject.SetActive(true);
            Time.timeScale = 0f;
        }
    }
}
