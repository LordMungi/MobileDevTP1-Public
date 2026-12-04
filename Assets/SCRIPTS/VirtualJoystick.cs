using UnityEngine;
using UnityEngine.EventSystems;

public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] private RectTransform background; 
    [SerializeField] private RectTransform knob;      

    [SerializeField] private float maxRange = 50f; 

    public float Horizontal { get; private set; }
    public float Vertical { get; private set; }
    public Vector2 InputVector => new Vector2(Horizontal, Vertical);

    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 localPos;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(background,eventData.position,eventData.pressEventCamera,out localPos))
        {
            Vector2 delta = localPos / (background.sizeDelta * 0.5f);

            if (delta.magnitude > 1.0f)
                delta = delta.normalized;

            Horizontal = delta.x;
            Vertical = delta.y;

            if (knob != null)
                knob.rotation = Quaternion.Euler(knob.rotation.x, knob.rotation.y, -delta.x * maxRange);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Horizontal = 0f;
        Vertical = 0f;

        if (knob != null)
            knob.rotation = Quaternion.identity;
    }
}