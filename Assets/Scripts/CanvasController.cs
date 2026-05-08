using System.Collections;
using TMPro;
using UnityEngine;

public class CanvasController : MonoBehaviour
{
    public static int gameTime = 0;
    [SerializeField] private TextMeshProUGUI gameTimeText;
    [SerializeField] private TextMeshProUGUI keysText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(timeCount());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateKeys()
    {
        keysText.text = "Keys: " + PlayerMove.keyNumber + "/4";
    }

    private IEnumerator timeCount()
    {
        while (true)
        {
            yield return new WaitForSeconds(1);
            gameTime++;
            gameTimeText.text = "Time: " + gameTime.ToString();
        }
        
    }
}
