using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class MainMenuDiceHandler : MonoBehaviour
{
    private Vector2 _screenPos = Vector2.zero;

    [SerializeField]
    private float forceMagnitude = 50.0f;

    private bool _clicked = false;

    private void OnEnable()
    {
        MouseTracker.Instance.OnClickEvent.AddListener(OnClick);
    }

    private void OnDisable()
    {
        MouseTracker.Instance.OnClickEvent.RemoveListener(OnClick);
    }

    private void LateUpdate()
    {
        if(_clicked)
        {
            HandleClick();
            _clicked = false;
        }
    }

    private void HandleClick()
    {
        //if (EventSystem.current.IsPointerOverGameObject())
        //{
        //    Debug.Log("Clicked on UI, ignoring click");
        //    return;
        //}

        _screenPos = MouseTracker.Instance.MousePos;

        Vector3 pos = Camera.main.ScreenToWorldPoint(new Vector3(_screenPos.x, _screenPos.y, 1));

        Ray ray = new Ray
        {
            origin = Camera.main.transform.position,
            direction = pos - Camera.main.transform.position
        };

        RaycastHit result;

        if (Physics.Raycast(ray, out result))
        {
            if (result.collider.gameObject.TryGetComponent<MainMenuLaunchable>(out MainMenuLaunchable dieComponent))
            {
                Vector3 direction = result.point - Camera.main.transform.position;

                dieComponent.Launch(direction, forceMagnitude, result.point);
            }
        }
    }

    public void OnClick()
    {
        _clicked = true;
    }
}
