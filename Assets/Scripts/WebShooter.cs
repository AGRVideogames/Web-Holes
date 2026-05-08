using UnityEngine;
using UnityEngine.InputSystem;

public class WebShooter : MonoBehaviour
{
     [Header("Telaraña")]
    public float webRange = 30f;
    public float webSpeed = 50f;
    public LayerMask webLayerMask;

    [Header("Visual")]
    public LineRenderer webLine; 

    private Rigidbody rb;
    private bool isSwinging = false;
    private Vector3 webPoint;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
            TryShootWeb();

        if (Mouse.current.leftButton.wasReleasedThisFrame)
            ReleaseWeb();
    }

    void TryShootWeb()
    {
        
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2));

        if (Physics.Raycast(ray, out RaycastHit hit, webRange, webLayerMask))
        {
            webPoint = hit.point;
            isSwinging = true;

           
            if (webLine != null)
            {
                webLine.enabled = true;
                webLine.SetPosition(0, transform.position);
                webLine.SetPosition(1, webPoint);
            }
        }
    }

    void ReleaseWeb()
    {
        isSwinging = false;

        if (webLine != null)
            webLine.enabled = false;
    }

    void FixedUpdate()
    {
        if (!isSwinging) return;

        // Dirección hacia el punto de la telaraña
        Vector3 direction = (webPoint - transform.position).normalized;
        float distance = Vector3.Distance(transform.position, webPoint);

        // Cuando llega al punto suelta solo
        if (distance < 1f)
        {
            ReleaseWeb();
            return;
        }

        // Mover hacia el punto
        rb.AddForce(direction * webSpeed, ForceMode.Acceleration);

        // Actualizar línea
        if (webLine != null)
            webLine.SetPosition(0, transform.position);
    }

    void OnDrawGizmos()
    {
        if (isSwinging)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(transform.position, webPoint);
            Gizmos.DrawSphere(webPoint, 0.2f);
        }
    }
}
