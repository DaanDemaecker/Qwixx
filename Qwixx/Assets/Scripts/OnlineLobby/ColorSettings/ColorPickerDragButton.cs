using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class ColorPickerDragButton : MonoBehaviour, IPointerDownHandler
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

    public void OnPointerDown(PointerEventData eventData)
    {
        _isDragging = true;
    }

    public void OnPointerMove(Vector2 newPos)
    {
        if (_isDragging)
        {
            _mainTransform.position = GetNewPos(newPos);

            ClampToWindow();
        }
    }

    public void OnPointerUp()
    {
        _isDragging = false;
    }

    private Vector2 GetNewPos(Vector2 newPos)
    {
        Vector2 difference = Vector2.zero;

        difference = transform.position - _mainTransform.position;


        return newPos - difference;
    }

    private void ClampToWindow()
    {
        Vector3[] corners = new Vector3[4];
        _mainTransform.GetWorldCorners(corners);

        float margin = 10f; // Add a margin to prevent the button from going completely off-screen

        float width, height;
        GetRectDimensions(corners, out width, out height);


        Debug.Log($"Position: {_mainTransform.position}, Dimensions: {width} x {height}");


        Vector3 newPos = _mainTransform.position;

        newPos.x = Mathf.Clamp(newPos.x, margin + width, Screen.width - margin);
        newPos.y = Mathf.Clamp(newPos.y, margin, Screen.height - height - margin);
        
        _mainTransform.position = newPos;
    }

    private void GetRectDimensions(Vector3[] corners, out float width, out float height)
    {
        if(corners.Length != 4)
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
