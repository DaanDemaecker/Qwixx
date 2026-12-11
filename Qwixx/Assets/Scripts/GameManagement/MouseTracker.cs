using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class MouseTracker : MonoBehaviour
{
    private static MouseTracker _instance = null;

    public static MouseTracker Instance
    {
        get
        {
            return _instance;
        }
    }

    private void Awake()
    {
        if (_instance != null)
        {
            Debug.LogError("An instance of this singleton already exists");
            return;
        }

        _instance = this;
    }

    public UnityEvent OnClickEvent = new UnityEvent();

    public UnityEvent OnReleasedEvent = new UnityEvent();

    public UnityEvent<Vector2> OnMouseMovedEvent = new UnityEvent<Vector2>();

    private Vector2 _mousePos = Vector2.zero;

    public Vector2 MousePos
    {
        get
        {
            return _mousePos;
        }
    }

    public void OnClick(InputAction.CallbackContext context)
    {
        OnClickEvent.Invoke();
    }

    public void OnReleased(InputAction.CallbackContext context)
    {
        OnReleasedEvent.Invoke();
    }

    public void OnPoint(InputAction.CallbackContext context)
    {
        _mousePos = context.ReadValue<Vector2>();
        OnMouseMovedEvent.Invoke(_mousePos);
    }
}
