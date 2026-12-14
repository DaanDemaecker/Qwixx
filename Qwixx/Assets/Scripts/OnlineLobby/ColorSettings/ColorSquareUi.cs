using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ColorSquareUi : MonoBehaviour, IPointerDownHandler
{
    [SerializeField]
    private RectTransform _rectTransform = null;

    [SerializeField]
    private RectTransform _indicatorTransform = null;

    [SerializeField]
    private Image _squareImage = null;

    private const string HUE_PROPERTY_NAME = "_Hue";

    private float _value = 0;

    private float _saturation = 0;

    private bool _isDragging = false;

    public UnityEvent<float> OnValueChangedEvent = new UnityEvent<float>();

    public UnityEvent<float> OnSaturationChangedEvent = new UnityEvent<float>();

    private void Start()
    {
        if(_rectTransform == null)
        {
            Debug.LogError("No rect transform was set");
        }

        if(_indicatorTransform == null)
        {
            Debug.LogError("No indicator transform was set");
        }

        if(_squareImage == null)
        {
            Debug.LogError("No square image was set");
        }
    }

    private void OnEnable()
    {
        MouseTracker.Instance.OnMouseMovedEvent.AddListener(OnPointerMove);
        MouseTracker.Instance.OnReleasedEvent.AddListener(OnPointerUp);
    }

    private void OnDisable()
    {
        MouseTracker.Instance.OnMouseMovedEvent.RemoveListener(OnPointerMove);
        MouseTracker.Instance.OnReleasedEvent.RemoveListener(OnPointerUp);
    }

    public void SetHue(float hue)
    {
        _squareImage.material.SetFloat(HUE_PROPERTY_NAME, hue);
    }

    private Vector2 GetRelativePos(Vector2 worldPos)
    {
        Vector2 pos = Vector2.zero;

        Vector3[] corners = new Vector3[4];
        _rectTransform.GetWorldCorners(corners);

        Vector3 topLeftCorner = corners[0];
        float width = _rectTransform.rect.width;
        float height = _rectTransform.rect.height;

        Vector2 distanceToCorner = worldPos - new Vector2(topLeftCorner.x, topLeftCorner.y);

        pos.x = distanceToCorner.x / width;
        pos.y = distanceToCorner.y / height;

        return pos;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        _isDragging = true;
        UpdatePointerPos(eventData.position);
    }

    public void OnPointerUp()
    {
        _isDragging = false;
    }

    public void OnPointerMove(Vector2 newPos, Vector2 delta)
    {
        if (!_isDragging)
            return;


        UpdatePointerPos(newPos);
    }

    public void SetColor(Color newColor)
    {
        Color.RGBToHSV(newColor, out float hue, out float saturation, out float value);
        _value = value;
        _saturation = saturation;
        Vector3[] corners = new Vector3[4];
        _rectTransform.GetWorldCorners(corners);
        Vector3 topLeftCorner = corners[0];
        Vector2 newPos = new Vector2(topLeftCorner.x + _value * _rectTransform.rect.width, topLeftCorner.y + _saturation * _rectTransform.rect.height);
        _indicatorTransform.position = newPos;

        SetHue(hue);
    }

    private void UpdatePointerPos(Vector2 absolutePos)
    {
        Vector3[] corners = new Vector3[4];
        _rectTransform.GetWorldCorners(corners);

        Vector3 topLeftCorner = corners[0];


        float width, height;
        GetRectDimensions(corners, out width, out height);

        if (absolutePos.x < topLeftCorner.x)
        {
            absolutePos.x = topLeftCorner.x;
        }
        else if (absolutePos.x > topLeftCorner.x + width)
        {
            absolutePos.x = topLeftCorner.x + width;
        }

        if (absolutePos.y < topLeftCorner.y)
        {
            absolutePos.y = topLeftCorner.y;
        }
        else if (absolutePos.y > topLeftCorner.y + height)
        {
            absolutePos.y = topLeftCorner.y + height;
        }


        Vector2 relativePos = GetRelativePos(absolutePos);

        if (_value != relativePos.x)
        {
            _value = relativePos.x;
            OnValueChangedEvent.Invoke(_value);
        }

        if (_saturation != relativePos.y)
        {
            _saturation = relativePos.y;
            OnSaturationChangedEvent.Invoke(_saturation);
        }

        _indicatorTransform.position = absolutePos;
    }

    private void GetRectDimensions(Vector3[] corners, out float width, out float height)
    {
        if (corners.Length != 4)
        {
            Debug.LogError("Corners array must have a length of 4");
            width = 0;
            height = 0;
            return;
        }

        height = Mathf.Abs(corners[1].y - corners[0].y);
        width = Mathf.Abs(corners[1].x - corners[2].x);
    }
}
