
using UnityEngine;
using UnityEngine.EventSystems;

public class VirtualJoystick : MonoBehaviour,
    IPointerDownHandler,
    IDragHandler,
    IPointerUpHandler
{
    public RectTransform joystickBackground;
    public RectTransform joystickHandle;

    public Vector2 Direction { get; private set; }

    void Awake()
    {
        ResetJoystick();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (joystickBackground == null ||
            joystickHandle == null)
        {
            return;
        }

        Vector2 localPoint;

        bool success =
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                joystickBackground,
                eventData.position,
                eventData.pressEventCamera,
                out localPoint
            );

        if (!success)
        {
            return;
        }

        float radius =
            (joystickBackground.rect.width -
             joystickHandle.rect.width) / 2f;

        if (radius <= 0f)
        {
            return;
        }

        Vector2 position =
            Vector2.ClampMagnitude(localPoint, radius);

        Direction = position / radius;

        joystickHandle.anchoredPosition = position;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        ResetJoystick();
    }

    void OnDisable()
    {
        ResetJoystick();
    }

    private void ResetJoystick()
    {
        Direction = Vector2.zero;

        if (joystickHandle != null)
        {
            joystickHandle.anchoredPosition = Vector2.zero;
        }
    }
}
