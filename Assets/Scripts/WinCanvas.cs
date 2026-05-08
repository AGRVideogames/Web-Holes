using System;
using TMPro;
using UnityEngine;

public class WinCanvas : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textMeshWin;


    private void OnEnable()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    private void OnDisable()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
}
