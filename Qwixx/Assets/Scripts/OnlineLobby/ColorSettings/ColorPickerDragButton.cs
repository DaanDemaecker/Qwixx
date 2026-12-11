using Unity.VisualScripting;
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
            ClampToWindow();
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        _isDragging = false;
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


       //if (_mainTransform.position.x < width + margin)
       //{
       //    _mainTransform.position = new Vector3(width + margin, _mainTransform.position.y, _mainTransform.position.z);
       //}
       //
       //if(_mainTransform.position.y < margin)
       //{
       //    _mainTransform.position = new Vector3(_mainTransform.position.x, margin, _mainTransform.position.z);
       //}
       //
       //if(_mainTransform.position.x > Screen.width - margin)
       //{
       //    _mainTransform.position = new Vector3(Screen.width - margin, _mainTransform.position.y, _mainTransform.position.z);
       //}
       //
       //if (_mainTransform.position.y > Screen.height - height - margin)
       //{
       //    _mainTransform.position = new Vector3(_mainTransform.position.x, Screen.height - height - margin, _mainTransform.position.z);
       //}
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
