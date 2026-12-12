using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class SlingshotBird : MonoBehaviour
{
    public SoundPlayer flySoundPlayer;
    public SoundPlayer hitSoundPlayer;
    public float followSpeed = 5f;

    [Header("Intro pan")]
    public Transform targetView;
    public float panDuration = 1.5f;
    public float holdTime = 1f;

    [Header("Slingshot")]
    public Transform anchor;
    public float maxPullDistance = 2f;
    public float launchForce = 8f;

    [Header("Trajectory preview")]
    public GameObject trajectoryDotPrefab;
    public int dotCount = 15;
    public float dotSpacing = 0.08f;

    private Rigidbody2D rb;
    private Camera cam;
    private bool isDragging;
    private bool hasLaunched;
    private bool introPlaying;
    private GameObject[] dots;

    IEnumerator Start()
    {
        if (targetView == null)
            yield break;

        introPlaying = true;

        Vector3 home = cam.transform.position;
        Vector3 away = new Vector3(targetView.position.x, targetView.position.y, home.z);

        yield return new WaitForSeconds(0.5f);
        yield return Pan(home, away);
        yield return new WaitForSeconds(holdTime);
        yield return Pan(away, home);

        introPlaying = false;
    }

    IEnumerator Pan(Vector3 from, Vector3 to)
    {
        for (float t = 0; t < panDuration; t += Time.deltaTime)
        {
            cam.transform.position = Vector3.Lerp(
                from,
                to,
                Mathf.SmoothStep(0f, 1f, t / panDuration)
            );
            yield return null;
        }

        cam.transform.position = to;
    }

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
        if (hasLaunched || introPlaying)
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

        flySoundPlayer.PlayRandomSound();
        isDragging = false;
        hasLaunched = true;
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

    void LateUpdate()
    {
        if (!hasLaunched)
            return;

        Transform camTransform = cam.transform;
        Vector3 target = new Vector3(
            transform.position.x,
            transform.position.y,
            camTransform.position.z
        );

        camTransform.position = Vector3.Lerp(
            camTransform.position,
            target,
            1f - Mathf.Exp(-followSpeed * Time.deltaTime)
        );
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        hitSoundPlayer.PlayRandomSound();
    }
}
