using UnityEngine;

public class Sizer : MonoBehaviour
{
    [Header("Scale Range")]
    [SerializeField] private float minScale = 0.85f;
    [SerializeField] private float maxScale = 1.20f;

    [Header("Timing")]
    [Tooltip("Beats per minute.")]
    [SerializeField] private float bpm = 60f;

    [Header("Shape")]
    [Tooltip("Optional curve to shape the pulse (leave empty for pure sine).")]
    [SerializeField] private AnimationCurve pulseCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private Vector3 baseScale;

    private void Start()
    {
        baseScale = transform.localScale;
        if (minScale > maxScale) (minScale, maxScale) = (maxScale, minScale);
    }

    private void Update()
    {
        float t = Time.time * (bpm / 60f);
        float wave = 0.5f * (Mathf.Sin(t * Mathf.PI * 2f) + 1f); // Normalize to 0 - 1 range.
        wave = pulseCurve.Evaluate(wave);

        float s = Mathf.Lerp(minScale, maxScale, wave);
        transform.localScale = baseScale * s;
    }
}
