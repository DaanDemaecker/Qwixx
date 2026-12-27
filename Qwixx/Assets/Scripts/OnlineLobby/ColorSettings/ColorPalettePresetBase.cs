using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ColorPalettePresetBase : MonoBehaviour
{
    [SerializeField]
    private Outline _outline = null;

    protected ColorPalette _colorPalette = null;

    public UnityEvent<ColorPalettePresetBase> SelectedEvent = new();

    public void Start()
    {
        if (_outline == null)
        {
            Debug.LogError("No outline was asigned");
        }

    }

    public void Deselect()
    {
        _outline.enabled = false;
        Disable();
    }

    public void Select()
    {
        _outline.enabled = true;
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

    protected void SelectButtonClicked()
    {
        SelectedEvent.Invoke(this);
    }
}
