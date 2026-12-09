using UnityEngine;
using UnityEngine.EventSystems;

public class WebShooter : MonoBehaviour
{
    [Header("Shooting")]
    public Transform webOrigin;
    public GameObject projectilePrefab;
    public float launchSpeed = 18f;
    public float gravity = -4f;

    [Header("Trajectory")]
    public GameObject trajectoryDotPrefab;
    public int dotCount = 20;
    public float timeBetweenDots = 0.1f;

    private GameObject[] trajectoryDots;
    private bool isAiming = false;
    private bool isMobileAiming = false;

    private Camera mainCamera;
    private GameObject activeProjectile;
    private Vector2 mobileAimPosition;

    void Start()
    {
        mainCamera = Camera.main;

        trajectoryDots = new GameObject[dotCount];

        for (int i = 0; i < dotCount; i++)
        {
            trajectoryDots[i] = Instantiate(trajectoryDotPrefab);
            trajectoryDots[i].SetActive(false);
        }
    }

    void Update()
    {
        // Keep the existing mouse controls for PC.
#if UNITY_EDITOR || UNITY_STANDALONE
        if (Input.GetMouseButtonDown(0))
        {
            // Ignore mouse clicks on UI controls like the joystick.
            bool pointerOverUI = EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject();

            if (pointerOverUI)
                return;
            if (activeProjectile != null)
            {
                ReleaseActiveWeb();
                return;
            }

            isAiming = true;
        }

        if (isAiming && !isMobileAiming)
        {
            Vector2 direction = GetAimDirection(Input.mousePosition);
            UpdateTrajectory(direction);
        }

        if (Input.GetMouseButtonUp(0) && isAiming && !isMobileAiming)
        {
            Vector2 direction = GetAimDirection(Input.mousePosition);
            Shoot(direction);

            isAiming = false;
            HideTrajectory();
        }
#endif

        // Keep the mobile trajectory updated while the finger is held.
        if (isMobileAiming)
        {
            Vector2 direction = GetAimDirection(mobileAimPosition);
            UpdateTrajectory(direction);
        }
    }

    // Called when the player first presses the mobile Shoot button.
    public void BeginMobileAim(Vector2 screenPosition)
    {
        // If a web is already active, pressing Shoot releases it.
        if (activeProjectile != null)
        {
            ReleaseActiveWeb();
            return;
        }

        isAiming = true;
        isMobileAiming = true;
        mobileAimPosition = screenPosition;

        UpdateTrajectory(GetAimDirection(mobileAimPosition));
    }

    // Called while the player drags their finger.
    public void UpdateMobileAim(Vector2 screenPosition)
    {
        if (!isMobileAiming)
            return;

        mobileAimPosition = screenPosition;
        UpdateTrajectory(GetAimDirection(mobileAimPosition));
    }

    // Called when the player lifts their finger.
    public void EndMobileAim(Vector2 screenPosition)
    {
        if (!isMobileAiming)
            return;

        mobileAimPosition = screenPosition;

        Vector2 direction = GetAimDirection(mobileAimPosition);
        Shoot(direction);

        isAiming = false;
        isMobileAiming = false;

        HideTrajectory();
    }

    Vector2 GetAimDirection(Vector2 screenPosition)
    {
        Vector3 screenPosition3D = new Vector3(
            screenPosition.x,
            screenPosition.y,
            -mainCamera.transform.position.z
        );

        Vector2 worldPosition = mainCamera.ScreenToWorldPoint(screenPosition3D);
        Vector2 direction = worldPosition - (Vector2)webOrigin.position;

        return direction.normalized;
    }

    void UpdateTrajectory(Vector2 direction)
    {
        Vector2 startingVelocity = direction * launchSpeed;

        for (int i = 0; i < dotCount; i++)
        {
            float t = (i + 1) * timeBetweenDots;

            float x = webOrigin.position.x + startingVelocity.x * t;

            float y = webOrigin.position.y
                + startingVelocity.y * t
                + 0.5f * gravity * t * t;

            trajectoryDots[i].transform.position = new Vector3(x, y, 0);
            trajectoryDots[i].SetActive(true);
        }
    }

    void Shoot(Vector2 direction)
    {
        GameObject projectile = Instantiate(
            projectilePrefab,
            webOrigin.position,
            Quaternion.identity
        );

        activeProjectile = projectile;

        WebProjectile projectileScript =
            projectile.GetComponent<WebProjectile>();

        projectileScript.Launch(direction * launchSpeed, gravity);
    }

    void ReleaseActiveWeb()
    {
        WebProjectile web = activeProjectile.GetComponent<WebProjectile>();

        if (web != null)
            web.ReleaseWeb();

        Destroy(activeProjectile);
        activeProjectile = null;

        isAiming = false;
        isMobileAiming = false;

        HideTrajectory();
    }

    void HideTrajectory()
    {
        foreach (GameObject dot in trajectoryDots)
        {
            dot.SetActive(false);
        }
    }
}
