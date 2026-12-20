using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class HoldButtonTrigger : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public bool fireWhileHeld = false;
    public UnityEvent onPressDown = new UnityEvent();
    public UnityEvent onHoldTick = new UnityEvent();

    private static int activeHoldCount = 0;
    public static bool IsAnyButtonHeld => activeHoldCount > 0;

    private bool isHeld = false;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!isHeld)
        {
            isHeld = true;
            activeHoldCount++;
        }
        onPressDown?.Invoke();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        ReleaseHold();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ReleaseHold();
    }

    private void OnDisable()
    {
        ReleaseHold();
    }

    private void ReleaseHold()
    {
        if (isHeld)
        {
            isHeld = false;
            activeHoldCount = Mathf.Max(0, activeHoldCount - 1);
        }
    }

    private void Update()
    {
        if (fireWhileHeld && isHeld)
        {
            onHoldTick?.Invoke();
        }
    }
}
