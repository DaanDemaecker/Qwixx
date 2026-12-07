using UnityEngine;
using UnityEngine.EventSystems;

public class ColorPickerDragButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerMoveHandler
{
    [SerializeField]
    private RectTransform _mainTransform = null;

    private bool _isDragging = false;

    private void Start()
    {
        if (_mainTransform == null)
        {
            Debug.LogError("No main transform was set");
        }

    }

    public void OnPointerDown(PointerEventData eventData)
    {
        _isDragging = true;
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        if (_isDragging)
        {
            _mainTransform.Translate(eventData.delta);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        _isDragging = false;
    }
}
