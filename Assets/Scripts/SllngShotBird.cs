using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class SlingshotBird : MonoBehaviour
{
    [Header("Slingshot")]
    public Transform anchor;
    public float maxPullDistance = 2f;
    public float launchForce = 8f;

    [Header("Trajectory preview (optional)")]
    public GameObject trajectoryDotPrefab;
    public int dotCount = 15;
    public float dotSpacing = 0.08f;

    private Rigidbody2D rb;
    private Camera cam;
    private bool isDragging;
    private bool hasLaunched;
    private GameObject[] dots;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        cam = Camera.main;

        // hold the bird in place until launched
        rb.bodyType = RigidbodyType2D.Kinematic;
        transform.position = anchor.position;

        // create trajectory dots
        if (trajectoryDotPrefab != null)
        {
            dots = new GameObject[dotCount];
            for (int i = 0; i < dotCount; i++)
            {
                dots[i] = Instantiate(trajectoryDotPrefab);
                dots[i].SetActive(false);
            }
        }
    }

    void OnMouseDown()
    {
        if (hasLaunched)
            return;
        isDragging = true;
    }

    void OnMouseDrag()
    {
        if (!isDragging)
            return;

        // get the mouse position in world units
        Vector2 mouseWorld = cam.ScreenToWorldPoint(Input.mousePosition);
        Vector2 anchorPos = anchor.position;

        // get the offset from the anchor
        Vector2 offset = Vector2.ClampMagnitude(mouseWorld - anchorPos, maxPullDistance);
        transform.position = anchorPos + offset;

        ShowTrajectory(GetLaunchVelocity());
    }

    void OnMouseUp()
    {
        if (!isDragging)
            return;
        isDragging = false;
        Launch();
    }

    Vector2 GetLaunchVelocity()
    {
        Vector2 pull = (Vector2)anchor.position - (Vector2)transform.position;
        return pull * launchForce;
    }

    void Launch()
    {
        hasLaunched = true;
        rb.bodyType = RigidbodyType2D.Dynamic;

        rb.linearVelocity = GetLaunchVelocity();

        HideTrajectory();
    }

    void ShowTrajectory(Vector2 velocity)
    {
        if (dots == null)
            return;

        Vector2 start = transform.position;
        Vector2 gravity = Physics2D.gravity * rb.gravityScale;

        for (int i = 0; i < dots.Length; i++)
        {
            float t = (i + 1) * dotSpacing;
            dots[i].transform.position = start + velocity * t + 0.5f * gravity * t * t;
            dots[i].SetActive(true);
        }
    }

    void HideTrajectory()
    {
        if (dots == null)
            return;
        foreach (var d in dots)
            d.SetActive(false);
    }
}
