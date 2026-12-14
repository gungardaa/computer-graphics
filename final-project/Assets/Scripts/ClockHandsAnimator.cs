using UnityEngine;

/// <summary>Drives a clock face from the same world time as the sun.</summary>
public sealed class ClockHandsAnimator : MonoBehaviour
{
    [SerializeField] private CabinLightingController timeSource;
    [SerializeField] private Transform hourHandPivot;
    [SerializeField] private Transform minuteHandPivot;
    [SerializeField] private Transform secondHandPivot;

    public void Configure(CabinLightingController controller, Transform hourHand,
        Transform minuteHand, Transform secondHand)
    {
        timeSource = controller;
        hourHandPivot = hourHand;
        minuteHandPivot = minuteHand;
        secondHandPivot = secondHand;
        UpdateHands();
    }

    private void Awake()
    {
        if (timeSource == null)
            timeSource = FindAnyObjectByType<CabinLightingController>();
    }

    private void LateUpdate()
    {
        UpdateHands();
    }

    private void UpdateHands()
    {
        if (timeSource == null)
            return;

        float hour = timeSource.TimeOfDayHours;
        float hourAngle = Mathf.Repeat(hour, 12f) * 30f;
        float minuteFraction = Mathf.Repeat(hour, 1f);
        float minuteAngle = minuteFraction * 360f;
        float elapsedSecondsInHour = Mathf.Repeat(hour, 1f) * 3600f;
        float secondAngle = Mathf.Floor(elapsedSecondsInHour) % 60f * 6f;

        if (hourHandPivot != null)
            hourHandPivot.localRotation = Quaternion.AngleAxis(-hourAngle, Vector3.forward);
        if (minuteHandPivot != null)
            minuteHandPivot.localRotation = Quaternion.AngleAxis(-minuteAngle, Vector3.forward);
        if (secondHandPivot != null)
            secondHandPivot.localRotation = Quaternion.AngleAxis(secondAngle, Vector3.forward);
    }
}
