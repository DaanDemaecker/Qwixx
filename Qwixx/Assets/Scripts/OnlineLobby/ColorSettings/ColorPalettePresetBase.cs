using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ColorPalettePresetBase : MonoBehaviour
{
    [SerializeField]
    private Image _background = null;

    [SerializeField]
    private Color _selectedColor = Color.green;

    [SerializeField]
    private Color _unSelectedColor = Color.red;


    protected ColorPalette _colorPalette = null;

    public UnityEvent<ColorPalettePresetBase> SelectedEvent = new();

    public void Start()
    {
        if (_background == null)
        {
            Debug.LogError("No background was assigned");
        }

    }

    public void Deselect()
    {
        _background.color = _unSelectedColor;
        Disable();
    }

    public void Select()
    {
        _background.color = _selectedColor;
        Enable();
        SelectPalette();
    }

    private void SelectPalette()
    {
        MaterialManager.Instance.SetColorPaletteOnline(GetColorPalette());
    }

    protected virtual ColorPalette GetColorPalette()
    {
        return _colorPalette;
    }
    
    protected virtual void Enable()
    {

    }

    protected virtual void Disable()
    {

    }

    public void SelectButtonClicked()
    {
        SelectedEvent.Invoke(this);
    }
}
