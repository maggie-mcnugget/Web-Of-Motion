using UnityEngine;

public class WinGlowPulse : MonoBehaviour
{
    public float pulseSpeed = 2f;
    public float pulseAmount = 0.1f;

    private Vector3 startingScale;

    void Start()
    {
        startingScale = transform.localScale;
    }

    void Update()
    {
        float pulse = 1f +
            Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;

        transform.localScale = startingScale * pulse;
    }
}

