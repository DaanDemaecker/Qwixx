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

    public UnityEvent<Vector2, Vector2> OnMouseMovedEvent = new UnityEvent<Vector2, Vector2>();

    private Vector2 _mousePos = Vector2.zero;

    public Vector2 MousePos
    {
        get
        {
            return _mousePos;
        }
    }

    private Vector2 _deltaMouse = Vector2.zero;
    public Vector2 DeltaMouse
    {
        get
        {
            return _deltaMouse;
        }
    }

    public void OnClick(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            Debug.Log("Mousetracker: OnClick");
            OnClickEvent.Invoke();
        }
    }

    public void OnReleased(InputAction.CallbackContext context)
    {
        OnReleasedEvent.Invoke();
    }

    public void OnPoint(InputAction.CallbackContext context)
    {
        Vector2 newMousePos = context.ReadValue<Vector2>();
        _deltaMouse = newMousePos - _mousePos;
        _mousePos = newMousePos;
        OnMouseMovedEvent.Invoke(_mousePos, _deltaMouse);
    }
}
